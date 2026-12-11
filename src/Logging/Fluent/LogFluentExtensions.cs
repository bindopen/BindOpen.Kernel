using BindOpen.Logging.Events;
using BindOpen.Logging.Loggers;
using BindOpen.Logging.Logs;
using System;
namespace BindOpen.Logging.Fluent;

/// <summary>
/// This class represents an extension of the <see cref="IBdoLoggerTracked"/> interface.
/// </summary>
public static class LogFluentExtensions
{

    /// <summary>
    /// 
    /// </summary>
    /// <param name="execution"></param>
    /// <returns></returns>
    public static T WithEventFilter<T>(
        this T log,
        Predicate<IBdoLogEvent> filter)
        where T : IBdoLog
    {
        if (log is IBdoCompleteLog dynamicLog)
        {
            dynamicLog.EventFilter = filter;
        }

        return log;
    }

    // Events

    /// <summary>
    /// 
    /// </summary>
    /// <param name="execution"></param>
    /// <returns></returns>
    public static T WithEvents<T>(
        this T log,
        params IBdoLogEvent[] events)
        where T : IBdoLog
    {
        if (log is IBdoCompleteLog dynamicLog && events != null)
        {
            dynamicLog.RemoveEvents();

            foreach (var ev in events)
            {
                dynamicLog.AddEvent(ev);
            }
        }

        return log;
    }

    // Execution

    public static IBdoCompleteLog WithExecution(this IBdoCompleteLog log, IBdoProcessExecution execution)
    {
        if (log != null)
        {
            log.Execution = execution;

            log.Loggers?
                .ForEach(q => q?.UpdateExecution(log));
        }

        return log;
    }

    public static void WithExecutionAsStarted(this IBdoCompleteLog log)
    {
        if (log == null) return;

        log.InitExecution();

        log.Execution.SetAsStarted();

        log.WithExecution(log.Execution);
    }

    /// <summary>
    /// Restarts this instance.
    /// </summary>
    public static void WithExecutionAsRestarted(this IBdoCompleteLog log)
    {
        if (log == null) return;

        log.InitExecution();

        log.Execution.SetAsRestarted();

        log.WithExecution(log.Execution);
    }

    /// <summary>
    /// Resumes this instance.
    /// </summary>
    public static void WithExecutionAsResumed(this IBdoCompleteLog log)
    {
        if (log == null) return;

        log.InitExecution();

        log.Execution.SetAsResumed();

        log.WithExecution(log.Execution);
    }

    /// <summary>
    /// Resumes this instance.
    /// </summary>
    public static void WithExecutionAsPaused(this IBdoCompleteLog log)
    {
        if (log == null) return;

        log.InitExecution();

        log.Execution.SetAsPaused();

        log.WithExecution(log.Execution);
    }

    public static void WithExecutionAsEnded(
        this IBdoCompleteLog log,
        ProcessExecutionStatus status = ProcessExecutionStatus.Completed,
        float? progressIndex = null)
    {
        if (log == null) return;

        log.InitExecution();

        log.Execution.SetAsEnded(status);

        if (progressIndex != null) log?.Execution.WithProgressIndex(progressIndex.Value);

        log.WithExecution(log.Execution);
    }
}
