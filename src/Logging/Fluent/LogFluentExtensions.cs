using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using System;

namespace BindOpen.Logging.Fluent;

/// <summary>
/// This static class provides fluent extensions to <see cref="IBdoLog"/> and <see cref="IBdoCompleteLog"/>.
/// </summary>
/// <seealso cref="IBdoLog"/>
/// <seealso cref="IBdoCompleteLog"/>
public static class LogFluentExtensions
{
    /// <summary>
    /// Sets the event filter of the specified log.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="filter">The event filter predicate to apply.</param>
    /// <returns>Returns the specified log.</returns>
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
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="events">The events to add to the log.</param>
    /// <returns>Returns the specified log.</returns>
    public static T WithEvents<T>(
        this T log,
        params IBdoLogEvent[] events)
        where T : IBdoLog
    {
        if (log is IBdoCompleteLog completeLog && events != null)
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
    /// Initializes and marks the execution of the specified log as started.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <returns>Returns the specified log.</returns>
    public static T WithExecutionAsStarted<T>(this T log)
        where T : IBdoCompleteLog
    {
        if (log == null)
        {
            return default;
        }

        log.InitExecution();
        log.Execution.SetAsStarted();
        NotifyExecutionUpdated(log);

        return log;
    }

    /// <summary>
    /// Initializes and marks the execution of the specified log as restarted.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <returns>Returns the specified log.</returns>
    public static T WithExecutionAsRestarted<T>(this T log)
        where T : IBdoCompleteLog
    {
        if (log == null)
        {
            return default;
        }

        log.InitExecution();
        log.Execution.SetAsRestarted();
        NotifyExecutionUpdated(log);

        return log;
    }

    /// <summary>
    /// Initializes and marks the execution of the specified log as resumed.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <returns>Returns the specified log.</returns>
    public static T WithExecutionAsResumed<T>(this T log)
        where T : IBdoCompleteLog
    {
        if (log == null)
        {
            return default;
        }

        log.InitExecution();
        log.Execution.SetAsResumed();
        NotifyExecutionUpdated(log);

        return log;
    }

    /// <summary>
    /// Initializes and marks the execution of the specified log as paused.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <returns>Returns the specified log.</returns>
    public static T WithExecutionAsPaused<T>(this T log)
        where T : IBdoCompleteLog
    {
        if (log == null)
        {
            return default;
        }

        log.InitExecution();
        log.Execution.SetAsPaused();
        NotifyExecutionUpdated(log);

        return log;
    }

    /// <summary>
    /// Initializes and marks the execution of the specified log as ended.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="status">The final execution status.</param>
    /// <param name="progressIndex">Optional final progress index.</param>
    /// <returns>Returns the specified log.</returns>
    public static T WithExecutionAsEnded<T>(
        this T log,
        ProcessExecutionStatus status = ProcessExecutionStatus.Completed,
        float? progressIndex = null)
        where T : IBdoCompleteLog
    {
        if (log == null)
        {
            return default;
        }

        log.InitExecution();
        log.Execution.SetAsEnded(status);

        if (progressIndex.HasValue)
        {
            log.Execution.WithProgressIndex(progressIndex.Value);
        }

        NotifyExecutionUpdated(log);

        return log;
    }

    private static void NotifyExecutionUpdated(IBdoCompleteLog log)
    {
        var loggers = log.Loggers;
        if (loggers == null)
        {
            return;
        }

        for (var i = 0; i < loggers.Count; i++)
        {
            loggers[i]?.UpdateExecution(log);
        }
    }
}