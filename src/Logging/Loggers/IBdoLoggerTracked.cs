using System.Collections.Generic;

namespace BindOpen.Logging.Loggers;

/// <summary>
/// This interface defines an object tracked by loggers.
/// </summary>
public interface IBdoLoggerTracked
{
    /// <summary>
    /// Gets or sets the loggers tracking this instance.
    /// </summary>
    List<IBdoLogger> Loggers { get; set; }
}