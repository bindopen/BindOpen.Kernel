using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using System;
using System.Collections.Generic;

namespace BindOpen.Logging.Listeners;

/// <summary>
/// Represents a flat log entry exported from a structured logger (such as Serilog) or persistence store.
/// </summary>
public sealed record BdoFlatLogEntry(
    string EventId,
    string LogId,
    string ParentLogId,
    string ChildLogId,
    BdoEventKinds Kind,
    string Title,
    string Description = null,
    DateTime? Date = null,
    string ResultCode = null,
    string Source = null);
