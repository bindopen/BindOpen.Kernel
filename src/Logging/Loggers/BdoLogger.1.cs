using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Objects;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using Microsoft.Extensions.Logging;
using System;

namespace BindOpen.Logging.Loggers;

/// <summary>
/// This class represents a generic logger that uses the specified formater.
/// </summary>
/// <typeparam name="T">The type of the logger formater.</typeparam>
public abstract class BdoLogger<T>() : BdoObject(), IBdoLogger<T>
    where T : IBdoLoggerFormater, new()
{
    protected readonly T _formater = new();
    protected string _rootLogId;

    /// <summary>
    /// Gets the formater used by this logger.
    /// </summary>
    public T Formater => _formater;

    /// <summary>
    /// Gets or sets the identifier of the root log.
    /// </summary>
    public string RootLogId
    {
        get => _rootLogId;
        protected set => _rootLogId = value;
    }

    /// <summary>
    /// Creates a new root log.
    /// </summary>
    /// <param name="id">The identifier of the root log. May be <see langword="null"/>.</param>
    /// <returns>The new root log.</returns>
    public virtual IBdoCompleteLog NewRootLog(string id = null)
    {
        id ??= _rootLogId;

        var rootLog = new BdoLog().WithId(id).WithLoggers(this);
        _rootLogId = rootLog.Identifier;

        return rootLog;
    }

    /// <summary>
    /// Logs the specified log item.
    /// </summary>
    public abstract IResultItem Log(IBdoLog item, IBdoLog log = null);

    /// <summary>
    /// Updates the execution of the specified log item.
    /// </summary>
    public abstract IResultItem UpdateExecution(IBdoLog item, IBdoLog log = null);

    /// <summary>
    /// Updates the detail of the specified log item.
    /// </summary>
    public abstract IResultItem UpdateDetail(IBdoLog item, IBdoLog log = null);

    /// <summary>
    /// Logs the specified log event.
    /// </summary>
    public abstract IResultItem LogEvent(IBdoLogEvent ev, IBdoLog log = null);

    /// <summary>
    /// Updates the detail of the specified log event.
    /// </summary>
    public abstract IResultItem UpdateEventDetail(IBdoLogEvent ev, IBdoLog log = null);

    /// <inheritdoc />
    public virtual bool IsEnabled(LogLevel logLevel)
        => logLevel is not LogLevel.None;

    /// <inheritdoc />
    public virtual IDisposable BeginScope<TState>(TState state) where TState : notnull
        => NullScope.Instance;

    /// <inheritdoc />
    public virtual void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception exception,
        Func<TState, Exception, string> formatter)
    {
        if (!IsEnabled(logLevel) || formatter is null)
        {
            return;
        }

        var message = formatter(state, exception);
        if (string.IsNullOrEmpty(message) && exception is null)
        {
            return;
        }

        var logEvent = new BdoLogEvent
        {
            Kind = MapEventKind(logLevel, exception),
            Title = message,
            Description = exception?.Message,
            ResultCode = eventId.Id is not 0 ? eventId.Id.ToString() : null,
            Source = eventId.Name
        };

        LogEvent(logEvent);
    }

    private static BdoEventKinds MapEventKind(LogLevel logLevel, Exception exception)
        => (exception, logLevel) switch
        {
            (not null, _) or (_, LogLevel.Critical) => BdoEventKinds.Exception,
            (_, LogLevel.Trace or LogLevel.Debug) => BdoEventKinds.Checkpoint,
            (_, LogLevel.Warning) => BdoEventKinds.Warning,
            (_, LogLevel.Error) => BdoEventKinds.Error,
            _ => BdoEventKinds.Message
        };

    private sealed class NullScope : IDisposable
    {
        public static readonly NullScope Instance = new();
        public void Dispose() { }
    }
}