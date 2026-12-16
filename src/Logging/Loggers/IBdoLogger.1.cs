namespace BindOpen.Logging.Loggers;

/// <summary>
/// This interface defines a generic logger that uses the specified formater.
/// </summary>
/// <typeparam name="T">The type of the logger formater.</typeparam>
public interface IBdoLogger<T> : IBdoLogger
    where T : IBdoLoggerFormater, new()
{
    /// <summary>
    /// Gets the formater used by this logger.
    /// </summary>
    T Formater { get; }
}