using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using System;

namespace BindOpen.Logging.Events;

/// <summary>
/// This static class provides extensions to <see cref="IBdoLogEvent"/>.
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
    /// <returns>The maximum event kind found in the event's log, or the kind of the event itself.</returns>
    public static BdoEventKinds GetMaxEventKind<T>(
        this T ev,
        bool isRecursive = true)
        where T : IBdoLogEvent
    {
        if (ev == null)
        {
            return BdoEventKinds.None;
        }

        var eventKind = ev.Log != null
            ? ev.Log.GetMaxEventKind(isRecursive)
            : BdoEventKinds.None;

        return eventKind == BdoEventKinds.None
            ? ev.Kind
            : eventKind;
    }

    /// <summary>
    /// Gets the maximum event kind of the specified event filtered by the given kinds.
    /// </summary>
    /// <typeparam name="T">The type of the log event.</typeparam>
    /// <param name="ev">The event to consider.</param>
    /// <param name="isRecursive">Indicates whether the search is recursive.</param>
    /// <param name="kinds">The kinds to consider. When empty, all kinds are considered.</param>
    /// <returns>The maximum matching event kind found in the event's log or the event itself.</returns>
    public static BdoEventKinds GetMaxEventKind<T>(
        this T ev,
        bool isRecursive = true,
        params BdoEventKinds[] kinds)
        where T : IBdoLogEvent
    {
        if (ev == null)
        {
            return BdoEventKinds.None;
        }

        if (kinds == null || kinds.Length == 0)
        {
            return ev.GetMaxEventKind(isRecursive);
        }

        var eventKind = ev.Log != null
            ? ev.Log.GetMaxEventKind(isRecursive, kinds)
            : BdoEventKinds.None;

        if (eventKind == BdoEventKinds.None && Array.IndexOf(kinds, ev.Kind) >= 0)
        {
            eventKind = ev.Kind;
        }

        return eventKind;
    }
}