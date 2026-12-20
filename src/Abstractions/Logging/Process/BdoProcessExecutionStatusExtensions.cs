using System;
using System.Collections.Generic;

namespace BindOpen.Logging.Process;

/// <summary>
/// Provides extension methods for <see cref="BdoProcessExecutionStatus"/> and <see cref="BdoProcessExecutionState"/>.
/// </summary>
/// <remarks>
/// These extensions facilitate conversion between high-level execution states and detailed statuses,
/// enabling consistent state checks, UI filtering, and default status initialization.
/// </remarks>
public static class BdoProcessExecutionStatusExtensions
{
    /// <summary>
    /// Converts a string representation to a <see cref="BdoProcessExecutionStatus"/>.
    /// </summary>
    /// <param name="st">The execution status string.</param>
    /// <returns>The corresponding <see cref="BdoProcessExecutionStatus"/>, or <see cref="BdoProcessExecutionStatus.None"/> if invalid.</returns>
    public static BdoProcessExecutionStatus ToStatus(this string st)
    {
        return Enum.TryParse(st, ignoreCase: true, out BdoProcessExecutionStatus status)
            ? status
            : BdoProcessExecutionStatus.None;
    }

    /// <summary>
    /// Returns all detailed statuses associated with a specific high-level execution state.
    /// </summary>
    /// <param name="state">The execution state to expand.</param>
    /// <returns>A list of <see cref="BdoProcessExecutionStatus"/> values corresponding to the specified state.</returns>
    public static List<BdoProcessExecutionStatus> ToStatuses(this BdoProcessExecutionState state)
    {
        return state switch
        {
            BdoProcessExecutionState.Ended =>
                [
                    BdoProcessExecutionStatus.Completed,
                    BdoProcessExecutionStatus.NothingDone,
                    BdoProcessExecutionStatus.Stopped,
                    BdoProcessExecutionStatus.Stopped_Error,
                    BdoProcessExecutionStatus.Stopped_Exception,
                    BdoProcessExecutionStatus.Stopped_User
                ],
            BdoProcessExecutionState.Pending =>
                [
                    BdoProcessExecutionStatus.Processing,
                    BdoProcessExecutionStatus.Queueing,
                    BdoProcessExecutionStatus.Waiting,
                    BdoProcessExecutionStatus.Paused
                ],
            _ => [],
        };
    }

    /// <summary>
    /// Gets the default status when transitioning to a given execution state.
    /// </summary>
    /// <param name="state">The target execution state.</param>
    /// <returns>The default <see cref="BdoProcessExecutionStatus"/> for that state.</returns>
    public static BdoProcessExecutionStatus ToDefaultStatus(this BdoProcessExecutionState state)
    {
        return state switch
        {
            BdoProcessExecutionState.Pending => BdoProcessExecutionStatus.Processing,
            BdoProcessExecutionState.Ended => BdoProcessExecutionStatus.Stopped,
            _ => BdoProcessExecutionStatus.NothingDone,
        };
    }
}