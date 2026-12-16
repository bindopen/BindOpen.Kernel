using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using BindOpen.Logging.Process;
using System;

namespace BindOpen.Logging.Fluent;

/// <summary>
/// This static class provides fluent extensions to <see cref="IBdoLog"/> and <see cref="IBdoCompleteLog"/>.
/// </summary>
public static class BdoLogFluentExtensions
{
    /// <summary>
    /// Sets the event filter of the specified log.
    /// </summary>
    public static T WithEventFilter<T>(
        this T log,
        Predicate<IBdoLogEvent> filter)
        where T : IBdoLog
    {
        if (log is IBdoCompleteLog completeLog)
        {
            completeLog.EventFilter = filter;
        }

        return log;
    }

    // Events -----------------------

    /// <summary>
    /// Replaces the events of the specified log with the given events.
    /// </summary>
    public static T WithEvents<T>(
        this T log,
        params IBdoLogEvent[] events)
        where T : IBdoLog
    {
        if (log is IBdoCompleteLog completeLog && events is not null)
        {
            completeLog.RemoveEvents();

            for (var i = 0; i < events.Length; i++)
            {
                completeLog.AddEvent(events[i]);
            }
        }

        return log;
    }

    // Execution --------------------

    /// <summary>
    /// Initializes (if needed) and marks the execution of the specified log as started.
    /// </summary>
    public static T WithExecutionAsStarted<T>(this T log)
        where T : IBdoLog
    {
        if (log is IBdoCompleteLog completeLog)
        {
            var execution = completeLog.Execution ?? completeLog.InitExecution();
            execution.SetAsStarted();
            NotifyExecutionUpdated(completeLog);
        }

        return log;
    }

    /// <summary>
    /// Initializes (if needed) and marks the execution of the specified log as restarted.
    /// </summary>
    public static T WithExecutionAsRestarted<T>(this T log)
        where T : IBdoLog
    {
        if (log is IBdoCompleteLog completeLog)
        {
            var execution = completeLog.Execution ?? completeLog.InitExecution();
            execution.SetAsRestarted();
            NotifyExecutionUpdated(completeLog);
        }

        return log;
    }

    /// <summary>
    /// Initializes (if needed) and marks the execution of the specified log as resumed.
    /// </summary>
    public static T WithExecutionAsResumed<T>(this T log)
        where T : IBdoLog
    {
        if (log is IBdoCompleteLog completeLog)
        {
            var execution = completeLog.Execution ?? completeLog.InitExecution();
            execution.SetAsResumed();
            NotifyExecutionUpdated(completeLog);
        }

        return log;
    }

    /// <summary>
    /// Initializes (if needed) and marks the execution of the specified log as paused.
    /// </summary>
    public static T WithExecutionAsPaused<T>(this T log)
        where T : IBdoLog
    {
        if (log is IBdoCompleteLog completeLog)
        {
            var execution = completeLog.Execution ?? completeLog.InitExecution();
            execution.SetAsPaused();
            NotifyExecutionUpdated(completeLog);
        }

        return log;
    }

    /// <summary>
    /// Initializes (if needed) and marks the execution of the specified log as ended.
    /// </summary>
    public static T WithExecutionAsEnded<T>(
        this T log,
        BdoProcessExecutionStatus status = BdoProcessExecutionStatus.Completed,
        float? progressIndex = null)
        where T : IBdoLog
    {
        if (log is IBdoCompleteLog completeLog)
        {
            var execution = completeLog.Execution ?? completeLog.InitExecution();
            execution.SetAsEnded(status);

            if (progressIndex.HasValue)
            {
                execution.WithProgressIndex(progressIndex.Value);
            }

            NotifyExecutionUpdated(completeLog);
        }

        return log;
    }

    private static void NotifyExecutionUpdated(IBdoCompleteLog log)
    {
        (log as BdoLog)?.NotifyExecutionUpdated();
    }
}