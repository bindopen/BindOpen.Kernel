using BindOpen.Hosting.Settings;
using BindOpen.Logging;
using BindOpen.Logging.Loggers;
using BindOpen.Scoping;
using System;

namespace BindOpen.Hosting;

/// <summary>
/// This interface defines a BindOpen host.
/// </summary>
public interface IBdoHost : IBdoScope, IBdoLoggerTracked
{
    /// <summary>
    /// Gets the current execution state of the host.
    /// </summary>
    ProcessExecutionState State { get; }

    /// <summary>
    /// Gets or sets the options of this instance.
    /// </summary>
    IBdoHostOptions Options { get; set; }

    /// <summary>
    /// Starts the application.
    /// </summary>
    void Start();

    /// <summary>
    /// Indicates the application ends.
    /// </summary>
    void Stop();

    // Trigger actions --------------------------------------

    /// <summary>
    /// Occurs when the host initialization succeeds.
    /// </summary>
    event EventHandler OnInitSucceeds;

    /// <summary>
    /// Occurs when the host initialization fails.
    /// </summary>
    event EventHandler OnInitFails;

    /// <summary>
    /// Occurs when the host execution succeeds.
    /// </summary>
    event EventHandler OnExecutionSucceeds;

    /// <summary>
    /// Occurs when the host execution fails.
    /// </summary>
    event EventHandler OnExecutionFails;
}