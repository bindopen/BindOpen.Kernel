namespace BindOpen.Logging.Loggers;

/// <summary>
/// This class represents a console logger that uses the default formater.
/// </summary>
public class BdoConsoleLogger() : BdoConsoleLogger<BdoSnapLoggerFormater>()
{
}