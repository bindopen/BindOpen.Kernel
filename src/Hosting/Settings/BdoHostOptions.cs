using BindOpen.Data;
using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using BindOpen.Data.Stores;
using BindOpen.Logging;
using BindOpen.Logging.Listeners;
using BindOpen.Scoping;
using BindOpen.Scoping.Stores;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BindOpen.Hosting.Settings;

/// <summary>
/// This class represents the options of a BindOpen host.
/// </summary>
public class BdoHostOptions : BdoObject, IBdoHostOptions
{
    // Root ----------------------

    /// <summary>
    /// Gets the root folder path of this instance.
    /// </summary>
    public string RootFolderPath => _rootFolderPath;

    private string _rootFolderPath;

    /// <summary>
    /// The root folder path.
    /// </summary>
    public List<(Predicate<IBdoHostOptions> Predicate, string Path)> RootFolderPathAssignments { get; set; }

    // Library ----------------------

    /// <summary>
    /// Gets or sets the library folder path of this instance.
    /// </summary>
    public string LibraryFolderPath { get; set; }

    // Extensions ----------------------

    /// <summary>
    /// The extension loading options.
    /// </summary>
    public IExtensionLoadOptions ExtensionLoadOptions { get; set; }

    // Depot initialization actions ----------------------

    /// <summary>
    /// The data store of this instance.
    /// </summary>
    public IBdoDepotStore DepotStore { get; set; }

    // Configuration ----------------------

    /// <summary>
    /// The settings.
    /// </summary>
    public IBdoSettings Settings { get; set; }

    /// <summary>
    /// Gets or sets the path of the configuration file.
    /// </summary>
    public string ConfigurationFilePath { get; set; }

    /// <summary>
    /// The settings file path of this instance.
    /// </summary>
    public List<(string Path, bool IsRequired, ConfigurationFileExtenions FileKind)> ConfigurationFiles { get; set; }

    /// <summary>
    /// Sets the options settings applying action on it.
    /// </summary>
    public IBdoHostOptions SetSettings(Action<IBdoSettings> action = null)
        => SetSettings<BdoHostSettings>(action);

    /// <summary>
    /// Sets the options settings applying action on it.
    /// </summary>
    public IBdoHostOptions SetSettings<T>(Action<T> action = null)
        where T : class, IBdoSettings, new()
    {
        Settings = new T();
        action?.Invoke((T)Settings);

        return this;
    }

    // Listeners -------------------------

    /// <summary>
    /// Gets or sets the real-time log listener initialization function of this instance.
    /// </summary>
    public Func<IBdoHost, IBdoLogListener> ListenerInit { get; set; }

    // Trigger actions ----------------------

    /// <summary>
    /// Gets or sets the actions that are executed when the host events occur.
    /// </summary>
    public List<(HostBdoEventKinds EventKind, Action<IBdoHost> _Action)> EventActions { get; set; }

    // Constructors ----------------------

    /// <summary>
    /// Instantiates a new instance of the BdoHostOptions class.
    /// </summary>
    public BdoHostOptions() : base()
    {
        ExtensionLoadOptions = new ExtensionLoadOptions()
            .AddSource(DatasourceKind.Memory)
            .AddSource(DatasourceKind.Repository, (@".\" + BdoDefaultHostPaths.__DefaultLibraryFolderPath).ToPath());
    }

    /// <summary>
    /// Updates this instance by resolving the root folder path,
    /// configuration file paths and the library folder path.
    /// </summary>
    public void Update()
    {
        var appRootFolderPath = FileHelper.GetAppRootFolderPath();
        var defaultConfifFilePath = @".\bindopen.xml";
        var directorySeparator = Path.DirectorySeparatorChar.ToString();

        // Root path

        RootFolderPathAssignments ??= [];

        var assignments = new List<(Predicate<IBdoHostOptions> Predicate, string Path)>();

        foreach (var assignment in RootFolderPathAssignments)
        {
            var folderPath = assignment.Path;
            if (string.IsNullOrEmpty(folderPath))
            {
                folderPath = appRootFolderPath;
            }

            folderPath = folderPath
                .GetConcatenatedPath(appRootFolderPath)
                .EndingWith(directorySeparator)
                .ToPath();

            assignments.Add((assignment.Predicate, folderPath));
        }

        var trueAssignment = assignments?.LastOrDefault(p => p.Predicate(this) == true);
        if (!string.IsNullOrEmpty(trueAssignment?.Path))
        {
            _rootFolderPath = trueAssignment?.Path;
        }
        else
        {
            _rootFolderPath = appRootFolderPath;
        }

        // Configuration paths

        if (!(ConfigurationFiles?.Count > 0))
        {
            ConfigurationFiles = [(null, false, ConfigurationFileExtenions.Any)];
        }

        var configurationFiles = new List<(string Path, bool IsRequired, ConfigurationFileExtenions Extension)>();

        foreach (var file in ConfigurationFiles)
        {
            var filePath = file.Path;

            if (file.Path == null)
            {
                filePath = defaultConfifFilePath;
            }

            filePath = filePath.GetConcatenatedPath(_rootFolderPath).ToPath();

            configurationFiles.Add((filePath, file.IsRequired, file.FileKind));
        }

        ConfigurationFiles = configurationFiles;

        // Library paths

        if (!string.IsNullOrEmpty(LibraryFolderPath))
        {
            this.WithLibraryFolder(
                LibraryFolderPath
                    .GetConcatenatedPath(_rootFolderPath)
                    .EndingWith(directorySeparator)
                    .ToPath());
        }

        ExtensionLoadOptions?.AddSource(DatasourceKind.Repository, LibraryFolderPath);
    }

    // IDisposable ----------------------

    private bool _isDisposed;

    /// <summary>
    /// Disposes this instance.
    /// </summary>
    protected override void Dispose(bool isDisposing)
    {
        if (_isDisposed)
        {
            return;
        }

        if (isDisposing)
        {
            ExtensionLoadOptions?.Dispose();
            DepotStore?.Dispose();
        }

        _isDisposed = true;

        base.Dispose(isDisposing);
    }
}