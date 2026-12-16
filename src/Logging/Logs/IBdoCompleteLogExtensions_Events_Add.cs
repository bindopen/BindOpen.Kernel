using BindOpen.Logging.Events;
using System;

namespace BindOpen.Logging.Logs;

/// <summary>
/// This static class provides event-creation extensions to <see cref="IBdoLog"/> and <see cref="IBdoCompleteLog"/>.
/// </summary>
public static partial class IBdoCompleteLogExtensions
{
    /// <summary>
    /// Creates, configures, and adds an event of the specified kind to the log.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="eventKind">The kind of the event to add.</param>
    /// <param name="updater">Optional action used to configure the event.</param>
    /// <returns>Returns the specified log.</returns>
    public static T AddEvent<T>(this T log, BdoEventKinds eventKind, Action<IBdoLogEvent> updater = null)
        where T : IBdoLog
    {
        if (log is IBdoCompleteLog completeLog)
        {
            completeLog.InsertEvent(eventKind, updater);
        }

        return log;
    }

    // Checkpoint -------------------

    /// <summary>
    /// Creates, configures, and adds a checkpoint event to the log.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="updater">Optional action used to configure the checkpoint event.</param>
    /// <returns>Returns the specified log.</returns>
    public static T AddCheckpoint<T>(this T log, Action<IBdoLogEvent> updater = null)
        where T : IBdoLog
        => log.AddEvent(BdoEventKinds.Checkpoint, updater);

    /// <summary>
    /// Adds a checkpoint event with the specified details to the log.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="title">The title of the checkpoint event.</param>
    /// <param name="description">Optional description of the checkpoint event.</param>
    /// <param name="date">Optional timestamp of the checkpoint event.</param>
    /// <param name="resultCode">Optional result code associated with the checkpoint event.</param>
    /// <returns>Returns the specified log.</returns>
    public static T AddCheckpoint<T>(
        this T log,
        string title,
        string description = null,
        DateTime? date = null,
        string resultCode = null)
        where T : IBdoLog
    {
        log?.AddEvent(BdoEventKinds.Checkpoint, title, description, date, resultCode);
        return log;
    }

    // Error ------------------------

    /// <summary>
    /// Creates, configures, and adds an error event to the log.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="updater">Optional action used to configure the error event.</param>
    /// <returns>Returns the specified log.</returns>
    public static T AddError<T>(this T log, Action<IBdoLogEvent> updater = null)
        where T : IBdoLog
        => log.AddEvent(BdoEventKinds.Error, updater);

    /// <summary>
    /// Adds an error event with the specified details to the log.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="title">The title of the error event.</param>
    /// <param name="description">Optional description of the error event.</param>
    /// <param name="date">Optional timestamp of the error event.</param>
    /// <param name="resultCode">Optional result code associated with the error event.</param>
    /// <returns>Returns the specified log.</returns>
    public static T AddError<T>(
        this T log,
        string title,
        string description = null,
        DateTime? date = null,
        string resultCode = null)
        where T : IBdoLog
    {
        log?.AddEvent(BdoEventKinds.Error, title, description, date, resultCode);
        return log;
    }

    // Exception --------------------

    /// <summary>
    /// Creates, configures, and adds an exception event to the log.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="updater">Optional action used to configure the exception event.</param>
    /// <returns>Returns the specified log.</returns>
    public static T AddException<T>(this T log, Action<IBdoLogEvent> updater = null)
        where T : IBdoLog
        => log.AddEvent(BdoEventKinds.Exception, updater);

    /// <summary>
    /// Adds an exception event with the specified details to the log.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="title">The title of the exception event.</param>
    /// <param name="description">Optional description of the exception event.</param>
    /// <param name="date">Optional timestamp of the exception event.</param>
    /// <param name="resultCode">Optional result code associated with the exception event.</param>
    /// <returns>Returns the specified log.</returns>
    public static T AddException<T>(
        this T log,
        string title,
        string description = null,
        DateTime? date = null,
        string resultCode = null)
        where T : IBdoLog
    {
        log?.AddEvent(BdoEventKinds.Exception, title, description, date, resultCode);
        return log;
    }

    // Message ----------------------

    /// <summary>
    /// Creates, configures, and adds a message event to the log.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="updater">Optional action used to configure the message event.</param>
    /// <returns>Returns the specified log.</returns>
    public static T AddMessage<T>(this T log, Action<IBdoLogEvent> updater = null)
        where T : IBdoLog
        => log.AddEvent(BdoEventKinds.Message, updater);

    /// <summary>
    /// Adds a message event with the specified details to the log.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="title">The title of the message event.</param>
    /// <param name="description">Optional description of the message event.</param>
    /// <param name="date">Optional timestamp of the message event.</param>
    /// <param name="resultCode">Optional result code associated with the message event.</param>
    /// <returns>Returns the specified log.</returns>
    public static T AddMessage<T>(
        this T log,
        string title,
        string description = null,
        DateTime? date = null,
        string resultCode = null)
        where T : IBdoLog
    {
        log?.AddEvent(BdoEventKinds.Message, title, description, date, resultCode);
        return log;
    }

    // Warning ----------------------

    /// <summary>
    /// Creates, configures, and adds a warning event to the log.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="updater">Optional action used to configure the warning event.</param>
    /// <returns>Returns the specified log.</returns>
    public static T AddWarning<T>(this T log, Action<IBdoLogEvent> updater = null)
        where T : IBdoLog
        => log.AddEvent(BdoEventKinds.Warning, updater);

    /// <summary>
    /// Adds a warning event with the specified details to the log.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="title">The title of the warning event.</param>
    /// <param name="description">Optional description of the warning event.</param>
    /// <param name="date">Optional timestamp of the warning event.</param>
    /// <param name="resultCode">Optional result code associated with the warning event.</param>
    /// <returns>Returns the specified log.</returns>
    public static T AddWarning<T>(
        this T log,
        string title,
        string description = null,
        DateTime? date = null,
        string resultCode = null)
        where T : IBdoLog
    {
        log?.AddEvent(BdoEventKinds.Warning, title, description, date, resultCode);
        return log;
    }
}