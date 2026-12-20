using BindOpen.Logging.Events;
using System;
using System.Collections.Generic;

namespace BindOpen.Logging.Logs;

/// <summary>
/// This static class provides event-querying extensions to <see cref="IBdoLog"/> and <see cref="IBdoCompleteLog"/>.
/// </summary>
public static partial class IBdoCompleteLogExtensions
{
    /// <summary>
    /// Gets the checkpoint events of the specified log.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="isRecursive">Indicates whether the search is recursive.</param>
    /// <param name="filter">Optional predicate to further filter the matching events.</param>
    /// <returns>The matching checkpoint events.</returns>
    public static IEnumerable<IBdoLogEvent> Checkpoints(
        this IBdoLog log,
        bool isRecursive = true,
        Predicate<IBdoLogEvent> filter = null)
        => EventsByKind(log, BdoEventKinds.Checkpoint, isRecursive, filter);

    /// <summary>
    /// Gets the error events of the specified log.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="isRecursive">Indicates whether the search is recursive.</param>
    /// <param name="filter">Optional predicate to further filter the matching events.</param>
    /// <returns>The matching error events.</returns>
    public static IEnumerable<IBdoLogEvent> Errors(
        this IBdoLog log,
        bool isRecursive = true,
        Predicate<IBdoLogEvent> filter = null)
        => EventsByKind(log, BdoEventKinds.Error, isRecursive, filter);

    /// <summary>
    /// Gets the exception events of the specified log.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="isRecursive">Indicates whether the search is recursive.</param>
    /// <param name="filter">Optional predicate to further filter the matching events.</param>
    /// <returns>The matching exception events.</returns>
    public static IEnumerable<IBdoLogEvent> Exceptions(
        this IBdoLog log,
        bool isRecursive = true,
        Predicate<IBdoLogEvent> filter = null)
        => EventsByKind(log, BdoEventKinds.Exception, isRecursive, filter);

    /// <summary>
    /// Gets the message events of the specified log.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="isRecursive">Indicates whether the search is recursive.</param>
    /// <param name="filter">Optional predicate to further filter the matching events.</param>
    /// <returns>The matching message events.</returns>
    public static IEnumerable<IBdoLogEvent> Messages(
        this IBdoLog log,
        bool isRecursive = true,
        Predicate<IBdoLogEvent> filter = null)
        => EventsByKind(log, BdoEventKinds.Message, isRecursive, filter);

    /// <summary>
    /// Gets the warning events of the specified log.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="isRecursive">Indicates whether the search is recursive.</param>
    /// <param name="filter">Optional predicate to further filter the matching events.</param>
    /// <returns>The matching warning events.</returns>
    public static IEnumerable<IBdoLogEvent> Warnings(
        this IBdoLog log,
        bool isRecursive = true,
        Predicate<IBdoLogEvent> filter = null)
        => EventsByKind(log, BdoEventKinds.Warning, isRecursive, filter);

    private static List<IBdoLogEvent> EventsByKind(
        IBdoLog log,
        BdoEventKinds kind,
        bool isRecursive,
        Predicate<IBdoLogEvent> filter)
    {
        if (log is not IBdoCompleteLog dynamicLog)
        {
            return [];
        }

        var result = new List<IBdoLogEvent>();
        CollectEventsByKind(dynamicLog, kind, filter, isRecursive, result);
        return result;
    }

    private static void CollectEventsByKind(
        IBdoCompleteLog log,
        BdoEventKinds kind,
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

            if (ev.Kind == kind && (filter == null || filter(ev)))
            {
                result.Add(ev);
            }

            if (isRecursive && ev.Log != null)
            {
                CollectEventsByKind(ev.Log, kind, filter, true, result);
            }
        }
    }
}