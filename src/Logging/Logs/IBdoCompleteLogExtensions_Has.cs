using BindOpen.Logging.Events;
using System;

namespace BindOpen.Logging.Logs;

/// <summary>
/// This static class provides event-presence extensions to <see cref="IBdoLog"/> and <see cref="IBdoCompleteLog"/>.
/// </summary>
public static partial class IBdoCompleteLogExtensions
{
    /// <summary>
    /// Determines whether the specified log contains at least one event of the given kinds (non-recursively).
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="kinds">The event kinds to check for.</param>
    /// <returns><see langword="true"/> if a matching event exists; otherwise, <see langword="false"/>.</returns>
    public static bool HasEvent(this IBdoLog log, params ReadOnlySpan<BdoEventKinds> kinds)
        => log.HasEvent(false, kinds);

    /// <summary>
    /// Determines whether the specified log contains at least one event of the given kinds.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="isRecursive">Indicates whether the search is recursive.</param>
    /// <param name="kinds">The event kinds to check for.</param>
    /// <returns><see langword="true"/> if a matching event exists; otherwise, <see langword="false"/>.</returns>
    public static bool HasEvent(this IBdoLog log, bool isRecursive, params ReadOnlySpan<BdoEventKinds> kinds)
    {
        if (log is not IBdoCompleteLog dynamicLog || kinds.IsEmpty)
        {
            return false;
        }

        return HasSpanEventKind(dynamicLog, isRecursive, kinds);
    }

    /// <summary>
    /// Determines whether the specified log contains at least one checkpoint event.
    /// </summary>
    public static bool HasCheckpoint(this IBdoLog log, bool isRecursive = true)
        => log is IBdoCompleteLog dynamicLog && HasSingleEventKind(dynamicLog, isRecursive, BdoEventKinds.Checkpoint);

    /// <summary>
    /// Determines whether the specified log contains at least one error event.
    /// </summary>
    public static bool HasError(this IBdoLog log, bool isRecursive = true)
        => log is IBdoCompleteLog dynamicLog && HasSingleEventKind(dynamicLog, isRecursive, BdoEventKinds.Error);

    /// <summary>
    /// Determines whether the specified log contains at least one exception event.
    /// </summary>
    public static bool HasException(this IBdoLog log, bool isRecursive = true)
        => log is IBdoCompleteLog dynamicLog && HasSingleEventKind(dynamicLog, isRecursive, BdoEventKinds.Exception);

    /// <summary>
    /// Determines whether the specified log contains at least one message event.
    /// </summary>
    public static bool HasMessage(this IBdoLog log, bool isRecursive = true)
        => log is IBdoCompleteLog dynamicLog && HasSingleEventKind(dynamicLog, isRecursive, BdoEventKinds.Message);

    /// <summary>
    /// Determines whether the specified log contains at least one warning event.
    /// </summary>
    public static bool HasWarning(this IBdoLog log, bool isRecursive = true)
        => log is IBdoCompleteLog dynamicLog && HasSingleEventKind(dynamicLog, isRecursive, BdoEventKinds.Warning);

    /// <summary>
    /// Determines whether the specified log contains any error or exception events.
    /// </summary>
    public static bool HasErrorOrException(this IBdoLog log, bool isRecursive = true)
        => log is IBdoCompleteLog dynamicLog && HasTwoEventKinds(
            dynamicLog,
            isRecursive,
            BdoEventKinds.Error,
            BdoEventKinds.Exception);

    /// <summary>
    /// Determines whether the specified log contains any warning, error, or exception events.
    /// </summary>
    public static bool HasErrorOrExceptionOrWarning(this IBdoLog log, bool isRecursive = true)
        => log is IBdoCompleteLog dynamicLog && HasThreeEventKinds(
            dynamicLog,
            isRecursive,
            BdoEventKinds.Warning,
            BdoEventKinds.Error,
            BdoEventKinds.Exception);

    // Helpers ----------------------

    private static bool HasSingleEventKind(IBdoCompleteLog log, bool isRecursive, BdoEventKinds kind)
    {
        var events = log._Events;
        if (events == null)
        {
            return false;
        }

        for (var i = 0; i < events.Count; i++)
        {
            var ev = events[i];
            if (ev == null)
            {
                continue;
            }

            if (ev.Kind == kind)
            {
                return true;
            }

            if (isRecursive && ev.Log != null && HasSingleEventKind(ev.Log, true, kind))
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasTwoEventKinds(
        IBdoCompleteLog log,
        bool isRecursive,
        BdoEventKinds first,
        BdoEventKinds second)
    {
        var events = log._Events;
        if (events == null)
        {
            return false;
        }

        for (var i = 0; i < events.Count; i++)
        {
            var ev = events[i];
            if (ev == null)
            {
                continue;
            }

            var kind = ev.Kind;
            if (kind == first || kind == second)
            {
                return true;
            }

            if (isRecursive && ev.Log != null && HasTwoEventKinds(ev.Log, true, first, second))
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasThreeEventKinds(
        IBdoCompleteLog log,
        bool isRecursive,
        BdoEventKinds first,
        BdoEventKinds second,
        BdoEventKinds third)
    {
        var events = log._Events;
        if (events == null)
        {
            return false;
        }

        for (var i = 0; i < events.Count; i++)
        {
            var ev = events[i];
            if (ev == null)
            {
                continue;
            }

            var kind = ev.Kind;
            if (kind == first || kind == second || kind == third)
            {
                return true;
            }

            if (isRecursive && ev.Log != null && HasThreeEventKinds(ev.Log, true, first, second, third))
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasSpanEventKind(IBdoCompleteLog log, bool isRecursive, ReadOnlySpan<BdoEventKinds> kinds)
    {
        var events = log._Events;
        if (events == null)
        {
            return false;
        }

        for (var i = 0; i < events.Count; i++)
        {
            var ev = events[i];
            if (ev == null)
            {
                continue;
            }

            if (kinds.Contains(ev.Kind))
            {
                return true;
            }

            if (isRecursive && ev.Log != null && HasSpanEventKind(ev.Log, true, kinds))
            {
                return true;
            }
        }

        return false;
    }
}