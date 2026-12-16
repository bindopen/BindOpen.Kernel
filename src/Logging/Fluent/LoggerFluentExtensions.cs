using BindOpen.Logging.Loggers;
using System;
using System.Collections.Generic;

namespace BindOpen.Logging.Fluent;

/// <summary>
/// This static class provides fluent extensions to <see cref="IBdoLoggerTracked"/>.
/// </summary>
/// <seealso cref="IBdoLoggerTracked"/>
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

        tracked.Loggers = loggers is { Length: > 0 }
            ? new List<IBdoLogger>(loggers)
            : null;

        return tracked;
    }
}