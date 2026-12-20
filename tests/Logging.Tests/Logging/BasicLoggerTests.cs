using BindOpen.Data.Fluent;
using BindOpen.Logging.Events;
using BindOpen.Logging.Fluent;
using BindOpen.Logging.Formatters;
using BindOpen.Logging.Listeners;
using BindOpen.Logging.Logs;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace BindOpen.Logging.Tests;

/// <summary>
/// Contains unit tests for real-time <see cref="IBdoLogListener"/> propagation,
/// <see cref="NativeLoggerListener"/> structured scopes, flat tree reconstruction,
/// and thread-safe high-volume hierarchical log population.
/// </summary>
[TestFixture]
public class LogListenerTests
{
    private int _itemNumber;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _itemNumber = 1000;
    }

    private void PopulateLog(IBdoLog log)
    {
        if (log is null)
        {
            return;
        }

        for (var i = 0; i < _itemNumber; i++)
        {
            log.AddError("Error" + i);
            log.AddException("Exception" + i);
            log.AddMessage("Message" + i);
            log.AddWarning("Warning" + i);
            log.InsertChild(q => q.WithTitle("Child" + i))
                .AddError("Error" + i + "-1");
        }

        var subLog = log.InsertChild(BdoEventKinds.Message, "Initializing Child...");
        subLog?.InsertChild(BdoEventKinds.Message, "Loading Child configuration...");
    }

    /// <summary>
    /// Verifies that upward propagation notifies the root listener in real time with accurate depth
    /// across a high-volume multi-level hierarchy.
    /// </summary>
    [Test]
    public void RealTimeDelegateListenerTest()
    {
        var receivedCount = 0;
        var maxDepth = 0;

        using var rootLog = BdoLogging.NewLog()
            .WithTitle("Root Pipeline")
            .OnEvent((ev, node, depth) =>
            {
                receivedCount++;
                if (depth > maxDepth)
                {
                    maxDepth = depth;
                }

                Trace.WriteLine($"{new string(' ', depth * 2)}[{ev.Kind}] {ev.Title}");
            });

        PopulateLog(rootLog);

        // Per iteration: 4 root events + 1 child wrapper event + 1 child error event = 6 events
        // Plus 2 nested child wrapper events at the end = (_itemNumber * 6) + 2
        var expectedCount = (_itemNumber * 6) + 2;

        Assert.That(receivedCount, Is.EqualTo(expectedCount));
        Assert.That(maxDepth, Is.EqualTo(1));
    }

    /// <summary>
    /// Verifies that <see cref="NativeLoggerListener"/> forwards events to <see cref="ILogger"/>
    /// with structured hierarchy scope properties enabling flat-to-tree reconstruction.
    /// </summary>
    [Test]
    public void NativeLoggerStructuredScopeAndReconstructionTest()
    {
        var fakeLogger = new CapturingNativeLogger();

        using var rootLog = BdoLogging.NewLog()
            .WithTitle("Import Batch")
            .WithListener(fakeLogger, new BdoSnapLoggerFormatter(), includeStructuredScope: true);

        var step1 = rootLog.InsertChild(BdoEventKinds.Message, "Step 1");
        step1.AddCheckpoint("Checkpoint A");
        var subStep = step1.InsertChild(BdoEventKinds.Message, "SubStep 1.1");
        subStep.AddError("Validation failed");

        Assert.That(fakeLogger.Entries, Has.Count.EqualTo(4));

        // Verify structured scope metadata emitted on the deepest event
        var capturedEntries = fakeLogger.Entries.ToArray();
        var deepestEntry = capturedEntries[^1];
        Assert.That(deepestEntry.LogLevel, Is.EqualTo(LogLevel.Error));
        Assert.That(deepestEntry.Scope["BdoRootLogId"], Is.EqualTo(rootLog.Identifier));
        Assert.That(deepestEntry.Scope["BdoLogId"], Is.EqualTo(subStep.Identifier));
        Assert.That(deepestEntry.Scope["BdoParentLogId"], Is.EqualTo(step1.Identifier));
        Assert.That(deepestEntry.Scope["BdoDepth"], Is.EqualTo(2));

        // Reconstruct the full tree from the captured flat entries
        var flatEntries = new List<BdoFlatLogEntry>(capturedEntries.Length);
        foreach (var captured in capturedEntries)
        {
            flatEntries.Add(new BdoFlatLogEntry(
                EventId: captured.Scope["BdoEventId"]?.ToString(),
                LogId: captured.Scope["BdoLogId"]?.ToString(),
                ParentLogId: captured.Scope["BdoParentLogId"]?.ToString(),
                ChildLogId: captured.Scope["BdoChildLogId"]?.ToString(),
                Kind: Enum.Parse<BdoEventKinds>(captured.Scope["BdoEventKind"]!.ToString()!),
                Title: captured.Message));
        }

        using var rebuilt = BdoLogTreeBuilder.BuildFromFlat(flatEntries, rootLog.Identifier);
        Assert.That(rebuilt.HasError(isRecursive: true), Is.True);
        Assert.That(rebuilt.HasCheckpoint(isRecursive: true), Is.True);
    }

    /// <summary>
    /// Verifies that concurrent writes from multiple threads onto the same <see cref="BdoLog"/> tree
    /// complete without race conditions and notify listeners consistently.
    /// </summary>
    [Test]
    public void ConcurrentLogPopulationThreadSafetyTest()
    {
        var notifiedCount = 0;

        using var rootLog = BdoLogging.NewLog()
            .WithTitle("Parallel Job")
            .OnEvent((_, _, _) => Interlocked.Increment(ref notifiedCount));

        const int workers = 16;
        const int eventsPerWorker = 100;

        Parallel.For(0, workers, workerIndex =>
        {
            var branch = rootLog.InsertChild(BdoEventKinds.Message, $"Worker {workerIndex}");
            for (var i = 0; i < eventsPerWorker; i++)
            {
                branch.AddMessage($"Item {i}");
            }
        });

        // Each worker adds 1 child event on root + eventsPerWorker events on branch
        var expectedEvents = workers * (1 + eventsPerWorker);
        Assert.That(notifiedCount, Is.EqualTo(expectedEvents));
        Assert.That(rootLog._Events, Has.Count.EqualTo(workers));
    }

    private sealed class CapturingNativeLogger : ILogger
    {
        private readonly AsyncLocal<Dictionary<string, object>> _currentScope = new();

        public ConcurrentQueue<CapturedLogEntry> Entries { get; } = new();

        public IDisposable BeginScope<TState>(TState state) where TState : notnull
        {
            var dict = new Dictionary<string, object>(StringComparer.Ordinal);
            if (state is IEnumerable<KeyValuePair<string, object>> pairs)
            {
                foreach (var kvp in pairs)
                {
                    dict[kvp.Key] = kvp.Value;
                }
            }

            var previous = _currentScope.Value;
            _currentScope.Value = dict;
            return new ScopePopper(_currentScope, previous);
        }

        public bool IsEnabled(LogLevel logLevel) => logLevel is not LogLevel.None;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception exception,
            Func<TState, Exception, string> formatter)
        {
            var scopeSnapshot = _currentScope.Value is not null
                ? new Dictionary<string, object>(_currentScope.Value, StringComparer.Ordinal)
                : new Dictionary<string, object>(StringComparer.Ordinal);

            Entries.Enqueue(new CapturedLogEntry(logLevel, formatter(state, exception), scopeSnapshot));
        }

        private sealed class ScopePopper(
            AsyncLocal<Dictionary<string, object>> slot,
            Dictionary<string, object> previous) : IDisposable
        {
            public void Dispose() => slot.Value = previous;
        }
    }

    private sealed record CapturedLogEntry(
        LogLevel LogLevel,
        string Message,
        Dictionary<string, object> Scope);
}