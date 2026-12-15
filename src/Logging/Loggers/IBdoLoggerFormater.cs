using BindOpen.Logging.Events;

namespace BindOpen.Logging.Loggers;

/// <summary>
/// This interface defines the logger formater.
/// </summary>
public interface IBdoLoggerFormater
{
    /// <summary>
    /// Converts the log to the string.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <returns>Returns the string that converts the specified log.</returns>
    string Format(IBdoLog log, string indent = "");

    /// <summary>
    /// Converts the execution of the log to the string.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="indent">The indentation to apply. May be empty.</param>
    /// <returns>Returns the string that converts the execution of the specified log.</returns>
    string FormatExecution(IBdoLog log, string indent = "");

    /// <summary>
    /// Converts the detail of the log to the string.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="indent">The indentation to apply. May be empty.</param>
    /// <returns>Returns the string that converts the detail of the specified log.</returns>
    string FormatDetail(IBdoLog log, string indent = "");

    /// <summary>
    /// Converts the log event to the string.
    /// </summary>
    /// <param name="ev">The event to consider.</param>
    /// <returns>Returns the string that converts the specified log event.</returns>
    string Format(IBdoLogEvent ev, string indent = "");

    /// <summary>
    /// Converts the detail of the log event to the string.
    /// </summary>
    /// <param name="ev">The event to consider.</param>
    /// <param name="indent">The indentation to apply. May be empty.</param>
    /// <returns>Returns the string that converts the detail of the specified log event.</returns>
    string FormatDetail(IBdoLogEvent ev, string indent = "");
}