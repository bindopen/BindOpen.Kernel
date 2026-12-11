using BindOpen.Logging.Logs;
using System;
namespace BindOpen.Logging.Events;

/// <summary>
/// This static class provides extensions to IBdoLogEvent class.
/// </summary>
/// <seealso cref="IBdoLogEvent"/>
public static class IBdoLogEventExtensions
{
    /// <summary>
    /// Gets the maximum event kind of the specified event.
    /// </summary>
    /// <typeparam name="T">The type of the log event.</typeparam>
    /// <param name="ev">The event to consider.</param>
    /// <param name="isRecursive">Indicates whether the search is recursive.</param>
    /// <param name="kinds">The kinds to consider. When empty, all kinds are considered.</param>
    /// <returns>The maximum event kind found in the event's log, or the kind of the event itself.</returns>
    public static BdoEventKinds GetMaxEventKind<T>(
        this T ev,
        bool isRecursive = true,
        params BdoEventKinds[] kinds)
        where T : IBdoLogEvent
    {
        BdoEventKinds eventKind = BdoEventKinds.None;

        if (ev?.Log != null)
        {
            eventKind = ev.Log.GetMaxEventKind(isRecursive, kinds);
        }

        if (eventKind == BdoEventKinds.None)
        {
            eventKind = ev?.Kind ?? BdoEventKinds.None;
        }

        return eventKind;
    }
}
