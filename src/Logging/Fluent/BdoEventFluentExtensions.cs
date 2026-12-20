using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using System;
using System.Collections.Generic;

namespace BindOpen.Logging.Fluent;

/// <summary>
/// This static class provides fluent extensions to <see cref="IBdoEvent"/> and <see cref="IBdoLogEvent"/>.
/// </summary>
/// <seealso cref="IBdoEvent"/>
/// <seealso cref="IBdoLogEvent"/>
public static class BdoEventFluentExtensions
{
    // IBdoEvent --------------------

    /// <summary>
    /// Sets the criticality of the specified event.
    /// </summary>
    /// <typeparam name="T">The type of the event.</typeparam>
    /// <param name="ev">The event to consider.</param>
    /// <param name="criticality">The criticality to consider.</param>
    /// <returns>Returns the specified event.</returns>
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
    /// Sets the date of the specified event.
    /// </summary>
    /// <typeparam name="T">The type of the event.</typeparam>
    /// <param name="ev">The event to consider.</param>
    /// <param name="date">The date to consider.</param>
    /// <returns>Returns the specified event.</returns>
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
    /// Sets the kind of the specified event.
    /// </summary>
    /// <typeparam name="T">The type of the event.</typeparam>
    /// <param name="ev">The event to consider.</param>
    /// <param name="kind">The kind to consider.</param>
    /// <returns>Returns the specified event.</returns>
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
    /// Sets the long description of the specified event.
    /// </summary>
    /// <typeparam name="T">The type of the event.</typeparam>
    /// <param name="ev">The event to consider.</param>
    /// <param name="longDescription">The long description to consider.</param>
    /// <returns>Returns the specified event.</returns>
    public static T WithLongDescription<T>(
        this T ev,
        string longDescription)
        where T : IBdoEvent
    {
        ArgumentNullException.ThrowIfNull(ev);
        ev.LongDescription = longDescription;

        return ev;
    }

    // IBdoLogEvent -----------------

    /// <summary>
    /// Sets the child log of the specified log event.
    /// </summary>
    /// <typeparam name="T">The type of the log event.</typeparam>
    /// <param name="ev">The log event to consider.</param>
    /// <param name="log">The child log to consider.</param>
    /// <returns>Returns the specified log event.</returns>
    public static T WithLog<T>(
        this T ev,
        IBdoCompleteLog log)
        where T : IBdoLogEvent
    {
        ArgumentNullException.ThrowIfNull(ev);
        ev.Log = log;

        return ev;
    }

    /// <summary>
    /// Sets the child log of the specified log event.
    /// </summary>
    /// <typeparam name="T">The type of the log event.</typeparam>
    /// <param name="ev">The log event to consider.</param>
    /// <param name="log">The log to consider.</param>
    /// <returns>Returns the specified log event.</returns>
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
    /// Sets the parent log of the specified log event.
    /// </summary>
    /// <typeparam name="T">The type of the log event.</typeparam>
    /// <param name="ev">The log event to consider.</param>
    /// <param name="parent">The parent log to consider.</param>
    /// <returns>Returns the specified log event.</returns>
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
    /// Sets the result code of the specified log event.
    /// </summary>
    /// <typeparam name="T">The type of the log event.</typeparam>
    /// <param name="ev">The log event to consider.</param>
    /// <param name="resultCode">The result code to consider.</param>
    /// <returns>Returns the specified log event.</returns>
    public static T WithResultCode<T>(
        this T ev,
        string resultCode)
        where T : IBdoLogEvent
    {
        ArgumentNullException.ThrowIfNull(ev);
        ev.ResultCode = resultCode;

        return ev;
    }

    /// <summary>
    /// Sets the source of the specified log event.
    /// </summary>
    /// <typeparam name="T">The type of the log event.</typeparam>
    /// <param name="ev">The log event to consider.</param>
    /// <param name="source">The source to consider.</param>
    /// <returns>Returns the specified log event.</returns>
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
    /// Sets the stack traces of the specified log event.
    /// </summary>
    /// <typeparam name="T">The type of the log event.</typeparam>
    /// <param name="ev">The log event to consider.</param>
    /// <param name="stackTraces">The stack traces to consider.</param>
    /// <returns>Returns the specified log event.</returns>
    public static T WithStackTraces<T>(
        this T ev,
        params IBdoLogEventStackTrace[] stackTraces)
        where T : IBdoLogEvent
    {
        ArgumentNullException.ThrowIfNull(ev);
        ev.StackTraces = stackTraces is { Length: > 0 }
            ? new List<IBdoLogEventStackTrace>(stackTraces)
            : null;

        return ev;
    }
}