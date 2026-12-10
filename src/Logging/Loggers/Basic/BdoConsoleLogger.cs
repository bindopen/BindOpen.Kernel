namespace BindOpen.Logging.Loggers;

/// <summary>
/// This class represents a console logger that uses the default formater.
/// </summary>
public class BdoConsoleLogger : BdoConsoleLogger<BdoSnapLoggerFormater>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BdoConsoleLogger"/> class.
    /// </summary>
    public BdoConsoleLogger() : base()
    {
    }
}
