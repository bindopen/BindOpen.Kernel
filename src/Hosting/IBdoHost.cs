using BindOpen.Hosting.Settings;
using BindOpen.Logging;
using BindOpen.Logging.Listeners;
using BindOpen.Logging.Logs;
using BindOpen.Logging.Process;
using BindOpen.Scoping;
using System;
using System.Collections.Generic;

namespace BindOpen.Hosting;

/// <summary>
/// This interface defines a BindOpen host.
/// </summary>
public interface IBdoHost : IBdoScope
{
    /// <summary>
    /// Gets the current execution state of the host.
    /// </summary>
    BdoProcessExecutionState State { get; }

    /// <summary>
    /// Gets or sets the options of this instance.
    /// </summary>
    IBdoHostOptions Options { get; set; }

    /// <summary>
    /// Gets or sets the primary real-time log listener used by the host.
    /// </summary>
    IBdoLogListener Listener { get; set; }

    /// <summary>
    /// Gets or sets additional real-time log listeners used by the host.
    /// </summary>
    List<IBdoLogListener> Listeners { get; set; }

    /// <summary>
    /// Creates a new root <see cref="IBdoCompleteLog"/> wired to the host's listeners.
    /// </summary>
    IBdoCompleteLog NewLog();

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