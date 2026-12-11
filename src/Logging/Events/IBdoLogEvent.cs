using BindOpen.Data;
using BindOpen.Logging.Logs;
using System.Collections.Generic;

namespace BindOpen.Logging.Events;

/// <summary>
/// This interface defines a log event.
/// </summary>
public interface IBdoLogEvent : IBdoEvent, IChild<IBdoCompleteLog>, IChildClonable<IBdoLogEvent, IBdoCompleteLog>
{
    /// <summary>
    /// The log.
    /// </summary>
    IBdoCompleteLog Log { get; set; }

    /// <summary>
    /// The result code.
    /// </summary>
    string ResultCode { get; set; }

    /// <summary>
    /// The source.
    /// </summary>
    string Source { get; set; }

    /// <summary>
    /// The stack traces.
    /// </summary>
    IList<IBdoLogEventStackTrace> StackTraces { get; set; }
}