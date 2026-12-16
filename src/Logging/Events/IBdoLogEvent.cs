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
    /// Gets or sets the child log of this instance.
    /// </summary>
    IBdoCompleteLog Log { get; set; }

    /// <summary>
    /// Gets or sets the result code of this instance.
    /// </summary>
    string ResultCode { get; set; }

    /// <summary>
    /// Gets or sets the source of this instance.
    /// </summary>
    string Source { get; set; }

    /// <summary>
    /// Gets or sets the stack traces of this instance.
    /// </summary>
    IList<IBdoLogEventStackTrace> StackTraces { get; set; }
}