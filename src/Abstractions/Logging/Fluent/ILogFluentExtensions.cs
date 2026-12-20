using BindOpen.Data.Meta;
using BindOpen.Logging.Logs;
using BindOpen.Logging.Process;
using System;

namespace BindOpen.Logging.Fluent;

/// <summary>
/// This static class provides extension methods for objects that support internal logging.
/// </summary>
public static class ILogFluentExtensions
{
    /// <summary>
    /// Sets the internal log for the specified object.
    /// </summary>
    /// <typeparam name="T">A type implementing the IBdoLogged interface.</typeparam>
    /// <param name="logged">The object to consider.</param>
    /// <param name="log">The BindOpen log to attach.</param>
    /// <returns>Returns the specified object with the log attached for fluent chaining.</returns>
    public static T WithLog<T>(
        this T logged,
        IBdoLog log)
        where T : IBdoLogged
    {
        ArgumentNullException.ThrowIfNull(logged);
        logged.Log = log;

        return logged;
    }

    /// <summary>
    /// Attaches an execution tracker to the specified log.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="execution">The execution information to attach.</param>
    public static T WithExecution<T>(
        this T log,
        IBdoProcessExecution execution)
        where T : IBdoLog
    {
        ArgumentNullException.ThrowIfNull(log);
        log.Execution = execution;
        return log;
    }

    /// <summary>
    /// Sets the result code for the specified log.
    /// </summary>
    public static T WithResultCode<T>(
        this T log,
        string resultCode)
        where T : IBdoLog
    {
        ArgumentNullException.ThrowIfNull(log);
        log.ResultCode = resultCode;
        return log;
    }

    /// <summary>
    /// Attaches a task configuration to the log.
    /// </summary>
    public static T WithTask<T>(
        this T log,
        IBdoConfiguration config)
        where T : IBdoLog
    {
        ArgumentNullException.ThrowIfNull(log);
        log.TaskConfig = config;
        return log;
    }

    /// <summary>
    /// Sets the custom status of the specified execution.
    /// </summary>
    /// <param name="execution">The execution parameter.</param>
    /// <param name="status">The custom status to set.</param>
    public static T WithCustomStatus<T>(
        this T execution,
        string status)
        where T : IBdoProcessExecution
    {
        ArgumentNullException.ThrowIfNull(execution);
        execution.CustomStatus = status;

        return execution;
    }

    /// <summary>
    /// Sets the end date of the specified execution.
    /// </summary>
    /// <param name="execution">The execution parameter.</param>
    /// <param name="endDate">The end date to set.</param>
    public static T WithEndDate<T>(
        this T execution,
        DateTime? endDate)
        where T : IBdoProcessExecution
    {
        ArgumentNullException.ThrowIfNull(execution);
        execution.EndDate = endDate;

        return execution;
    }

    /// <summary>
    /// Sets the location of the specified execution.
    /// </summary>
    /// <param name="execution">The execution parameter.</param>
    /// <param name="location">The location (e.g., server name, URI) to set.</param>
    public static T WithLocation<T>(
        this T execution,
        string location)
        where T : IBdoProcessExecution
    {
        ArgumentNullException.ThrowIfNull(execution);
        execution.Location = location;

        return execution;
    }

    /// <summary>
    /// Sets the progress index of the specified execution.
    /// </summary>
    /// <param name="execution">The execution parameter.</param>
    /// <param name="index">The current progress index.</param>
    public static T WithProgressIndex<T>(
        this T execution,
        float index)
        where T : IBdoProcessExecution
    {
        ArgumentNullException.ThrowIfNull(execution);
        execution.ProgressIndex = index;

        return execution;
    }

    /// <summary>
    /// Sets the maximum progress value of the specified execution.
    /// </summary>
    /// <param name="execution">The execution parameter.</param>
    /// <param name="max">The maximum progress value.</param>
    public static T WithProgressMax<T>(
        this T execution,
        float max)
        where T : IBdoProcessExecution
    {
        ArgumentNullException.ThrowIfNull(execution);
        execution.ProgressMax = max;

        return execution;
    }

    /// <summary>
    /// Sets the restart date of the specified execution.
    /// </summary>
    /// <param name="execution">The execution parameter.</param>
    /// <param name="date">The restart date to set.</param>
    public static T WithRestartDate<T>(
        this T execution,
        DateTime? date)
        where T : IBdoProcessExecution
    {
        ArgumentNullException.ThrowIfNull(execution);
        execution.RestartDate = date;

        return execution;
    }

    /// <summary>
    /// Sets the result level of the specified execution.
    /// </summary>
    /// <param name="execution">The execution parameter.</param>
    /// <param name="level">The result level to set.</param>
    public static T WithResultLevel<T>(
        this T execution,
        int level)
        where T : IBdoProcessExecution
    {
        ArgumentNullException.ThrowIfNull(execution);
        execution.ResultLevel = level;

        return execution;
    }

    /// <summary>
    /// Sets the start date of the specified execution.
    /// </summary>
    /// <param name="execution">The execution parameter.</param>
    /// <param name="date">The start date to set.</param>
    public static T WithStartDate<T>(
        this T execution,
        DateTime? date)
        where T : IBdoProcessExecution
    {
        ArgumentNullException.ThrowIfNull(execution);
        execution.StartDate = date;

        return execution;
    }

    /// <summary>
    /// Sets the high-level state of the specified execution.
    /// </summary>
    /// <param name="execution">The execution parameter.</param>
    /// <param name="state">The execution state to set.</param>
    public static T WithState<T>(
        this T execution,
        BdoProcessExecutionState state)
        where T : IBdoProcessExecution
    {
        ArgumentNullException.ThrowIfNull(execution);
        execution.State = state;

        return execution;
    }

    /// <summary>
    /// Sets the detailed status of the specified execution.
    /// </summary>
    /// <param name="execution">The execution parameter.</param>
    /// <param name="status">The execution status to set.</param>
    public static T WithStatus<T>(
        this T execution,
        BdoProcessExecutionStatus status)
        where T : IBdoProcessExecution
    {
        ArgumentNullException.ThrowIfNull(execution);
        execution.Status = status;

        return execution;
    }
}
