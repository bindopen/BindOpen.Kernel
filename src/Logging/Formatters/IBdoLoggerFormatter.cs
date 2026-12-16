using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using System.Text;

namespace BindOpen.Logging.Formatters;

/// <summary>
/// This interface defines a logger formater.
/// </summary>
public interface IBdoLoggerFormatter
{
    /// <summary>
    /// Converts the log to a string.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="indent">The indentation to apply. May be empty.</param>
    /// <returns>The formatted string representation of the specified log.</returns>
    string Format(IBdoLog log, string indent = "");

    /// <summary>
    /// Converts the execution of the log to a string.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="indent">The indentation to apply. May be empty.</param>
    /// <returns>The formatted string representation of the log execution.</returns>
    string FormatExecution(IBdoLog log, string indent = "");

    /// <summary>
    /// Converts the detail of the log to a string.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="indent">The indentation to apply. May be empty.</param>
    /// <returns>The formatted string representation of the log detail.</returns>
    string FormatDetail(IBdoLog log, string indent = "");

    /// <summary>
    /// Converts the log event to a string.
    /// </summary>
    /// <param name="ev">The event to consider.</param>
    /// <param name="indent">The indentation to apply. May be empty.</param>
    /// <returns>The formatted string representation of the specified log event.</returns>
    string Format(IBdoLogEvent ev, string indent = "");

    /// <summary>
    /// Converts the detail of the log event to a string.
    /// </summary>
    /// <param name="ev">The event to consider.</param>
    /// <param name="indent">The indentation to apply. May be empty.</param>
    /// <returns>The formatted string representation of the log event detail.</returns>
    string FormatDetail(IBdoLogEvent ev, string indent = "");

    /// <summary>
    /// Appends the formatted log to the specified <see cref="StringBuilder"/>.
    /// </summary>
    void AppendFormat(StringBuilder sb, IBdoLog log, string indent = "")
        => sb.Append(Format(log, indent));

    /// <summary>
    /// Appends the formatted log execution to the specified <see cref="StringBuilder"/>.
    /// </summary>
    void AppendFormatExecution(StringBuilder sb, IBdoLog log, string indent = "")
        => sb.Append(FormatExecution(log, indent));

    /// <summary>
    /// Appends the formatted log detail to the specified <see cref="StringBuilder"/>.
    /// </summary>
    void AppendFormatDetail(StringBuilder sb, IBdoLog log, string indent = "")
        => sb.Append(FormatDetail(log, indent));

    /// <summary>
    /// Appends the formatted log event to the specified <see cref="StringBuilder"/>.
    /// </summary>
    void AppendFormat(StringBuilder sb, IBdoLogEvent ev, string indent = "")
        => sb.Append(Format(ev, indent));

    /// <summary>
    /// Appends the formatted log event detail to the specified <see cref="StringBuilder"/>.
    /// </summary>
    void AppendFormatDetail(StringBuilder sb, IBdoLogEvent ev, string indent = "")
        => sb.Append(FormatDetail(ev, indent));
}