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
public abstract class BdoLogger<T> : BdoObject, IBdoLogger<T>
    where T : IBdoLoggerFormater, new()
{
    protected T _formater;

    /// <summary>
    /// Initializes a new instance of the BdoLogger class.
    /// </summary>
    public T Formater => _formater;

    /// <summary>
    /// Initializes a new instance of the <see cref="BdoLogger{T}"/> class.
    /// </summary>
    public BdoLogger()
    {
        _formater = new T();
    }

    public string _rootLogId;

    public string RootLogId { get => _rootLogId; protected set => _rootLogId = value; }

    /// <summary>
    /// Creates a new root log.
    /// </summary>
    /// <param name="id">The identifier of the root log. May be <see langword="null"/>.</param>
    /// <returns>The new root log.</returns>
    public virtual IBdoCompleteLog NewRootLog(string id = null)
    {
        id ??= _rootLogId;

        var rootLog = BdoData.New<BdoLog>().WithId(id).WithLoggers(this);
        _rootLogId = rootLog?.Identifier;

        return rootLog;
    }

    /// <summary>
    /// Logs the specified log item.
    /// </summary>
    /// <param name="item">The log to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public abstract IResultItem Log(IBdoLog item, IBdoLog log = null);

    /// <summary>
    /// Updates the execution of the specified log item.
    /// </summary>
    /// <param name="item">The log to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public abstract IResultItem UpdateExecution(IBdoLog item, IBdoLog log = null);

    /// <summary>
    /// Updates the detail of the specified log item.
    /// </summary>
    /// <param name="item">The log to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public abstract IResultItem UpdateDetail(IBdoLog item, IBdoLog log = null);

    /// <summary>
    /// Logs the specified log event.
    /// </summary>
    /// <param name="ev">The event to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public abstract IResultItem LogEvent(IBdoLogEvent ev, IBdoLog log = null);

    /// <summary>
    /// Updates the detail of the specified log event.
    /// </summary>
    /// <param name="ev">The event to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public abstract IResultItem UpdateEventDetail(IBdoLogEvent ev, IBdoLog log = null);

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
    {
        throw new NotImplementedException();
    }
}
