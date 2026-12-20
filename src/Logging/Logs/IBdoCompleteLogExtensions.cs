using BindOpen.Data;
using BindOpen.Data.Helpers;
using BindOpen.Logging.Events;
using System;
using System.Collections.Generic;

namespace BindOpen.Logging.Logs;

/// <summary>
/// This static class provides extensions to <see cref="IBdoCompleteLog"/>.
/// </summary>
public static partial class IBdoCompleteLogExtensions
{
    // Children ---------------------

    /// <summary>
    /// Gets the child logs of the specified log.
    /// </summary>
    public static IEnumerable<IBdoLog> Children<T>(
        this T log,
        Predicate<IBdoLog> filter = null,
        bool isRecursive = false)
        where T : IBdoLog
    {
        if (log is not IBdoCompleteLog dynamicLog)
        {
            return null;
        }

        var result = new List<IBdoLog>();
        CollectChildren(dynamicLog, filter, isRecursive, result);
        return result;
    }

    /// <summary>
    /// Gets the first child log matching the specified filter.
    /// </summary>
    public static IBdoLog Child<T>(
        this T log,
        Predicate<IBdoLog> filter = null,
        bool isRecursive = false)
        where T : IBdoLog
    {
        if (log is not IBdoCompleteLog dynamicLog || dynamicLog._Events == null)
        {
            return null;
        }

        var events = dynamicLog._Events;
        for (var i = 0; i < events.Count; i++)
        {
            var childLog = events[i]?.Log;
            if (childLog == null)
            {
                continue;
            }

            if (filter == null || filter(childLog))
            {
                return childLog;
            }

            if (isRecursive)
            {
                var subChild = childLog.Child(filter, true);
                if (subChild != null)
                {
                    return subChild;
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Determines whether the specified log has at least one child log matching the filter.
    /// </summary>
    public static bool HasChild<T>(
        this T log,
        Predicate<IBdoLog> filter = null,
        bool isRecursive = false)
        where T : IBdoLog
    {
        if (log is not IBdoCompleteLog dynamicLog || dynamicLog._Events == null)
        {
            return false;
        }

        var events = dynamicLog._Events;
        for (var i = 0; i < events.Count; i++)
        {
            var childLog = events[i]?.Log;
            if (childLog == null)
            {
                continue;
            }

            if (filter == null || filter(childLog))
            {
                return true;
            }

            if (isRecursive && childLog.HasChild(filter, true))
            {
                return true;
            }
        }

        return false;
    }

    // Events -----------------------

    /// <summary>
    /// Gets the maximum event kind present in the specified log.
    /// </summary>
    public static BdoEventKinds GetMaxEventKind<T>(
        this T log,
        bool isRecursive = true,
        params ReadOnlySpan<BdoEventKinds> kinds)
        where T : IBdoCompleteLog
    {
        if (log == null)
        {
            return BdoEventKinds.None;
        }

        var maxKind = BdoEventKinds.None;
        ComputeMaxEventKind(log, isRecursive, kinds, ref maxKind);
        return maxKind;
    }

    /// <summary>
    /// Gets the events of the specified log matching the filter.
    /// </summary>
    public static IEnumerable<IBdoLogEvent> Events<T>(
        this T log,
        Predicate<IBdoLogEvent> filter = null,
        bool isRecursive = true)
        where T : IBdoLog
    {
        if (log is not IBdoCompleteLog dynamicLog)
        {
            return [];
        }

        var result = new List<IBdoLogEvent>();
        CollectEvents(dynamicLog, filter, isRecursive, result);
        return result;
    }

    /// <summary>
    /// Gets the events of the specified log matching the given kinds.
    /// </summary>
    public static IEnumerable<IBdoLogEvent> Events<T>(
        this T log,
        bool isRecursive = true,
        params ReadOnlySpan<BdoEventKinds> kinds)
        where T : IBdoLog
    {
        if (log is not IBdoCompleteLog dynamicLog)
        {
            return null;
        }

        if (kinds.IsEmpty)
        {
            return dynamicLog.Events(null, isRecursive);
        }

        var result = new List<IBdoLogEvent>();
        CollectEventsByKinds(dynamicLog, kinds, isRecursive, result);
        return result;
    }

    /// <summary>
    /// Returns the first event of this instance matching the specified filter.
    /// </summary>
    public static IBdoLogEvent Event<T>(
        this T log,
        Predicate<IBdoLogEvent> filter = null,
        bool isRecursive = false)
        where T : IBdoLog
    {
        if (log is not IBdoCompleteLog dynamicLog || dynamicLog._Events == null)
        {
            return null;
        }

        var events = dynamicLog._Events;
        for (var i = 0; i < events.Count; i++)
        {
            var ev = events[i];
            if (ev != null && (filter == null || filter(ev)))
            {
                return ev;
            }
        }

        if (isRecursive)
        {
            for (var i = 0; i < events.Count; i++)
            {
                var childLog = events[i]?.Log;
                if (childLog != null)
                {
                    var childEvent = childLog.Event(filter, true);
                    if (childEvent != null)
                    {
                        return childEvent;
                    }
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Returns the event of this instance with the specified identifier.
    /// </summary>
    public static IBdoLogEvent Event<T>(
        this T log,
        string id,
        bool isRecursive = false)
        where T : IBdoLog
    {
        if (string.IsNullOrEmpty(id) || log is not IBdoCompleteLog dynamicLog)
        {
            return null;
        }

        return dynamicLog.Event(q => q.BdoKeyEquals(id), isRecursive);
    }

    /// <summary>
    /// Determines whether the specified log contains at least one event matching the filter.
    /// </summary>
    public static bool HasEvent<T>(
        this T log,
        Predicate<IBdoLogEvent> filter = null,
        bool isRecursive = true)
        where T : IBdoLog
    {
        if (log is not IBdoCompleteLog dynamicLog || dynamicLog._Events == null)
        {
            return false;
        }

        var events = dynamicLog._Events;
        for (var i = 0; i < events.Count; i++)
        {
            var ev = events[i];
            if (ev != null && (filter == null || filter(ev)))
            {
                return true;
            }
        }

        if (isRecursive)
        {
            for (var i = 0; i < events.Count; i++)
            {
                var childLog = events[i]?.Log;
                if (childLog != null && childLog.HasEvent(filter, true))
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether the specified log contains at least one event of the given kinds.
    /// </summary>
    public static bool HasEvent<T>(
        this T log,
        bool isRecursive = true,
        params ReadOnlySpan<BdoEventKinds> kinds)
        where T : IBdoLog
    {
        if (log is not IBdoCompleteLog dynamicLog || kinds.IsEmpty)
        {
            return false;
        }

        return HasSpanEventKind(dynamicLog, isRecursive, kinds);
    }

    // Helpers ----------------------

    private static void CollectChildren(
        IBdoCompleteLog log,
        Predicate<IBdoLog> filter,
        bool isRecursive,
        List<IBdoLog> result)
    {
        var events = log._Events;
        if (events == null)
        {
            return;
        }

        for (var i = 0; i < events.Count; i++)
        {
            var childLog = events[i]?.Log;
            if (childLog == null)
            {
                continue;
            }

            if (filter == null || filter(childLog))
            {
                result.Add(childLog);
            }

            if (isRecursive)
            {
                CollectChildren(childLog, filter, true, result);
            }
        }
    }

    private static void CollectEvents(
        IBdoCompleteLog log,
        Predicate<IBdoLogEvent> filter,
        bool isRecursive,
        List<IBdoLogEvent> result)
    {
        var events = log._Events;
        if (events == null)
        {
            return;
        }

        for (var i = 0; i < events.Count; i++)
        {
            var ev = events[i];
            if (ev == null)
            {
                continue;
            }

            if (filter == null || filter(ev))
            {
                result.Add(ev);
            }

            if (isRecursive && ev.Log != null)
            {
                CollectEvents(ev.Log, filter, true, result);
            }
        }
    }

    private static void CollectEventsByKinds(
        IBdoCompleteLog log,
        ReadOnlySpan<BdoEventKinds> kinds,
        bool isRecursive,
        List<IBdoLogEvent> result)
    {
        var events = log._Events;
        if (events == null)
        {
            return;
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
                result.Add(ev);
            }

            if (isRecursive && ev.Log != null)
            {
                CollectEventsByKinds(ev.Log, kinds, true, result);
            }
        }
    }

    private static void ComputeMaxEventKind(
        IBdoCompleteLog log,
        bool isRecursive,
        ReadOnlySpan<BdoEventKinds> kinds,
        ref BdoEventKinds maxKind)
    {
        var events = log._Events;
        if (events == null)
        {
            return;
        }

        var hasKindFilter = !kinds.IsEmpty;
        for (var i = 0; i < events.Count; i++)
        {
            var ev = events[i];
            if (ev == null)
            {
                continue;
            }

            var kind = ev.Kind;
            if (kind > maxKind && (!hasKindFilter || kinds.Contains(kind)))
            {
                maxKind = kind;
            }

            if (isRecursive && ev.Log != null)
            {
                ComputeMaxEventKind(ev.Log, true, kinds, ref maxKind);
            }
        }
    }
}