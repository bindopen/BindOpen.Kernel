using BindOpen.Data.Fluent;
using BindOpen.Logging.Events;
using BindOpen.Logging.Fluent;
using BindOpen.Logging.Listeners;
using BindOpen.Logging.Logs;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Logging.Tests;

/// <summary>
/// Contains unit tests for external logging framework integration (Microsoft.Extensions.Logging and Serilog)
/// via <see cref="NativeLoggerListener"/> within BindOpen Logging.
/// </summary>
[TestFixture]
public class ExternalLoggerTests
{
    private readonly string _filePathSerilog = GlobalVariables.WorkingFolder + "Serilog.txt";
    private int _itemNumber;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _itemNumber = 1000;
    }

    private void AssertExpectedCounts(IBdoCompleteLog log)
    {
        Assert.Multiple(() =>
        {
            Assert.That(log.Errors().Count(), Is.EqualTo(_itemNumber),
                $"Bad insertion of errors ({_itemNumber} expected; {log.Errors().Count()} found).");
            Assert.That(log.Exceptions().Count(), Is.EqualTo(_itemNumber),
                $"Bad insertion of exceptions ({_itemNumber} expected; {log.Exceptions().Count()} found).");
            Assert.That(log.Messages().Count(), Is.EqualTo(_itemNumber),
                $"Bad insertion of messages ({_itemNumber} expected; {log.Messages().Count()} found).");
            Assert.That(log.Warnings().Count(), Is.EqualTo(_itemNumber),
                $"Bad insertion of warnings ({_itemNumber} expected; {log.Warnings().Count()} found).");
            Assert.That(log.Children().Count(), Is.EqualTo(_itemNumber),
                $"Bad insertion of sub-logs ({_itemNumber} expected; {log.Children().Count()} found).");
        });
    }

    /// <summary>
    /// Verifies that a <see cref="BdoLog"/> configured with a Serilog-backed <see cref="ILoggerFactory"/>
    /// via <see cref="NativeLoggerListener"/> forwards 1,000 entries of each event category and child log
    /// in real time while preserving the in-memory tree integrity.
    /// </summary>
    [Test]
    public void SerilogRealTimeForwardingTest()
    {
        var memorySink = new InMemorySerilogSink();

        var serilogLogger = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.File(_filePathSerilog, rollingInterval: RollingInterval.Day)
            .WriteTo.Sink(memorySink)
            .CreateLogger();

        using var loggerFactory = new LoggerFactory();
        loggerFactory.AddSerilog(serilogLogger, dispose: true);

        using var log = BdoLogging.NewLog()
            .WithTitle("Serilog Integration Test")
            .WithListener(loggerFactory);

        for (var i = 0; i < _itemNumber; i++)
        {
            log.AddError("Error" + i);
            log.AddException("Exception" + i);
            log.AddMessage("Message" + i);
            log.AddWarning("Warning" + i);
            log.AddChild(BdoLogging.NewLog());
        }

        AssertExpectedCounts(log);

        // 5 events per iteration (Error, Exception, Message, Warning, Child wrapper)
        Assert.That(memorySink.Events, Has.Count.EqualTo(_itemNumber * 5));
    }

    /// <summary>
    /// Verifies that Serilog flat log events enriched via <see cref="NativeLoggerListener"/> scopes
    /// can be reconstructed back into a multi-level <see cref="BdoLog"/> tree using <see cref="BdoLogTreeBuilder"/>.
    /// </summary>
    [Test]
    public void SerilogRoundTripTreeReconstructionTest()
    {
        var memorySink = new InMemorySerilogSink();

        var serilogLogger = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .Enrich.FromLogContext()
            .WriteTo.Sink(memorySink)
            .CreateLogger();

        using var loggerFactory = new LoggerFactory();
        loggerFactory.AddSerilog(serilogLogger, dispose: true);

        string rootId;
        using (var rootLog = BdoLogging.NewLog()
            .WithTitle("Pipeline Root")
            .WithListener(loggerFactory))
        {
            rootId = rootLog.Identifier;

            var child = rootLog.InsertChild(BdoEventKinds.Message, "Phase 1");
            child.AddCheckpoint("Step 1.1");
            child.AddError("Failure in Phase 1");
        }

        var flatEntries = memorySink.Events
            .Select(e => new BdoFlatLogEntry(
                EventId: ReadScalarProperty(e, "BdoEventId"),
                LogId: ReadScalarProperty(e, "BdoLogId"),
                ParentLogId: ReadScalarProperty(e, "BdoParentLogId"),
                ChildLogId: ReadScalarProperty(e, "BdoChildLogId"),
                Kind: Enum.Parse<BdoEventKinds>(ReadScalarProperty(e, "BdoEventKind")!),
                Title: e.RenderMessage()))
            .ToList();

        using var reconstructed = BdoLogTreeBuilder.BuildFromFlat(flatEntries, rootId);

        Assert.That(reconstructed.Identifier, Is.EqualTo(rootId));
        Assert.That(reconstructed.HasError(isRecursive: true), Is.True);
        Assert.That(reconstructed.HasCheckpoint(isRecursive: true), Is.True);
        Assert.That(reconstructed.Children().Count(), Is.EqualTo(1));
    }

    private static string ReadScalarProperty(LogEvent logEvent, string propertyName)
        => logEvent.Properties.TryGetValue(propertyName, out var value) && value is ScalarValue scalar
            ? scalar.Value?.ToString()
            : null;

    private sealed class InMemorySerilogSink : ILogEventSink
    {
        public List<LogEvent> Events { get; } = [];

        public void Emit(LogEvent logEvent)
        {
            lock (Events)
            {
                Events.Add(logEvent);
            }
        }
    }
}