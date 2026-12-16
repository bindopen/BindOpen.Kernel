using BindOpen.Data;
using BindOpen.Data.Objects;

namespace BindOpen.Logging.Events;

/// <summary>
/// This interface defines a log event stack trace.
/// </summary>
public interface IBdoLogEventStackTrace : IBdoObject
{
    /// <summary>
    /// Gets or sets the full name of the class.
    /// </summary>
    string FullClassName { get; set; }

    /// <summary>
    /// Gets or sets the name of the called method.
    /// </summary>
    string MethodName { get; set; }

    /// <summary>
    /// Gets or sets the parameters of the called method.
    /// </summary>
    string MethodParams { get; set; }

    /// <summary>
    /// Gets or sets the path of the called file.
    /// </summary>
    string FilePath { get; set; }

    /// <summary>
    /// Gets or sets the called line number.
    /// </summary>
    string LineNumber { get; set; }
}