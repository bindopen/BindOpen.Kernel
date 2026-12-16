using BindOpen.Logging.Events;
using BindOpen.Logging.Formatters;
using BindOpen.Logging.Process;
using System;
using System.Collections.Generic;

namespace BindOpen.Logging;

/// <summary>
/// This class represents a log event extension.
/// </summary>
public static class BdoLogEventExtensions
{
    private static class FormatterCache<T> where T : IBdoLoggerFormatter, new()
    {
        public static readonly T Instance = new();
    }

    // Gets -------------------------

    /// <summary>
    /// Gets the events of the specified kinds from the given list of log events.
    /// </summary>
    /// <param name="logEvents">The log events to consider. May be <see langword="null"/>.</param>
    /// <param name="kinds">The event kinds to filter on. When empty, all events are returned.</param>
    /// <returns>The filtered list of log events; an empty list if <paramref name="logEvents"/> is <see langword="null"/>.</returns>
    public static List<IBdoLogEvent> GetEvents(
        this IList<IBdoLogEvent> logEvents,
        params BdoEventKinds[] kinds)
    {
        if (logEvents == null || logEvents.Count == 0)
        {
            return [];
        }

        if (kinds == null || kinds.Length == 0)
        {
            return [.. logEvents];
        }

        var result = new List<IBdoLogEvent>();
        for (var i = 0; i < logEvents.Count; i++)
        {
            var ev = logEvents[i];
            if (ev != null && Array.IndexOf(kinds, ev.Kind) >= 0)
            {
                result.Add(ev);
            }
        }

        return result;
    }

    private static List<IBdoLogEvent> GetEventsSingle(
        IList<IBdoLogEvent> logEvents,
        BdoEventKinds kind)
    {
        if (logEvents == null || logEvents.Count == 0)
        {
            return [];
        }

        var result = new List<IBdoLogEvent>();
        for (var i = 0; i < logEvents.Count; i++)
        {
            var ev = logEvents[i];
            if (ev != null && ev.Kind == kind)
            {
                result.Add(ev);
            }
        }

        return result;
    }

    private static List<IBdoLogEvent> GetEventsDouble(
        IList<IBdoLogEvent> logEvents,
        BdoEventKinds kind1,
        BdoEventKinds kind2)
    {
        if (logEvents == null || logEvents.Count == 0)
        {
            return [];
        }

        var result = new List<IBdoLogEvent>();
        for (var i = 0; i < logEvents.Count; i++)
        {
            var ev = logEvents[i];
            if (ev != null && (ev.Kind == kind1 || ev.Kind == kind2))
            {
                result.Add(ev);
            }
        }

        return result;
    }

    private static List<IBdoLogEvent> GetEventsTriple(
        IList<IBdoLogEvent> logEvents,
        BdoEventKinds kind1,
        BdoEventKinds kind2,
        BdoEventKinds kind3)
    {
        if (logEvents == null || logEvents.Count == 0)
        {
            return [];
        }

        var result = new List<IBdoLogEvent>();
        for (var i = 0; i < logEvents.Count; i++)
        {
            var ev = logEvents[i];
            if (ev != null && (ev.Kind == kind1 || ev.Kind == kind2 || ev.Kind == kind3))
            {
                result.Add(ev);
            }
        }

        return result;
    }

    /// <summary>
    /// Gets the warnings of the specified log events.
    /// </summary>
    /// <param name="logEvents">The log events to consider. May be <see langword="null"/>.</param>
    /// <returns>The list of warning events; an empty list if <paramref name="logEvents"/> is <see langword="null"/>.</returns>
    public static List<IBdoLogEvent> GetWarnings(this IList<IBdoLogEvent> logEvents)
        => GetEventsSingle(logEvents, BdoEventKinds.Warning);

    /// <summary>
    /// Gets the errors of the specified log events.
    /// </summary>
    /// <param name="logEvents">The log events to consider. May be <see langword="null"/>.</param>
    /// <returns>The list of error events; an empty list if <paramref name="logEvents"/> is <see langword="null"/>.</returns>
    public static List<IBdoLogEvent> GetErrors(this IList<IBdoLogEvent> logEvents)
        => GetEventsSingle(logEvents, BdoEventKinds.Error);

    /// <summary>
    /// Gets the exceptions of the specified log events.
    /// </summary>
    /// <param name="logEvents">The log events to consider. May be <see langword="null"/>.</param>
    /// <returns>The list of exception events; an empty list if <paramref name="logEvents"/> is <see langword="null"/>.</returns>
    public static List<IBdoLogEvent> GetExceptions(this IList<IBdoLogEvent> logEvents)
        => GetEventsSingle(logEvents, BdoEventKinds.Exception);

    /// <summary>
    /// Gets the messages of the specified log events.
    /// </summary>
    /// <param name="logEvents">The log events to consider. May be <see langword="null"/>.</param>
    /// <returns>The list of message events; an empty list if <paramref name="logEvents"/> is <see langword="null"/>.</returns>
    public static List<IBdoLogEvent> GetMessages(this IList<IBdoLogEvent> logEvents)
        => GetEventsSingle(logEvents, BdoEventKinds.Message);

    /// <summary>
    /// Gets the errors or exceptions of the specified log events.
    /// </summary>
    /// <param name="logEvents">The log events to consider. May be <see langword="null"/>.</param>
    /// <returns>The list of error and exception events; an empty list if <paramref name="logEvents"/> is <see langword="null"/>.</returns>
    public static List<IBdoLogEvent> GetErrorOrExceptions(this IList<IBdoLogEvent> logEvents)
        => GetEventsDouble(logEvents, BdoEventKinds.Error, BdoEventKinds.Exception);

    /// <summary>
    /// Gets the warnings, errors or exceptions of the specified log events.
    /// </summary>
    /// <param name="logEvents">The log events to consider. May be <see langword="null"/>.</param>
    /// <returns>The list of warning, error and exception events; an empty list if <paramref name="logEvents"/> is <see langword="null"/>.</returns>
    public static List<IBdoLogEvent> GetErrorOrExceptionOrWarnings(this IList<IBdoLogEvent> logEvents)
        => GetEventsTriple(logEvents, BdoEventKinds.Warning, BdoEventKinds.Error, BdoEventKinds.Exception);

    /// <summary>
    /// Determines the <see cref="BdoProcessExecutionStatus"/> from the specified log events.
    /// </summary>
    /// <param name="events">The log events to consider. May be <see langword="null"/>.</param>
    /// <returns>The resulting <see cref="BdoProcessExecutionStatus"/>.</returns>
    public static BdoProcessExecutionStatus GetStatus(this IList<IBdoLogEvent> events)
    {
        if (events == null)
        {
            return BdoProcessExecutionStatus.None;
        }

        var hasError = false;
        for (var i = 0; i < events.Count; i++)
        {
            var kind = events[i]?.Kind;
            if (kind == BdoEventKinds.Exception)
            {
                return BdoProcessExecutionStatus.Stopped_Exception;
            }

            if (kind == BdoEventKinds.Error)
            {
                hasError = true;
            }
        }

        return hasError
            ? BdoProcessExecutionStatus.Stopped_Error
            : BdoProcessExecutionStatus.Completed;
    }

    // Has --------------------------

    /// <summary>
    /// Indicates whether this instance has the specified events.
    /// </summary>
    /// <param name="logEvents">The log events to consider.</param>
    /// <param name="kinds">The event kinds to consider.</param>
    /// <returns>True if this instance has the specified events. False otherwise.</returns>
    public static bool Has(
        this IList<IBdoLogEvent> logEvents,
        params BdoEventKinds[] kinds)
    {
        if (logEvents == null || kinds == null || kinds.Length == 0)
        {
            return false;
        }

        for (var i = 0; i < logEvents.Count; i++)
        {
            var ev = logEvents[i];
            if (ev != null && Array.IndexOf(kinds, ev.Kind) >= 0)
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasSingle(IList<IBdoLogEvent> logEvents, BdoEventKinds kind)
    {
        if (logEvents == null)
        {
            return false;
        }

        for (var i = 0; i < logEvents.Count; i++)
        {
            var ev = logEvents[i];
            if (ev != null && ev.Kind == kind)
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasDouble(
        IList<IBdoLogEvent> logEvents,
        BdoEventKinds kind1,
        BdoEventKinds kind2)
    {
        if (logEvents == null)
        {
            return false;
        }

        for (var i = 0; i < logEvents.Count; i++)
        {
            var ev = logEvents[i];
            if (ev != null && (ev.Kind == kind1 || ev.Kind == kind2))
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasTriple(
        IList<IBdoLogEvent> logEvents,
        BdoEventKinds kind1,
        BdoEventKinds kind2,
        BdoEventKinds kind3)
    {
        if (logEvents == null)
        {
            return false;
        }

        for (var i = 0; i < logEvents.Count; i++)
        {
            var ev = logEvents[i];
            if (ev != null && (ev.Kind == kind1 || ev.Kind == kind2 || ev.Kind == kind3))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Indicates whether this instance has any warnings.
    /// </summary>
    /// <param name="logEvents">The log events to consider.</param>
    /// <returns>True if this instance has the specified events. False otherwise.</returns>
    public static bool HasWarnings(this IList<IBdoLogEvent> logEvents)
        => HasSingle(logEvents, BdoEventKinds.Warning);

    /// <summary>
    /// Indicates whether this instance has any errors.
    /// </summary>
    /// <param name="logEvents">The log events to consider.</param>
    /// <returns>True if this instance has the specified events. False otherwise.</returns>
    public static bool HasErrors(this IList<IBdoLogEvent> logEvents)
        => HasSingle(logEvents, BdoEventKinds.Error);

    /// <summary>
    /// Indicates whether this instance has any exceptions.
    /// </summary>
    /// <param name="logEvents">The log events to consider.</param>
    /// <returns>True if this instance has the specified events. False otherwise.</returns>
    public static bool HasExceptions(this IList<IBdoLogEvent> logEvents)
        => HasSingle(logEvents, BdoEventKinds.Exception);

    /// <summary>
    /// Indicates whether this instance has any messages.
    /// </summary>
    /// <param name="logEvents">The log events to consider.</param>
    /// <returns>True if this instance has the specified events. False otherwise.</returns>
    public static bool HasMessages(this IList<IBdoLogEvent> logEvents)
        => HasSingle(logEvents, BdoEventKinds.Message);

    /// <summary>
    /// Indicates whether this instance has any errors or exceptions.
    /// </summary>
    /// <param name="logEvents">The log events to consider.</param>
    /// <returns>True if this instance has the specified events. False otherwise.</returns>
    public static bool HasErrorsOrExceptions(this IList<IBdoLogEvent> logEvents)
        => HasDouble(logEvents, BdoEventKinds.Error, BdoEventKinds.Exception);

    /// <summary>
    /// Indicates whether this instance has any warnings, errors or exceptions.
    /// </summary>
    /// <param name="logEvents">The log events to consider.</param>
    /// <returns>True if this instance has the specified events. False otherwise.</returns>
    public static bool HasErrorOrExceptionOrWarnings(this IList<IBdoLogEvent> logEvents)
        => HasTriple(logEvents, BdoEventKinds.Warning, BdoEventKinds.Error, BdoEventKinds.Exception);

    /// <summary>
    /// Converts the specified event to a string using the specified formatter.
    /// </summary>
    /// <typeparam name="T">The type of the logger formatter to use.</typeparam>
    /// <param name="ev">The event to consider.</param>
    /// <returns>The string representation of the specified event, formatted by <typeparamref name="T"/>.</returns>
    public static string ToString<T>(this IBdoLogEvent ev)
        where T : IBdoLoggerFormatter, new()
    {
        return ev == null ? null : FormatterCache<T>.Instance.Format(ev);
    }
}