using BindOpen.Data;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using Microsoft.Extensions.Logging;

namespace BindOpen.Logging.Loggers;

/// <summary>
/// This class represents an external logger that wraps a native logger.
/// </summary>
/// <typeparam name="T">The type of the logger formater.</typeparam>
public class BdoExternalLogger<T> : BdoLogger<T>, IBdoExternalLogger<T>
    where T : IBdoLoggerFormater, new()
{
    protected ILogger _nativeLogger;

    /// <summary>
    /// The native logger.
    /// </summary>
    public ILogger ExternalLogger => _nativeLogger;

    /// <summary>
    /// Initializes a new instance of the <see cref="BdoExternalLogger{T}"/> class.
    /// </summary>
    public BdoExternalLogger() : base()
    {
    }

    /// <summary>
    /// Sets the native logger.
    /// </summary>
    /// <param name="nativeLogger">The native logger to consider.</param>
    /// <returns>The logger with the native logger set.</returns>
    public IBdoLogger SetExternal(ILogger nativeLogger)
    {
        _nativeLogger = nativeLogger;

        return this;
    }

    /// <summary>
    /// Logs the specified log item using the native logger.
    /// </summary>
    /// <param name="item">The log to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public override IResultItem Log(IBdoLog item, IBdoLog log = null)
    {
        if (item is IBdoCompleteLog dynamicLog && _nativeLogger != null)
        {
            string st = _formater?.Format(item);

            var kind = dynamicLog.GetMaxEventKind();

            LogExternal(kind, st);

            var events = item.Events();

            if (events != null)
            {
                foreach (IBdoLogEvent ev in events)
                {
                    LogEvent(ev);
                }
            }

            return BdoData.NewResultItem(ResourceStatus.Created);
        }

        return BdoData.NewResultItem(ResourceStatus.None);
    }

    private void LogExternal(BdoEventKinds kind, string st)
    {
        if (!string.IsNullOrEmpty(st))
        {
            switch (kind)
            {
                case BdoEventKinds.Checkpoint:
                    _nativeLogger.LogTrace(st);
                    break;
                case BdoEventKinds.Error:
                    _nativeLogger.LogError(st);
                    break;
                case BdoEventKinds.Exception:
                    _nativeLogger.LogCritical(st);
                    break;
                case BdoEventKinds.Warning:
                    _nativeLogger.LogWarning(st);
                    break;
                default:
                    _nativeLogger.LogInformation(st);
                    break;
            }
        }
    }

    /// <summary>
    /// Updates the execution of the specified log item using the native logger.
    /// </summary>
    /// <param name="item">The log to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public override IResultItem UpdateExecution(IBdoLog item, IBdoLog log = null)
    {
        if (item != null && _nativeLogger != null)
        {
            string st = _formater?.FormatExecution(item);

            LogExternal(BdoEventKinds.Message, st);

            return BdoData.NewResultItem(ResourceStatus.Created);
        }

        return BdoData.NewResultItem(ResourceStatus.None);
    }

    /// <summary>
    /// Updates the detail of the specified log item using the native logger.
    /// </summary>
    /// <param name="item">The log to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public override IResultItem UpdateDetail(IBdoLog item, IBdoLog log = null)
    {
        if (item != null && _nativeLogger != null)
        {
            string st = _formater?.FormatDetail(item);

            LogExternal(BdoEventKinds.Message, st);

            return BdoData.NewResultItem(ResourceStatus.Created);
        }

        return BdoData.NewResultItem(ResourceStatus.None);
    }

    /// <summary>
    /// Logs the specified log event using the native logger.
    /// </summary>
    /// <param name="ev">The event to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public override IResultItem LogEvent(IBdoLogEvent ev, IBdoLog log = null)
    {
        if (ev != null && _nativeLogger != null)
        {
            string st = _formater?.Format(ev);

            LogExternal(ev.Kind, st);

            if (ev.Log != null)
            {
                Log(ev.Log);
            }

            return BdoData.NewResultItem(ResourceStatus.Created);
        }

        return BdoData.NewResultItem(ResourceStatus.None);
    }

    /// <summary>
    /// Updates the detail of the specified log event using the native logger.
    /// </summary>
    /// <param name="ev">The event to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public override IResultItem UpdateEventDetail(IBdoLogEvent ev, IBdoLog log = null)
    {
        if (ev != null && _nativeLogger != null)
        {
            string st = _formater?.FormatDetail(ev);

            LogExternal(ev.Kind, st);

            if (ev.Log != null)
            {
                Log(ev.Log);
            }

            return BdoData.NewResultItem(ResourceStatus.Created);
        }

        return BdoData.NewResultItem(ResourceStatus.None);
    }
}
