using BindOpen.Data.Objects;
using BindOpen.Data.Stores;
using BindOpen.Logging;
using BindOpen.Logging.Listeners;
using BindOpen.Scoping;
using System;
using System.Collections.Generic;

namespace BindOpen.Hosting.Settings;

/// <summary>
/// This interface defines the options of a BindOpen host.
/// </summary>
public interface IBdoHostOptions : IBdoObject
{
    /// <summary>
    /// Updates the options by resolving the root folder path,
    /// configuration file paths and the library folder path.
    /// </summary>
    void Update();

    // Root ----------------------

    /// <summary>
    /// Gets the root folder path of this instance.
    /// </summary>
    string RootFolderPath { get; }

    /// <summary>
    /// The root folder path.
    /// </summary>
    List<(Predicate<IBdoHostOptions> Predicate, string Path)> RootFolderPathAssignments { get; set; }

    // Library ----------------------

    /// <summary>
    /// Gets or sets the library folder path of this instance.
    /// </summary>
    string LibraryFolderPath { get; set; }

    // Extensions ----------------------

    /// <summary>
    /// The extension load options.
    /// </summary>
    IExtensionLoadOptions ExtensionLoadOptions { get; set; }

    // Depots ----------------------

    /// <summary>
    /// The depot sets of this instance.
    /// </summary>
    IBdoDepotStore DepotStore { get; set; }

    // Configuration ----------------------

    /// <summary>
    /// The settings.
    /// </summary>
    IBdoSettings Settings { get; set; }

    /// <summary>
    /// The settings file path of this instance.
    /// </summary>
    List<(string Path, bool IsRequired, ConfigurationFileExtenions FileKind)> ConfigurationFiles { get; set; }

    /// <summary>
    /// Sets the options settings applying action on it.
    /// </summary>
    /// <param name="action">The action to apply on the settings.</param>
    IBdoHostOptions SetSettings(Action<IBdoSettings> action = null);

    /// <summary>
    /// Sets the options settings applying action on it.
    /// </summary>
    /// <typeparam name="T">The type of the settings.</typeparam>
    /// <param name="action">The action to apply on the settings.</param>
    IBdoHostOptions SetSettings<T>(Action<T> action = null) where T : class, IBdoSettings, new();

    // Listeners ----------------------

    /// <summary>
    /// Gets or sets the real-time log listener initialization function of this instance.
    /// </summary>
    Func<IBdoHost, IBdoLogListener> ListenerInit { get; set; }

    // Trigger actions ----------------------

    /// <summary>
    /// Gets or sets the actions that are executed when the host events occur.
    /// </summary>
    List<(HostBdoEventKinds EventKind, Action<IBdoHost> _Action)> EventActions { get; set; }
}