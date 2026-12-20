using BindOpen.Data;
using BindOpen.Logging.Formatters;
using System;

namespace BindOpen.Logging.Logs;

/// <summary>
/// This static class provides extensions to <see cref="IBdoLog"/> and <see cref="IBdoCompleteLog"/>.
/// </summary>
public static class BdoLogExtensions
{
    private static class FormatterCache<T> where T : IBdoLoggerFormatter, new()
    {
        public static readonly T Instance = new();
    }

    /// <summary>
    /// Converts the specified log to a string using the specified formater.
    /// </summary>
    /// <typeparam name="T">The type of the logger formater to use.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <returns>The string corresponding to the specified log, or <see langword="null"/> if <paramref name="log"/> is <see langword="null"/>.</returns>
    public static string ToString<T>(this IBdoCompleteLog log)
        where T : IBdoLoggerFormatter, new()
    {
        return log == null ? null : FormatterCache<T>.Instance.Format(log);
    }

    /// <summary>
    /// Sets the parent of the specified log.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="parent">The parent log to assign.</param>
    /// <returns>Returns the specified log.</returns>
    public static T WithParent<T>(
        this T log,
        IBdoLog parent)
        where T : IBdoLog
    {
        if (log != null)
        {
            log.Parent = parent;
        }

        return log;
    }

    /// <summary>
    /// Replaces the children of the specified log with the given logs.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="children">The child logs to assign.</param>
    /// <returns>Returns the specified log.</returns>
    public static T WithChildren<T>(
        this T log,
        params IBdoLog[] children)
        where T : IBdoLog
    {
        if (log != null)
        {
            log._Children = children is { Length: > 0 }
                ? BdoData.NewItemSet(children)
                : null;
        }

        return log;
    }

    /// <summary>
    /// Adds the specified child logs to the log.
    /// </summary>
    /// <typeparam name="T">The type of the log.</typeparam>
    /// <param name="log">The log to consider.</param>
    /// <param name="children">The child logs to add.</param>
    /// <returns>Returns the specified log.</returns>
    public static T AddChildren<T>(
        this T log,
        params IBdoLog[] children)
        where T : IBdoLog
    {
        if (log != null && children != null)
        {
            for (var i = 0; i < children.Length; i++)
            {
                if (children[i] != null)
                {
                    log.AddChild(children[i]);
                }
            }
        }

        return log;
    }

    /// <summary>
    /// Inserts a new child log and configures it using the specified updater action.
    /// </summary>
    /// <param name="log">The parent log to consider.</param>
    /// <param name="updater">The action used to configure the inserted child log.</param>
    /// <returns>The inserted child log, or <see langword="null"/> if <paramref name="log"/> is <see langword="null"/>.</returns>
    public static IBdoLog InsertChild(this IBdoLog log, Action<IBdoLog> updater)
    {
        return log?.InsertChild<BdoLog>(updater);
    }
}