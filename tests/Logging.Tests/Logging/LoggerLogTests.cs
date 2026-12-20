using BindOpen.Logging.Events;
using BindOpen.Logging.Fluent;
using BindOpen.Logging.Listeners;
using BindOpen.Logging.Logs;
using BindOpen.Logging.Process;
using NUnit.Framework;
using System.Collections.Generic;

namespace BindOpen.Logging.Tests;

/// <summary>
/// Contains unit tests for log execution state transitions, lifecycle management,
/// and upward execution notifications within BindOpen Logging.
/// </summary>
[TestFixture]
public class LogExecutionTests
{
    /// <summary>
    /// Verifies that calling <c>WithExecutionAsStarted()</c> on a log transitions
    /// its <see cref="BdoProcessExecutionStatus"/> to <see cref="BdoProcessExecutionStatus.Processing"/>.
    /// </summary>
    [Test]
    public void ExecutionStartedTest()
    {
        using var log = BdoLogging.NewLog();

        log.WithExecutionAsStarted();

        Assert.That(log.Execution?.Status, Is.EqualTo(BdoProcessExecutionStatus.Processing),
            "Log execution status should transition to Processing when started.");
        Assert.That(log.Execution?.StartDate, Is.Not.Null);
    }

    /// <summary>
    /// Verifies the full execution lifecycle transitions (Started -> Paused -> Resumed -> Ended)
    /// and ensures upward notifications reach the root listener with accurate depth.
    /// </summary>
    [Test]
    public void ExecutionLifecycleAndListenerNotificationTest()
    {
        var notifications = new List<(string LogId, BdoProcessExecutionStatus Status, int Depth)>();

        using var rootLog = BdoLogging.NewLog()
            .WithListener(new DelegateLogListener(
                onExecutionUpdated: (node, depth) =>
                    notifications.Add((node.Identifier, node.Execution.Status, depth))));

        var childLog = rootLog.InsertChild(BdoEventKinds.Message, "Sub-task");

        rootLog.WithExecutionAsStarted();
        childLog.WithExecutionAsStarted();
        childLog.WithExecutionAsPaused();
        childLog.WithExecutionAsResumed();
        childLog.WithExecutionAsEnded(BdoProcessExecutionStatus.Completed, progressIndex: 100f);
        rootLog.WithExecutionAsEnded(BdoProcessExecutionStatus.Completed);

        Assert.That(notifications, Has.Count.EqualTo(6));

        Assert.That(notifications[0], Is.EqualTo((rootLog.Identifier, BdoProcessExecutionStatus.Processing, 0)));
        Assert.That(notifications[1], Is.EqualTo((childLog.Identifier, BdoProcessExecutionStatus.Processing, 1)));
        Assert.That(notifications[2], Is.EqualTo((childLog.Identifier, BdoProcessExecutionStatus.Paused, 1)));
        Assert.That(notifications[4], Is.EqualTo((childLog.Identifier, BdoProcessExecutionStatus.Completed, 1)));
        Assert.That(notifications[5], Is.EqualTo((rootLog.Identifier, BdoProcessExecutionStatus.Completed, 0)));

        Assert.That(childLog.Execution?.ProgressIndex, Is.EqualTo(100f));
        Assert.That(rootLog.Execution?.EndDate, Is.Not.Null);
    }
}