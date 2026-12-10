namespace BindOpen.Logging.Loggers;

/// <summary>
/// This interface defines a generic logger that uses the specified formater.
/// </summary>
/// <typeparam name="T">The type of the logger formater.</typeparam>
public interface IBdoLogger<T> : IBdoLogger
    where T : IBdoLoggerFormater, new()
{
    /// <summary>
    /// Initializes a new instance of the BdoLogger class.
    /// </summary>
    public T Formater { get; }
}