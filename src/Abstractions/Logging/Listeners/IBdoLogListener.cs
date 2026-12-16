using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;

namespace BindOpen.Logging.Listeners;

/// <summary>
/// Listens to real-time changes occurring within an <see cref="IBdoLog"/> tree.
/// </summary>
public interface IBdoLogListener
{
    /// <summary>
    /// Called when an event is added to a log node in the tree.
    /// </summary>
    /// <param name="ev">The added log event.</param>
    /// <param name="log">The log node that received the event.</param>
    /// <param name="depth">The relative depth of <paramref name="log"/> from the listener's node (0 for self).</param>
    void OnEventAdded(IBdoEvent ev, IBdoLog log, int depth) { }

    /// <summary>
    /// Called when the execution state or status of a log node is updated.
    /// </summary>
    /// <param name="log">The updated log node.</param>
    /// <param name="depth">The relative depth of <paramref name="log"/> from the listener's node (0 for self).</param>
    void OnExecutionUpdated(IBdoLog log, int depth) { }

    /// <summary>
    /// Called when the detail metadata of a log node is updated.
    /// </summary>
    /// <param name="log">The updated log node.</param>
    /// <param name="depth">The relative depth of <paramref name="log"/> from the listener's node (0 for self).</param>
    void OnDetailUpdated(IBdoLog log, int depth) { }
}