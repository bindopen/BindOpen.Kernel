using BindOpen.Data.Helpers;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using System.Text;

namespace BindOpen.Logging.Formatters;

/// <summary>
/// This class represents a snap logger formater.
/// </summary>
public class BdoSnapLoggerFormatter : IBdoLoggerFormatter
{
    // Log --------------------------

    /// <summary>
    /// Converts the log to a string.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="indent">The indentation prefix to apply. May be empty.</param>
    /// <returns>The formatted string representation of the specified log, or <see langword="null"/> if <paramref name="log"/> is <see langword="null"/>.</returns>
    public string Format(IBdoLog log, string indent = "")
    {
        if (log is null)
        {
            return null;
        }

        var sb = new StringBuilder();
        AppendLog(sb, log, indent ?? string.Empty, 0);
        return sb.ToString();
    }

    /// <inheritdoc />
    public void AppendFormat(StringBuilder sb, IBdoLog log, string indent = "")
    {
        if (sb is not null && log is not null)
        {
            AppendLog(sb, log, indent ?? string.Empty, 0);
        }
    }

    /// <summary>
    /// Converts the execution of the log to a string.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="indent">The indentation prefix to apply. May be empty.</param>
    /// <returns>The formatted string representation of the log execution, or <see langword="null"/> if <paramref name="log"/> is <see langword="null"/>.</returns>
    public string FormatExecution(IBdoLog log, string indent = "")
    {
        if (log is null)
        {
            return null;
        }

        var status = log.Execution?.Status.ToString();
        if (string.IsNullOrEmpty(status))
        {
            return string.Empty;
        }

        var sb = new StringBuilder();
        AppendFormatExecution(sb, log, indent);
        return sb.ToString();
    }

    /// <inheritdoc />
    public void AppendFormatExecution(StringBuilder sb, IBdoLog log, string indent = "")
    {
        if (sb is null || log is null)
        {
            return;
        }

        var status = log.Execution?.Status.ToString();
        if (!string.IsNullOrEmpty(status))
        {
            sb.Append(indent)
              .Append("o (Log ID=")
              .Append(log.Identifier)
              .Append(')')
              .Append(status)
              .AppendLine();
        }
    }

    /// <summary>
    /// Converts the detail of the log to a string.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="indent">The indentation prefix to apply. May be empty.</param>
    /// <returns>The formatted string representation of the log detail, or <see langword="null"/> if <paramref name="log"/> is <see langword="null"/>.</returns>
    public string FormatDetail(IBdoLog log, string indent = "")
    {
        if (log is null)
        {
            return null;
        }

        var detail = log.Detail?.ToString();
        if (string.IsNullOrEmpty(detail))
        {
            return string.Empty;
        }

        var sb = new StringBuilder();
        AppendFormatDetail(sb, log, indent);
        return sb.ToString();
    }

    /// <inheritdoc />
    public void AppendFormatDetail(StringBuilder sb, IBdoLog log, string indent = "")
    {
        if (sb is null || log is null)
        {
            return;
        }

        var detail = log.Detail?.ToString();
        if (!string.IsNullOrEmpty(detail))
        {
            sb.Append(indent)
              .Append("o (Log ID=")
              .Append(log.Identifier)
              .Append(')')
              .Append(detail)
              .AppendLine();
        }
    }

    // Event ------------------------

    /// <summary>
    /// Converts the log event to a string.
    /// </summary>
    /// <param name="ev">The event to consider.</param>
    /// <param name="indent">The indentation prefix to apply. May be empty.</param>
    /// <returns>The formatted string representation of the specified log event, or <see langword="null"/> if <paramref name="ev"/> is <see langword="null"/>.</returns>
    public string Format(IBdoLogEvent ev, string indent = "")
    {
        if (ev is null)
        {
            return null;
        }

        var sb = new StringBuilder();
        AppendEvent(sb, ev, indent ?? string.Empty, 0);
        return sb.ToString();
    }

    /// <inheritdoc />
    public void AppendFormat(StringBuilder sb, IBdoLogEvent ev, string indent = "")
    {
        if (sb is not null && ev is not null)
        {
            AppendEvent(sb, ev, indent ?? string.Empty, 0);
        }
    }

    /// <summary>
    /// Converts the detail of the log event to a string.
    /// </summary>
    /// <param name="ev">The event to consider.</param>
    /// <param name="indent">The indentation prefix to apply. May be empty.</param>
    /// <returns>The formatted string representation of the log event detail, or <see langword="null"/> if <paramref name="ev"/> is <see langword="null"/>.</returns>
    public string FormatDetail(IBdoLogEvent ev, string indent = "")
    {
        if (ev is null)
        {
            return null;
        }

        var detail = ev.Detail?.ToString();
        if (string.IsNullOrEmpty(detail))
        {
            return string.Empty;
        }

        var sb = new StringBuilder();
        AppendFormatDetail(sb, ev, indent);
        return sb.ToString();
    }

    /// <inheritdoc />
    public void AppendFormatDetail(StringBuilder sb, IBdoLogEvent ev, string indent = "")
    {
        if (sb is null || ev is null)
        {
            return;
        }

        var detail = ev.Detail?.ToString();
        if (!string.IsNullOrEmpty(detail))
        {
            sb.Append(indent)
              .Append("o (Event ID=")
              .Append(ev.Identifier)
              .Append(')')
              .Append(detail)
              .AppendLine();
        }
    }

    // Helpers ----------------------

    private static void AppendLog(StringBuilder sb, IBdoLog log, string baseIndent, int depth)
    {
        var hasTitle = !string.IsNullOrEmpty(log.Title);
        var hasDescription = !string.IsNullOrEmpty(log.Description);

        if (hasTitle || hasDescription)
        {
            sb.Append(baseIndent);
            if (depth > 0)
            {
                sb.Append(' ', depth);
            }

            sb.Append("o ");

            if (hasTitle)
            {
                sb.Append(log.Title);
            }

            if (hasDescription)
            {
                if (hasTitle)
                {
                    sb.Append(" | ");
                }

                sb.Append(log.Description);
            }

            sb.AppendLine();
        }

        if (log is IBdoCompleteLog dynamicLog && dynamicLog._Events is { Count: > 0 } events)
        {
            for (var i = 0; i < events.Count; i++)
            {
                var ev = events[i];
                if (ev is not null)
                {
                    AppendEvent(sb, ev, baseIndent, depth + 1);
                }
            }
        }
    }

    private static void AppendEvent(StringBuilder sb, IBdoLogEvent ev, string baseIndent, int depth)
    {
        var title = ev.Title ?? ev.Log?.Title;
        var description = ev.Description ?? ev.Log?.Description;
        var dateText = StringHelper.ToString(ev.Date);

        var hasDate = !string.IsNullOrEmpty(dateText);
        var hasKind = ev.Kind is not BdoEventKinds.Any;
        var hasTitle = !string.IsNullOrEmpty(title);
        var hasDescription = !string.IsNullOrEmpty(description);
        var hasChildLog = ev.Log is not null;

        if (hasDate || hasKind || hasTitle || hasDescription || hasChildLog)
        {
            sb.Append(baseIndent);
            if (depth > 0)
            {
                sb.Append(' ', depth);
            }

            sb.Append(hasChildLog ? "o " : "- ");

            if (hasDate)
            {
                sb.Append(dateText);
            }

            if (hasKind)
            {
                sb.Append(ev.Kind).Append(": ");
            }

            if (hasTitle)
            {
                sb.Append(title);
            }
            else if (hasChildLog)
            {
                sb.Append("(Log ID=").Append(ev.Log.Identifier).Append(')');
            }

            if (hasDescription)
            {
                if (hasTitle || hasChildLog)
                {
                    sb.Append(" | ");
                }

                sb.Append(description);
            }

            sb.AppendLine();
        }

        if (ev.Log is IBdoCompleteLog dynamicLog && dynamicLog._Events is { Count: > 0 } events)
        {
            for (var i = 0; i < events.Count; i++)
            {
                var childEv = events[i];
                if (childEv is not null)
                {
                    AppendEvent(sb, childEv, baseIndent, depth + 1);
                }
            }
        }
    }
}