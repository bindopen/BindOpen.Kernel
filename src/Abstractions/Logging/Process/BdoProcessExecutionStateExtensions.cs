using System;

namespace BindOpen.Logging.Process;

/// <summary>
/// This static class provides extension methods for <see cref="BdoProcessExecutionState"/>.
/// </summary>
/// <remarks>
/// These extensions allow for easy conversion from strings or detailed statuses 
/// to high-level execution states, facilitating process orchestration.
/// </remarks>
public static class BdoProcessExecutionStateExtensions
{
    /// <summary>
    /// Converts a string representation to a <see cref="BdoProcessExecutionState"/>.
    /// </summary>
    /// <param name="st">The execution state string.</param>
    /// <returns>Returns the corresponding state, or <see cref="BdoProcessExecutionState.None"/> if invalid.</returns>
    public static BdoProcessExecutionState ToState(this string st)
    {
        if (!Enum.TryParse(st, true, out BdoProcessExecutionState state))
        {
            state = BdoProcessExecutionState.None;
        }

        return state;
    }

    /// <summary>
    /// Maps a detailed <see cref="BdoProcessExecutionStatus"/> to its corresponding high-level <see cref="BdoProcessExecutionState"/>.
    /// </summary>
    /// <param name="status">The detailed status to consider.</param>
    /// <returns>Returns <see cref="BdoProcessExecutionState.Ended"/> for any final status, 
    /// <see cref="BdoProcessExecutionState.Pending"/> for active ones, otherwise <see cref="BdoProcessExecutionState.None"/>.</returns>
    public static BdoProcessExecutionState ToState(this BdoProcessExecutionStatus status)
    {
        switch (status)
        {
            // Tout ce qui définit une fin de cycle (succès ou échec)
            case BdoProcessExecutionStatus.Completed:
            case BdoProcessExecutionStatus.Stopped:
            case BdoProcessExecutionStatus.Stopped_Error:
            case BdoProcessExecutionStatus.Stopped_Exception:
            case BdoProcessExecutionStatus.Stopped_User:
                return BdoProcessExecutionState.Ended;

            // Tout ce qui définit une activité en cours ou prévue
            case BdoProcessExecutionStatus.Queueing:
            case BdoProcessExecutionStatus.Waiting:
            case BdoProcessExecutionStatus.Processing:
            case BdoProcessExecutionStatus.Paused: // Note: On pourrait aussi ajouter Paused ici
                return BdoProcessExecutionState.Pending;

            case BdoProcessExecutionStatus.None:
            case BdoProcessExecutionStatus.NothingDone:
            default:
                break;
        }

        return BdoProcessExecutionState.None;
    }
}