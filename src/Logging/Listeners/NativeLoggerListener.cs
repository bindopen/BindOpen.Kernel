using BindOpen.Logging.Events;
using BindOpen.Logging.Formatters;
using BindOpen.Logging.Listeners;
using BindOpen.Logging.Logs;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace BindOpen.Logging;

/// <summary>
/// Forwards real-time <see cref="IBdoLog"/> tree events to an <see cref="ILogger"/>
/// with structured hierarchy scope properties (compatible with Serilog, Seq, OpenTelemetry).
/// </summary>
public sealed class NativeLoggerListener(
    ILogger logger,
    IBdoLoggerFormatter formatter = null,
    bool includeStructuredScope = true) : IBdoLogListener
{
    private readonly ILogger _logger = logger;
    private readonly IBdoLoggerFormatter _formatter = formatter ?? new BdoSnapLoggerFormatter();
    private readonly bool _includeStructuredScope = includeStructuredScope;

    public void OnEventAdded(IBdoEvent ev, IBdoLog log, int depth)
    {
        if (_logger is null || ev is not IBdoLogEvent logEvent)
        {
            return;
        }

        var level = MapLogLevel(logEvent.Kind);
        if (!_logger.IsEnabled(level))
        {
            return;
        }

        var indent = depth > 0 ? new string(' ', depth * 2) : string.Empty;
        var message = _formatter.Format(logEvent, indent);
        if (string.IsNullOrEmpty(message))
        {
            return;
        }

        using var scope = _includeStructuredScope
            ? _logger.BeginScope(BuildScopeProperties(logEvent, log, depth))
            : null;

        _logger.Log(level, default, message, null, static (state, _) => state);
    }

    public void OnExecutionUpdated(IBdoLog log, int depth)
    {
        if (_logger is null || log?.Execution is null || !_logger.IsEnabled(LogLevel.Information))
        {
            return;
        }

        var indent = depth > 0 ? new string(' ', depth * 2) : string.Empty;
        var message = _formatter.FormatExecution(log, indent);
        if (string.IsNullOrEmpty(message))
        {
            return;
        }

        using var scope = _includeStructuredScope
            ? _logger.BeginScope(BuildLogScopeProperties(log, depth))
            : null;

        _logger.Log(LogLevel.Information, default, message, null, static (state, _) => state);
    }

    private static KeyValuePair<string, object>[] BuildScopeProperties(IBdoLogEvent ev, IBdoLog log, int depth)
    {
        var bdoLog = log as BdoLog;
        return
        [
            new("BdoEventId", ev.Identifier),
            new("BdoEventKind", ev.Kind.ToString()),
            new("BdoLogId", log?.Identifier),
            new("BdoParentLogId", bdoLog?.ParentId ?? log?.Parent?.Identifier),
            new("BdoChildLogId", ev.Log?.Identifier),
            new("BdoRootLogId", bdoLog?.RootId ?? log?.Identifier),
            new("BdoDepth", depth)
        ];
    }

    private static KeyValuePair<string, object>[] BuildLogScopeProperties(IBdoLog log, int depth)
    {
        var bdoLog = log as BdoLog;
        return
        [
            new("BdoLogId", log.Identifier),
            new("BdoParentLogId", bdoLog?.ParentId ?? log.Parent?.Identifier),
            new("BdoRootLogId", bdoLog?.RootId ?? log.Identifier),
            new("BdoDepth", depth)
        ];
    }

    private static LogLevel MapLogLevel(BdoEventKinds kind) => kind switch
    {
        BdoEventKinds.Checkpoint => LogLevel.Trace,
        BdoEventKinds.Warning => LogLevel.Warning,
        BdoEventKinds.Error => LogLevel.Error,
        BdoEventKinds.Exception => LogLevel.Critical,
        _ => LogLevel.Information
    };
}