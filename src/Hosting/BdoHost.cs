using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Stores;
using BindOpen.Hosting.Settings;
using BindOpen.Logging;
using BindOpen.Logging.Events;
using BindOpen.Logging.Listeners;
using BindOpen.Logging.Logs;
using BindOpen.Logging.Process;
using BindOpen.Scoping;
using BindOpen.Scoping.Stores;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BindOpen.Hosting;

/// <summary>
/// This class represents a BindOpen host, which orchestrates the loading
/// of settings, extensions and data stores at start-up.
/// </summary>
public partial class BdoHost() : BdoScope(), IBdoHost
{
    // ------------------------------------------
    // IBdoHost Implementation
    // ------------------------------------------

    /// <summary>
    /// The options of this instance.
    /// </summary>
    public IBdoHostOptions Options { get; set; }

    /// <summary>
    /// Gets or sets the primary real-time log listener used by the host.
    /// </summary>
    public IBdoLogListener Listener { get; set; }

    /// <summary>
    /// Gets or sets additional real-time log listeners used by the host.
    /// </summary>
    public List<IBdoLogListener> Listeners { get; set; }

    /// <summary>
    /// Gets the current execution state of the host.
    /// </summary>
    public BdoProcessExecutionState State => _state;

    protected BdoProcessExecutionState _state;

    /// <summary>
    /// Creates a new root <see cref="IBdoCompleteLog"/> wired to the host's listeners.
    /// </summary>
    public virtual IBdoCompleteLog NewLog()
    {
        var log = BdoLogging.NewLog();

        if (Listener is not null)
        {
            log.AddListener(Listener);
        }

        if (Listeners is { Count: > 0 })
        {
            for (var i = 0; i < Listeners.Count; i++)
            {
                log.AddListener(Listeners[i]);
            }
        }

        return log;
    }

    /// <summary>
    /// Starts the application.
    /// </summary>
    public virtual void Start()
    {
        _state = BdoProcessExecutionState.Pending;

        Initialize();

        using var log = NewLog();
        log.AddEvent(BdoEventKinds.Message, "Host starting...");

        if (_state == BdoProcessExecutionState.Pending)
        {
            log.AddEvent(BdoEventKinds.Message, "Host started successfully");
            InitSucceeds();
        }
        else
        {
            log.AddEvent(BdoEventKinds.Message, "Host loaded with errors");
            Stop();
            InitFails();
        }
    }

    /// <summary>
    /// Indicates the application ends.
    /// </summary>
    public virtual void Stop()
    {
        _state = BdoProcessExecutionState.Ended;
        Clear();

        using var log = NewLog();
        log.AddEvent(BdoEventKinds.Message, q => q.WithTitle("Host ended"));
    }

    // Trigger actions --------------------------------------

    public event EventHandler OnInitSucceeds;

    private void InitSucceeds()
    {
        InvokeTriggerAction(HostBdoEventKinds.OnInitSuccess);
        OnInitSucceeds?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler OnInitFails;

    private void InitFails()
    {
        InvokeTriggerAction(HostBdoEventKinds.OnInitFailure);
        OnInitFails?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler OnExecutionSucceeds;

    private void ExecutionSucceeds()
    {
        InvokeTriggerAction(HostBdoEventKinds.OnExecutionSucess);
        OnExecutionSucceeds?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler OnExecutionFails;

    private void ExecutionFails()
    {
        InvokeTriggerAction(HostBdoEventKinds.OnExecutionFailure);
        OnExecutionFails?.Invoke(this, EventArgs.Empty);
    }

    private void InvokeTriggerAction(HostBdoEventKinds eventKind)
    {
        var action = Options?.EventActions?.FirstOrDefault(q => (eventKind & HostBdoEventKinds.Any) == (q.EventKind & HostBdoEventKinds.Any));
        action?._Action?.Invoke(this);
    }

    // Paths --------------------------------------

    /// <summary>
    /// Initializes the host by updating its options,
    /// loading settings, extensions and the data store.
    /// </summary>
    /// <returns>True if the host was initialized successfully; otherwise, false.</returns>
    protected virtual bool Initialize()
    {
        var loaded = true;

        Options.Update();

        Listener = Options.ListenerInit?.Invoke(this);

        using var log = NewLog();

        var subLog = log.InsertChild(BdoEventKinds.Message, "Initializing host...");

        IBdoLog childLog = null;

        DataStore.AddItems(("$host", this));

        try
        {
            childLog = subLog?.InsertChild(BdoEventKinds.Message, "Loading host configuration...");

            Options.Settings ??= BdoData.NewMetaWrapper<BdoHostSettings>(this);

            if (Options?.ConfigurationFiles != null)
            {
                foreach (var file in Options.ConfigurationFiles)
                {
                    if (loaded)
                    {
                        var path = file.Path.GetConcatenatedPath(this.GetKnownPath(BdoHostPathKind.RootFolder));

                        if (!File.Exists(path))
                        {
                            loaded &= !file.IsRequired;
                            subLog?.AddEvent(
                                file.IsRequired ? BdoEventKinds.Error : BdoEventKinds.Warning,
                                "Host config file ('" + BdoDefaultHostPaths.__DefaultHostConfigFileName + "') not found");
                        }
                        else
                        {
                            ConfigurationDto configDto = null;
                            var fileExtension = ConfigurationFileExtenions.Any;

                            if (fileExtension == ConfigurationFileExtenions.Any)
                            {
                                fileExtension = (Path.GetExtension(path)?.ToLower()) switch
                                {
                                    ".json" => ConfigurationFileExtenions.Json,
                                    _ => ConfigurationFileExtenions.Xml,
                                };
                            }

                            switch (fileExtension)
                            {
                                case ConfigurationFileExtenions.Json:
                                    configDto = JsonHelper.LoadJson<ConfigurationDto>(path, log);
                                    break;
                                case ConfigurationFileExtenions.Xml:
                                    configDto = XmlHelper.LoadXml<ConfigurationDto>(path, log);
                                    break;
                            }

                            var config = configDto.ToPoco();

                            Options.Settings.UpdateDetail(config);
                            Options.Settings.UpdateProperties();

                            if (childLog?.HasEvent(BdoEventKinds.Error, BdoEventKinds.Exception) != true)
                            {
                                childLog?.AddEvent(BdoEventKinds.Message, "Host config loaded");
                            }
                        }
                    }
                }
            }

            if (loaded)
            {
                childLog = subLog?.InsertChild(BdoEventKinds.Message, "Loading extensions...");

                loaded &= this.LoadExtensions(
                    q => q = Options.ExtensionLoadOptions
                        .AddSource(DatasourceKind.Repository, this.GetKnownPath(BdoHostPathKind.LibraryFolder)),
                    childLog);
            }

            if (_state == BdoProcessExecutionState.Pending)
            {
                Clear();

                DepotStore = Options?.DepotStore;

                childLog = subLog?.InsertChild(BdoEventKinds.Message, "Loading data store...");
                if (DepotStore == null)
                {
                    childLog?.AddEvent(BdoEventKinds.Message, title: "No data store registered");
                }
                else
                {
                    loaded &= DepotStore.LoadLazy(this, childLog);

                    if (childLog?.HasEvent(BdoEventKinds.Error, BdoEventKinds.Exception) != true)
                    {
                        childLog?.AddEvent(BdoEventKinds.Message, "Data store loaded (" + DepotStore.Depots.Count + " depots added)");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            subLog?.AddException(ex);
        }

        _state = loaded ? BdoProcessExecutionState.Pending : BdoProcessExecutionState.Ended;

        return loaded;
    }
}