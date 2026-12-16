using Microsoft.Extensions.Logging;

namespace BindOpen.Logging.Loggers;

/// <summary>
/// This interface defines an external logger that wraps a native logger.
/// </summary>
/// <typeparam name="T">The type of the logger formater.</typeparam>
public interface IBdoExternalLogger<T> : IBdoLogger<T>
    where T : IBdoLoggerFormater, new()
{
    /// <summary>
    /// Gets the underlying native logger.
    /// </summary>
    ILogger ExternalLogger { get; }

    /// <summary>
    /// Sets the native logger.
    /// </summary>
    /// <param name="nativeLogger">The native logger to consider.</param>
    /// <returns>The logger with the native logger set.</returns>
    IBdoExternalLogger<T> SetExternal(ILogger nativeLogger);
}