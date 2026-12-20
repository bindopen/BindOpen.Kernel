using BindOpen.Logging.Events;
using BindOpen.Logging.Formatters;
using BindOpen.Logging.Logs;
using Microsoft.Extensions.Logging;
using System;

namespace BindOpen.Logging.Listeners;

/// <summary>
/// Provides fluent extensions to attach real-time <see cref="IBdoLogListener"/> instances to <see cref="BdoLog"/>.
/// </summary>
public static class LogListenerExtensions
{
    /// <summary>
    /// Attaches a real-time <see cref="IBdoLogListener"/> to the specified log.
    /// </summary>
    public static T WithListener<T>(this T log, IBdoLogListener listener)
        where T : BdoLog
    {
        log?.AddListener(listener);
        return log;
    }

    /// <summary>
    /// Attaches a <see cref="NativeLoggerListener"/> wrapping the specified <see cref="ILogger"/>.
    /// </summary>
    public static T WithListener<T>(
        this T log,
        ILogger logger,
        IBdoLoggerFormatter formater = null,
        bool includeStructuredScope = true)
        where T : BdoLog
    {
        if (log is not null && logger is not null)
        {
            log.AddListener(new NativeLoggerListener(logger, formater, includeStructuredScope));
        }

        return log;
    }

    /// <summary>
    /// Attaches a <see cref="NativeLoggerListener"/> created from the specified <see cref="ILoggerFactory"/>.
    /// </summary>
    public static T WithListener<T>(
        this T log,
        ILoggerFactory factory,
        string categoryName = "BindOpen.Logging",
        IBdoLoggerFormatter formater = null,
        bool includeStructuredScope = true)
        where T : BdoLog
    {
        if (log is not null && factory is not null)
        {
            log.AddListener(new NativeLoggerListener(
                factory.CreateLogger(categoryName),
                formater,
                includeStructuredScope));
        }

        return log;
    }

    /// <summary>
    /// Subscribes an inline callback invoked whenever an event is added anywhere under this log node.
    /// </summary>
    public static T OnEvent<T>(
        this T log,
        Action<IBdoEvent, IBdoLog, int> onEventAdded)
        where T : BdoLog
    {
        if (log is not null && onEventAdded is not null)
        {
            log.AddListener(new DelegateLogListener(onEventAdded));
        }

        return log;
    }
}