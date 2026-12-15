using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using System;

namespace BindOpen.Logging.Fluent;

/// <summary>
/// This static class provides extensions to IBdoLogEvent class.
/// </summary>
/// <seealso cref="IBdoLogEvent"/>
public static class EventFluentExtensions
{
    /// <summary>
    /// Sets the log of the specified event.
    /// </summary>
    /// <typeparam name="T">The type of the log event.</typeparam>
    /// <param name="ev">The event to consider.</param>
    /// <param name="log">The log to consider.</param>
    /// <returns>Returns the specified object.</returns>
    public static T WithLog<T>(
        this T ev,
        IBdoLog log)
        where T : IBdoLogEvent
    {
        ArgumentNullException.ThrowIfNull(ev);
        ev.Log = log as IBdoCompleteLog;

        return ev;
    }

    /// <summary>
    /// Sets the parent of the specified event.
    /// </summary>
    /// <typeparam name="T">The type of the log event.</typeparam>
    /// <param name="ev">The event to consider.</param>
    /// <param name="parent">The parent log to consider.</param>
    /// <returns>Returns the specified object.</returns>
    public static T WithParent<T>(
        this T ev,
        IBdoCompleteLog parent)
        where T : IBdoLogEvent
    {
        ArgumentNullException.ThrowIfNull(ev);
        ev.Parent = parent;

        return ev;
    }



    /// <summary>
    /// Sets the source of the specified object.
    /// </summary>
    /// <typeparam name="T">The type of the log event.</typeparam>
    /// <param name="ev">The event to consider.</param>
    /// <param name="source">The source to consider.</param>
    /// <returns>Returns the specified object.</returns>
    public static T WithSource<T>(
        this T ev,
        string source)
        where T : IBdoLogEvent
    {
        ArgumentNullException.ThrowIfNull(ev);
        ev.Source = source;

        return ev;
    }


    /// <summary>
    /// Sets the stack traces of the specified event.
    /// </summary>
    /// <typeparam name="T">The type of the log event.</typeparam>
    /// <param name="ev">The event to consider.</param>
    /// <param name="stackTraces">The stack traces to consider.</param>
    /// <returns>Returns the specified object.</returns>
    public static T WithStackTraces<T>(
        this T ev,
        params IBdoLogEventStackTrace[] stackTraces)
        where T : IBdoLogEvent
    {
        ArgumentNullException.ThrowIfNull(ev);
        ev.StackTraces = stackTraces;

        return ev;
    }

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

    /// <summary>
    /// Sets the criticality of the specified object.
    /// </summary>
    /// <typeparam name="T">The type of the event.</typeparam>
    /// <param name="ev">The event to consider.</param>
    /// <param name="criticality">The criticality to consider.</param>
    /// <returns>Returns the specified object.</returns>
    public static T WithCriticality<T>(
        this T ev,
        Criticalities criticality)
        where T : IBdoEvent
    {
        ArgumentNullException.ThrowIfNull(ev);
        ev.Criticality = criticality;

        return ev;
    }

    /// <summary>
    /// Sets the date of the specified object.
    /// </summary>
    /// <typeparam name="T">The type of the event.</typeparam>
    /// <param name="ev">The event to consider.</param>
    /// <param name="date">The date to consider.</param>
    /// <returns>Returns the specified object.</returns>
    public static T WithDate<T>(
        this T ev,
        DateTime? date)
        where T : IBdoEvent
    {
        ArgumentNullException.ThrowIfNull(ev);
        ev.Date = date;

        return ev;
    }

    /// <summary>
    /// Sets the kind of the specified object.
    /// </summary>
    /// <typeparam name="T">The type of the event.</typeparam>
    /// <param name="ev">The event to consider.</param>
    /// <param name="kind">The kind to consider.</param>
    /// <returns>Returns the specified object.</returns>
    public static T WithKind<T>(
        this T ev,
        BdoEventKinds kind)
        where T : IBdoEvent
    {
        ArgumentNullException.ThrowIfNull(ev);
        ev.Kind = kind;

        return ev;
    }

    /// <summary>
    /// Sets the long description of the specified object.
    /// </summary>
    /// <typeparam name="T">The type of the event.</typeparam>
    /// <param name="ev">The event to consider.</param>
    /// <param name="longDescription">The long description to consider.</param>
    /// <returns>Returns the specified object.</returns>
    public static T WithLongDescription<T>(
        this T ev,
        string longDescription)
        where T : IBdoEvent
    {
        ArgumentNullException.ThrowIfNull(ev);
        ev.LongDescription = longDescription;

        return ev;
    }

    /// <summary>
    /// Sets the result code for the specified log.
    /// </summary>
    public static T WithResultCode<T>(
        this T ev,
        string resultCode)
        where T : IBdoLogEvent
    {
        ArgumentNullException.ThrowIfNull(ev);
        ev.ResultCode = resultCode;
        return ev;
    }
}
