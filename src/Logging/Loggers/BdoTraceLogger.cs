namespace BindOpen.Logging.Loggers;

/// <summary>
/// This class represents a trace logger that uses the default formater.
/// </summary>
public class BdoTraceLogger : BdoTraceLogger<BdoSnapLoggerFormater>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BdoTraceLogger"/> class.
    /// </summary>
    public BdoTraceLogger() : base()
    {
    }
}
