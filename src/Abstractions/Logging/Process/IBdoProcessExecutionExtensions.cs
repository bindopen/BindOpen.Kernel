using System;

namespace BindOpen.Logging.Process;

/// <summary>
/// This static class provides extension methods for <see cref="IBdoProcessExecution"/>.
/// </summary>
public static class IBdoProcessExecutionExtensions
{
    // Actions

    /// <summary>
    /// Indicates whether the specified execution is currently alive (pending state with active status).
    /// </summary>
    public static bool IsAlive<T>(
        this T execution)
        where T : IBdoProcessExecution
        => execution?.State == BdoProcessExecutionState.Pending
            && (execution?.Status == BdoProcessExecutionStatus.Paused
                || execution?.Status == BdoProcessExecutionStatus.Processing
                || execution?.Status == BdoProcessExecutionStatus.Waiting);

    /// <summary>
    /// Indicates whether the specified execution is currently running.
    /// </summary>
    public static bool IsRunning<T>(
        this T execution)
        where T : IBdoProcessExecution
        => execution?.State == BdoProcessExecutionState.Pending
            && (execution?.Status == BdoProcessExecutionStatus.Paused
                || execution?.Status == BdoProcessExecutionStatus.Processing
                || execution?.Status == BdoProcessExecutionStatus.Waiting);

    /// <summary>
    /// Indicates whether the specified execution is currently processing.
    /// </summary>
    public static bool IsProcessing<T>(
        this T execution)
        where T : IBdoProcessExecution
        => execution?.State == BdoProcessExecutionState.Pending
            && execution?.Status == BdoProcessExecutionStatus.Processing;

    /// <summary>
    /// Sets the execution as started, initializing the start date and resetting progress.
    /// </summary>
    public static void SetAsStarted<T>(
        this T execution)
        where T : IBdoProcessExecution
    {
        execution
            .WithStartDate(DateTime.UtcNow)
            .WithRestartDate(null)
            .WithEndDate(null)
            .WithState(BdoProcessExecutionState.Pending)
            .WithStatus(BdoProcessExecutionStatus.Processing)
            .WithProgressIndex(0);
    }

    /// <summary>
    /// Sets the execution as restarted, updating the restart date and resetting progress.
    /// </summary>
    public static void SetAsRestarted<T>(
        this T execution)
        where T : IBdoProcessExecution
    {
        execution
            .WithRestartDate(DateTime.UtcNow)
            .WithEndDate(null)
            .WithState(BdoProcessExecutionState.Pending)
            .WithStatus(BdoProcessExecutionStatus.Processing)
            .WithProgressIndex(0);
    }

    /// <summary>
    /// Sets the execution as resumed if it was previously paused.
    /// </summary>
    public static void SetAsResumed<T>(
        this T execution)
        where T : IBdoProcessExecution
    {
        if (!(execution?.State == BdoProcessExecutionState.Pending && execution?.Status == BdoProcessExecutionStatus.Paused)) return;

        execution
            .WithEndDate(null)
            .WithState(BdoProcessExecutionState.Pending)
            .WithStatus(BdoProcessExecutionStatus.Processing);
    }

    /// <summary>
    /// Sets the execution as paused.
    /// </summary>
    public static void SetAsPaused<T>(
        this T execution)
        where T : IBdoProcessExecution
    {
        if (execution?.State != BdoProcessExecutionState.Pending) return;

        execution
            .WithEndDate(null)
            .WithState(BdoProcessExecutionState.Pending)
            .WithStatus(BdoProcessExecutionStatus.Paused);
    }

    /// <summary>
    /// Sets the execution as ended with the specified final status.
    /// </summary>
    /// <param name="execution">The execution parameter.</param>
    /// <param name="status">The final status (e.g., Completed, Stopped_Error).</param>
    public static void SetAsEnded<T>(
        this T execution,
        BdoProcessExecutionStatus status = BdoProcessExecutionStatus.Completed)
        where T : IBdoProcessExecution
    {
        if (!BdoProcessExecutionState.Ended.ToStatuses().Contains(status)) return;

        execution
            .WithEndDate(DateTime.UtcNow)
            .WithState(BdoProcessExecutionState.Ended)
            .WithStatus(status);
    }
}
