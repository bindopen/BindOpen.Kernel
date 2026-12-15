using BindOpen.Logging.Loggers;
using System;
namespace BindOpen.Logging.Fluent;

/// <summary>
/// This class represents an extension of the <see cref="IBdoLoggerTracked"/> interface.
/// </summary>
public static class LoggerFluentExtensions
{
    /// <summary>
    /// Sets the loggers of the specified tracked object.
    /// </summary>
    /// <typeparam name="T">The type of the tracked object.</typeparam>
    /// <param name="tracked">The tracked object to consider.</param>
    /// <param name="loggers">The loggers to set.</param>
    /// <returns>The tracked object.</returns>
    public static T WithLoggers<T>(
        this T tracked,
        params IBdoLogger[] loggers)
        where T : IBdoLoggerTracked
    {
        ArgumentNullException.ThrowIfNull(tracked);
        tracked.Loggers = [.. loggers];

        return tracked;
    }
}
