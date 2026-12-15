using System;
using System.Collections.Generic;

namespace BindOpen.Logging;

/// <summary>
/// Provides extension methods for <see cref="ProcessExecutionStatus"/> and <see cref="ProcessExecutionState"/>.
/// </summary>
/// <remarks>
/// These extensions facilitate conversion between high-level execution states and detailed statuses,
/// enabling consistent state checks, UI filtering, and default status initialization.
/// </remarks>
public static class ProcessExecutionStatusExtensions
{
    /// <summary>
    /// Converts a string representation to a <see cref="ProcessExecutionStatus"/>.
    /// </summary>
    /// <param name="st">The execution status string.</param>
    /// <returns>The corresponding <see cref="ProcessExecutionStatus"/>, or <see cref="ProcessExecutionStatus.None"/> if invalid.</returns>
    public static ProcessExecutionStatus ToStatus(this string st)
    {
        return Enum.TryParse(st, ignoreCase: true, out ProcessExecutionStatus status)
            ? status
            : ProcessExecutionStatus.None;
    }

    /// <summary>
    /// Returns all detailed statuses associated with a specific high-level execution state.
    /// </summary>
    /// <param name="state">The execution state to expand.</param>
    /// <returns>A list of <see cref="ProcessExecutionStatus"/> values corresponding to the specified state.</returns>
    public static List<ProcessExecutionStatus> ToStatuses(this ProcessExecutionState state)
    {
        return state switch
        {
            ProcessExecutionState.Ended =>
                [
                    ProcessExecutionStatus.Completed,
                    ProcessExecutionStatus.NothingDone,
                    ProcessExecutionStatus.Stopped,
                    ProcessExecutionStatus.Stopped_Error,
                    ProcessExecutionStatus.Stopped_Exception,
                    ProcessExecutionStatus.Stopped_User
                ],
            ProcessExecutionState.Pending =>
                [
                    ProcessExecutionStatus.Processing,
                    ProcessExecutionStatus.Queueing,
                    ProcessExecutionStatus.Waiting,
                    ProcessExecutionStatus.Paused
                ],
            _ => [],
        };
    }

    /// <summary>
    /// Gets the default status when transitioning to a given execution state.
    /// </summary>
    /// <param name="state">The target execution state.</param>
    /// <returns>The default <see cref="ProcessExecutionStatus"/> for that state.</returns>
    public static ProcessExecutionStatus ToDefaultStatus(this ProcessExecutionState state)
    {
        return state switch
        {
            ProcessExecutionState.Pending => ProcessExecutionStatus.Processing,
            ProcessExecutionState.Ended => ProcessExecutionStatus.Stopped,
            _ => ProcessExecutionStatus.NothingDone,
        };
    }
}