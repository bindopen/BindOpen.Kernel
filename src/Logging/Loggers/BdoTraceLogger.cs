namespace BindOpen.Logging.Loggers;

/// <summary>
/// This class represents a trace logger that uses the default formater.
/// </summary>
public class BdoTraceLogger() : BdoTraceLogger<BdoSnapLoggerFormater>()
{
}