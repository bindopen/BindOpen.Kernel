using BindOpen.Data;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using Microsoft.Extensions.Logging;
using System;

namespace BindOpen.Logging.Loggers;

/// <summary>
/// This class represents an external logger that wraps a native logger.
/// </summary>
/// <typeparam name="T">The type of the logger formater.</typeparam>
public class BdoExternalLogger<T>() : BdoLogger<T>(), IBdoExternalLogger<T>
    where T : IBdoLoggerFormater, new()
{
    protected ILogger _nativeLogger;

    /// <summary>
    /// Gets the underlying native logger.
    /// </summary>
    public ILogger ExternalLogger => _nativeLogger;

    /// <summary>
    /// Sets the native logger.
    /// </summary>
    /// <param name="nativeLogger">The native logger to consider.</param>
    /// <returns>The logger with the native logger set.</returns>
    public IBdoExternalLogger<T> SetExternal(ILogger nativeLogger)
    {
        _nativeLogger = nativeLogger;
        return this;
    }

    /// <inheritdoc />
    public override bool IsEnabled(LogLevel logLevel)
        => logLevel != LogLevel.None && (_nativeLogger?.IsEnabled(logLevel) ?? false);

    /// <inheritdoc />
    public override IDisposable BeginScope<TState>(TState state)
        => _nativeLogger?.BeginScope(state);

    /// <inheritdoc />
    public override void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception exception,
        Func<TState, Exception, string> formatter)
    {
        _nativeLogger?.Log(logLevel, eventId, state, exception, formatter);
    }

    /// <summary>
    /// Logs the specified log item using the native logger.
    /// </summary>
    /// <param name="item">The log to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public override IResultItem Log(IBdoLog item, IBdoLog log = null)
    {
        if (item is not IBdoCompleteLog dynamicLog || _nativeLogger == null)
        {
            return BdoData.NewResultItem(ResourceStatus.None);
        }

        var kind = dynamicLog.GetMaxEventKind();
        var level = MapLogLevel(kind);
        if (_nativeLogger.IsEnabled(level))
        {
            WriteExternal(level, _formater?.Format(item));
        }

        var events = item.Events();
        if (events != null)
        {
            foreach (var ev in events)
            {
                LogEvent(ev);
            }
        }

        return BdoData.NewResultItem(ResourceStatus.Created);
    }

    /// <summary>
    /// Updates the execution of the specified log item using the native logger.
    /// </summary>
    /// <param name="item">The log to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public override IResultItem UpdateExecution(IBdoLog item, IBdoLog log = null)
    {
        if (item?.Execution == null || _nativeLogger == null)
        {
            return BdoData.NewResultItem(ResourceStatus.None);
        }

        if (_nativeLogger.IsEnabled(LogLevel.Information))
        {
            WriteExternal(LogLevel.Information, _formater?.FormatExecution(item));
        }

        return BdoData.NewResultItem(ResourceStatus.Created);
    }

    /// <summary>
    /// Updates the detail of the specified log item using the native logger.
    /// </summary>
    /// <param name="item">The log to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public override IResultItem UpdateDetail(IBdoLog item, IBdoLog log = null)
    {
        if (item?.Detail == null || _nativeLogger == null)
        {
            return BdoData.NewResultItem(ResourceStatus.None);
        }

        if (_nativeLogger.IsEnabled(LogLevel.Information))
        {
            WriteExternal(LogLevel.Information, _formater?.FormatDetail(item));
        }

        return BdoData.NewResultItem(ResourceStatus.Created);
    }

    /// <summary>
    /// Logs the specified log event using the native logger.
    /// </summary>
    /// <param name="ev">The event to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public override IResultItem LogEvent(IBdoLogEvent ev, IBdoLog log = null)
    {
        if (ev == null || _nativeLogger == null)
        {
            return BdoData.NewResultItem(ResourceStatus.None);
        }

        var level = MapLogLevel(ev.Kind);
        if (_nativeLogger.IsEnabled(level))
        {
            WriteExternal(level, _formater?.Format(ev));
        }

        if (ev.Log != null)
        {
            Log(ev.Log);
        }

        return BdoData.NewResultItem(ResourceStatus.Created);
    }

    /// <summary>
    /// Updates the detail of the specified log event using the native logger.
    /// </summary>
    /// <param name="ev">The event to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public override IResultItem UpdateEventDetail(IBdoLogEvent ev, IBdoLog log = null)
    {
        if (ev?.Detail == null || _nativeLogger == null)
        {
            return BdoData.NewResultItem(ResourceStatus.None);
        }

        var level = MapLogLevel(ev.Kind);
        if (_nativeLogger.IsEnabled(level))
        {
            WriteExternal(level, _formater?.FormatDetail(ev));
        }

        if (ev.Log != null)
        {
            Log(ev.Log);
        }

        return BdoData.NewResultItem(ResourceStatus.Created);
    }

    private static LogLevel MapLogLevel(BdoEventKinds kind) => kind switch
    {
        BdoEventKinds.Checkpoint => LogLevel.Trace,
        BdoEventKinds.Warning => LogLevel.Warning,
        BdoEventKinds.Error => LogLevel.Error,
        BdoEventKinds.Exception => LogLevel.Critical,
        _ => LogLevel.Information
    };

    private void WriteExternal(LogLevel level, string message)
    {
        if (!string.IsNullOrEmpty(message))
        {
            _nativeLogger.Log(level, default, message, null, static (state, _) => state);
        }
    }
}