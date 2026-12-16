using BindOpen.Data.Objects;

namespace BindOpen.Logging.Events;

/// <summary>
/// This class defines a stack trace frame of a log event.
/// </summary>
public class BdoLogEventStackTrace() : BdoObject(), IBdoLogEventStackTrace
{
    /// <summary>
    /// Gets or sets the full name of the class.
    /// </summary>
    public string FullClassName { get; set; }

    /// <summary>
    /// Gets or sets the name of the called method.
    /// </summary>
    public string MethodName { get; set; }

    /// <summary>
    /// Gets or sets the parameters of the called method.
    /// </summary>
    public string MethodParams { get; set; }

    /// <summary>
    /// Gets or sets the path of the called file.
    /// </summary>
    public string FilePath { get; set; }

    /// <summary>
    /// Gets or sets the called line number.
    /// </summary>
    public string LineNumber { get; set; }
}