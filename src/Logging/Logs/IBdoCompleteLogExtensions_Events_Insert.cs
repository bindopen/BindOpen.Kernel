using BindOpen.Logging.Events;
using System;

namespace BindOpen.Logging.Logs;

/// <summary>
/// This static class provides event-insertion extensions to <see cref="IBdoLog"/> and <see cref="IBdoCompleteLog"/>.
/// </summary>
public static partial class IBdoCompleteLogExtensions
{
    /// <summary>
    /// Creates, configures, and inserts a checkpoint event into the log.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="updater">Optional action used to configure the checkpoint event.</param>
    /// <returns>The inserted checkpoint event, or <see langword="null"/> if <paramref name="log"/> is not an <see cref="IBdoCompleteLog"/>.</returns>
    public static IBdoLogEvent InsertCheckpoint(this IBdoLog log, Action<IBdoLogEvent> updater = null)
        => (log as IBdoCompleteLog)?.InsertEvent(BdoEventKinds.Checkpoint, updater);

    /// <summary>
    /// Creates, configures, and inserts an error event into the log.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="updater">Optional action used to configure the error event.</param>
    /// <returns>The inserted error event, or <see langword="null"/> if <paramref name="log"/> is not an <see cref="IBdoCompleteLog"/>.</returns>
    public static IBdoLogEvent InsertError(this IBdoLog log, Action<IBdoLogEvent> updater = null)
        => (log as IBdoCompleteLog)?.InsertEvent(BdoEventKinds.Error, updater);

    /// <summary>
    /// Creates, configures, and inserts an exception event into the log.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="updater">Optional action used to configure the exception event.</param>
    /// <returns>The inserted exception event, or <see langword="null"/> if <paramref name="log"/> is not an <see cref="IBdoCompleteLog"/>.</returns>
    public static IBdoLogEvent InsertException(this IBdoLog log, Action<IBdoLogEvent> updater = null)
        => (log as IBdoCompleteLog)?.InsertEvent(BdoEventKinds.Exception, updater);

    /// <summary>
    /// Creates, configures, and inserts a message event into the log.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="updater">Optional action used to configure the message event.</param>
    /// <returns>The inserted message event, or <see langword="null"/> if <paramref name="log"/> is not an <see cref="IBdoCompleteLog"/>.</returns>
    public static IBdoLogEvent InsertMessage(this IBdoLog log, Action<IBdoLogEvent> updater = null)
        => (log as IBdoCompleteLog)?.InsertEvent(BdoEventKinds.Message, updater);

    /// <summary>
    /// Creates, configures, and inserts a warning event into the log.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="updater">Optional action used to configure the warning event.</param>
    /// <returns>The inserted warning event, or <see langword="null"/> if <paramref name="log"/> is not an <see cref="IBdoCompleteLog"/>.</returns>
    public static IBdoLogEvent InsertWarning(this IBdoLog log, Action<IBdoLogEvent> updater = null)
        => (log as IBdoCompleteLog)?.InsertEvent(BdoEventKinds.Warning, updater);
}