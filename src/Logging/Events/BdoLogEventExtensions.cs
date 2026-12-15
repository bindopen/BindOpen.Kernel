using BindOpen.Logging.Events;
using BindOpen.Logging.Loggers;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Logging;

/// <summary>
/// This class represents a log event extension.
/// </summary>
public static class BdoLogEventExtensions
{
    // Gets -------------------------

    /// <summary>
    /// Gets the events of the specified kinds from the given list of log events.
    /// </summary>
    /// <param name="logEvents">The log events to consider. May be <see langword="null"/>.</param>
    /// <param name="kinds">The event kinds to filter on. When empty, all events are returned.</param>
    /// <returns>The filtered list of log events; an empty list if <paramref name="logEvents"/> is <see langword="null"/>.</returns>
    public static List<IBdoLogEvent> GetEvents(
        this List<IBdoLogEvent> logEvents,
        params BdoEventKinds[] kinds)
    {
        return logEvents == null ? [] : [.. logEvents.Where(p => kinds.Length == 0 || kinds.Contains(p.Kind))];
    }

    /// <summary>
    /// Gets the warnings of the specified log events.
    /// </summary>
    /// <param name="logEvents">The log events to consider. May be <see langword="null"/>.</param>
    /// <returns>The list of warning events; an empty list if <paramref name="logEvents"/> is <see langword="null"/>.</returns>
    public static List<IBdoLogEvent> GetWarnings(
        this List<IBdoLogEvent> logEvents)
    {
        return logEvents.GetEvents(BdoEventKinds.Warning);
    }

    /// <summary>
    /// Gets the errors of the specified log events.
    /// </summary>
    /// <param name="logEvents">The log events to consider. May be <see langword="null"/>.</param>
    /// <returns>The list of error events; an empty list if <paramref name="logEvents"/> is <see langword="null"/>.</returns>
    public static List<IBdoLogEvent> GetErrors(
        this List<IBdoLogEvent> logEvents)
    {
        return logEvents.GetEvents(BdoEventKinds.Error);
    }

    /// <summary>
    /// Gets the exceptions of the specified log events.
    /// </summary>
    /// <param name="logEvents">The log events to consider. May be <see langword="null"/>.</param>
    /// <returns>The list of exception events; an empty list if <paramref name="logEvents"/> is <see langword="null"/>.</returns>
    public static List<IBdoLogEvent> GetExceptions(
        this List<IBdoLogEvent> logEvents)
    {
        return logEvents.GetEvents(BdoEventKinds.Exception);
    }

    /// <summary>
    /// Gets the messages of the specified log events.
    /// </summary>
    /// <param name="logEvents">The log events to consider. May be <see langword="null"/>.</param>
    /// <returns>The list of message events; an empty list if <paramref name="logEvents"/> is <see langword="null"/>.</returns>
    public static List<IBdoLogEvent> GetMessages(
        this List<IBdoLogEvent> logEvents)
    {
        return logEvents.GetEvents(BdoEventKinds.Message);
    }

    /// <summary>
    /// Gets the errors or exceptions of the specified log events.
    /// </summary>
    /// <param name="logEvents">The log events to consider. May be <see langword="null"/>.</param>
    /// <returns>The list of error and exception events; an empty list if <paramref name="logEvents"/> is <see langword="null"/>.</returns>
    public static List<IBdoLogEvent> GetErrorOrExceptions(
        this List<IBdoLogEvent> logEvents)
    {
        return logEvents.GetEvents(BdoEventKinds.Error, BdoEventKinds.Exception);
    }

    /// <summary>
    /// Gets the warnings, errors or exceptions of the specified log events.
    /// </summary>
    /// <param name="logEvents">The log events to consider. May be <see langword="null"/>.</param>
    /// <returns>The list of warning, error and exception events; an empty list if <paramref name="logEvents"/> is <see langword="null"/>.</returns>
    public static List<IBdoLogEvent> GetErrorOrExceptionOrWarnings(
        this List<IBdoLogEvent> logEvents)
    {
        return logEvents.GetEvents(BdoEventKinds.Warning, BdoEventKinds.Error, BdoEventKinds.Exception);
    }

    /// <summary>
    /// Determines the <see cref="ProcessExecutionStatus"/> from the specified log events.
    /// </summary>
    /// <param name="events">The log events to consider. May be <see langword="null"/>.</param>
    /// <returns>The resulting <see cref="ProcessExecutionStatus"/>.</returns>
    public static ProcessExecutionStatus GetStatus(this List<IBdoLogEvent> events)
    {
        if (events != null)
        {
            if (events.HasExceptions())
                return ProcessExecutionStatus.Stopped_Exception;
            else if (events.HasExceptions())
                return ProcessExecutionStatus.Stopped_Error;
            else
                return ProcessExecutionStatus.Completed;
        }

        return ProcessExecutionStatus.None;
    }

    // Has --------------------------

    /// <summary>
    /// Indicates whether this instance has the specified events.
    /// </summary>
    /// <param name="logEvents">The log events to consider.</param>
    /// <param name="kinds">The event kinds to consider.</param>
    /// <returns>True if this instance has the specified events. False otherwise.</returns>
    public static bool Has(
        this List<IBdoLogEvent> logEvents,
        params BdoEventKinds[] kinds)
    {
        return logEvents?.Any(p => kinds.Contains(p.Kind)) ?? false;
    }

    /// <summary>
    /// Indicates whether this instance has any warnings.
    /// </summary>
    /// <param name="logEvents">The log events to consider.</param>
    /// <returns>True if this instance has the specified events. False otherwise.</returns>
    public static bool HasWarnings(
        this List<IBdoLogEvent> logEvents)
    {
        return logEvents.Has(BdoEventKinds.Warning);
    }

    /// <summary>
    /// Indicates whether this instance has any errors.
    /// </summary>
    /// <param name="logEvents">The log events to consider.</param>
    /// <returns>True if this instance has the specified events. False otherwise.</returns>
    public static bool HasErrors(
        this List<IBdoLogEvent> logEvents)
    {
        return logEvents.Has(BdoEventKinds.Error);
    }

    /// <summary>
    /// Indicates whether this instance has any exceptions.
    /// </summary>
    /// <param name="logEvents">The log events to consider.</param>
    /// <returns>True if this instance has the specified events. False otherwise.</returns>
    public static bool HasExceptions(
        this List<IBdoLogEvent> logEvents)
    {
        return logEvents.Has(BdoEventKinds.Exception);
    }

    /// <summary>
    /// Indicates whether this instance has any messages.
    /// </summary>
    /// <param name="logEvents">The log events to consider.</param>
    /// <returns>True if this instance has the specified events. False otherwise.</returns>
    public static bool HasMessages(
        this List<IBdoLogEvent> logEvents)
    {
        return logEvents.Has(BdoEventKinds.Message);
    }

    /// <summary>
    /// Indicates whether this instance has any errors or exceptions.
    /// </summary>
    /// <param name="logEvents">The log events to consider.</param>
    /// <returns>True if this instance has the specified events. False otherwise.</returns>
    public static bool HasErrorsOrExceptions(
        this List<IBdoLogEvent> logEvents)
    {
        return logEvents.Has(BdoEventKinds.Error, BdoEventKinds.Exception);
    }

    /// <summary>
    /// Indicates whether this instance has any warnings, errors or exceptions.
    /// </summary>
    /// <param name="logEvents">The log events to consider.</param>
    /// <returns>True if this instance has the specified events. False otherwise.</returns>
    public static bool HasErrorOrExceptionOrWarnings(
        this List<IBdoLogEvent> logEvents)
    {
        return logEvents.Has(BdoEventKinds.Warning, BdoEventKinds.Error, BdoEventKinds.Exception);
    }

    /// <summary>
    /// Converts the specified event to a string using the specified formatter.
    /// </summary>
    /// <typeparam name="T">The type of the logger formatter to use.</typeparam>
    /// <param name="ev">The event to consider.</param>
    /// <returns>The string representation of the specified event, formatted by <typeparamref name="T"/>.</returns>
    public static string ToString<T>(this IBdoLogEvent ev)
        where T : IBdoLoggerFormater, new()
    {
        var formater = new T();
        return formater.Format(ev);
    }
}
