using BindOpen.Data;
using BindOpen.Data.Objects;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using Microsoft.Extensions.Logging;

namespace BindOpen.Logging.Loggers;

/// <summary>
/// This interface defines a logger.
/// </summary>
public partial interface IBdoLogger : IBdoObject, ILogger
{
    /// <summary>
    /// Gets the identifier of the root log.
    /// </summary>
    string RootLogId { get; }

    /// <summary>
    /// Creates a new root log.
    /// </summary>
    /// <param name="id">The identifier of the root log. May be <see langword="null"/>.</param>
    /// <returns>The new root log.</returns>
    IBdoCompleteLog NewRootLog(string id = null);

    /// <summary>
    /// Logs the specified log item.
    /// </summary>
    /// <param name="item">The log to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    IResultItem Log(IBdoLog item, IBdoLog log = null);

    /// <summary>
    /// Updates the execution of the specified log item.
    /// </summary>
    /// <param name="item">The log to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    IResultItem UpdateExecution(IBdoLog item, IBdoLog log = null);

    /// <summary>
    /// Updates the detail of the specified log item.
    /// </summary>
    /// <param name="item">The log to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    IResultItem UpdateDetail(IBdoLog item, IBdoLog log = null);

    /// <summary>
    /// Logs the specified log event.
    /// </summary>
    /// <param name="ev">The event to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    IResultItem LogEvent(IBdoLogEvent ev, IBdoLog log = null);

    /// <summary>
    /// Updates the detail of the specified log event.
    /// </summary>
    /// <param name="ev">The event to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    IResultItem UpdateEventDetail(IBdoLogEvent ev, IBdoLog log = null);
}