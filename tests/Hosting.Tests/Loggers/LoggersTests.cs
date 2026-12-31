using BindOpen.Hosting.Settings;
using BindOpen.Logging;
using BindOpen.Logging.Events;
using BindOpen.Logging.Process;
using NUnit.Framework;
using System.Collections.Generic;
using System.Diagnostics;

namespace BindOpen.Hosting.Tests.Loggers;

/// <summary>
/// Contains unit tests for logger configuration and registration within BindOpen Hosting.
/// </summary>
/// <remarks>
/// These tests verify that host instances can be configured with custom or built-in
/// <see cref="IBdoLogger"/> implementations and start without initialization errors.
/// </remarks>
[TestFixture]
public class LoggersTests
{
    /// <summary>
    /// Performs one-time setup before any tests in this fixture are executed.
    /// </summary>
    [OneTimeSetUp]
    public void Setup()
    {
    }

    /// <summary>
    /// Verifies that a host configured with a <see cref="BdoTraceLogger"/> via <c>SetLogger</c>
    /// starts properly and reaches the <see cref="BdoProcessExecutionState.Pending"/> state.
    /// </summary>
    [Test]
    public void DefaultConfigurationTest()
    {
        var capturedEvents = new List<(BdoEventKinds Kind, string Title, int Depth)>();

        using var bdoHost = BdoHosting.NewHost(
            options => options
                .SetListener(_ => BdoLogging.NewListener(
                    onEventAdded: (ev, _, depth) =>
                    {
                        capturedEvents.Add((ev.Kind, ev.Title, depth));
                        Trace.WriteLine($"{new string(' ', depth * 2)}[{ev.Kind}] {ev.Title}");
                    })));

        bdoHost.Start();

        Assert.That(bdoHost.State, Is.EqualTo(BdoProcessExecutionState.Pending),
            "Application host failed to reach the expected Pending state.");
        Assert.That(capturedEvents, Is.Not.Empty,
            "Host listener should have received real-time lifecycle events during startup.");
    }
}