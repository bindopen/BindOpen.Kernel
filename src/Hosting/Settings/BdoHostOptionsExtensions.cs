using BindOpen.Data;
using BindOpen.Data.Helpers;
using BindOpen.Data.Stores;
using BindOpen.Logging;
using BindOpen.Logging.Formatters;
using BindOpen.Logging.Listeners;
using Microsoft.Extensions.Logging;
using System;

namespace BindOpen.Hosting.Settings;

/// <summary>
/// This static class provides extension methods for <see cref="IBdoHostOptions"/>.
/// </summary>
public static class BdoHostOptionsExtensions
{
    // Paths -------------------------------------------

    public static T AddRootFolder<T>(this T options, Predicate<IBdoHostOptions> predicate, string rootFolderPath)
        where T : IBdoHostOptions
    {
        if (options != null)
        {
            options.RootFolderPathAssignments ??= [];
            options.RootFolderPathAssignments.Add((predicate, rootFolderPath));
        }

        return options;
    }

    public static T SetRootFolder<T>(this T options, string path)
        where T : IBdoHostOptions
    {
        if (options != null)
        {
            options.RootFolderPathAssignments ??= [];
            options.RootFolderPathAssignments.Add((_ => true, path?.EndingWith(@"\").ToPath()));
        }

        return options;
    }

    // Settings -------------------------------------------

    public static T AddConfigurationFile<T>(
        this T options,
        string path = null,
        bool isRequired = false,
        ConfigurationFileExtenions extension = ConfigurationFileExtenions.Any)
        where T : IBdoHostOptions
    {
        if (options != null)
        {
            options.ConfigurationFiles ??= [];
            options.ConfigurationFiles.Add((path, isRequired, extension));
        }

        return options;
    }

    // Listeners -------------------------------------------

    /// <summary>
    /// Sets the real-time log listener initialization function.
    /// </summary>
    public static T SetListener<T>(this T options, Func<IBdoHost, IBdoLogListener> initListener)
        where T : IBdoHostOptions
    {
        ArgumentNullException.ThrowIfNull(options);
        options.ListenerInit = initListener;

        return options;
    }

    /// <summary>
    /// Configures the host to forward real-time log events to the specified <see cref="ILogger"/>.
    /// </summary>
    public static T SetListener<T>(
        this T options,
        ILogger logger,
        IBdoLoggerFormatter formatter = null,
        bool includeStructuredScope = true)
        where T : IBdoHostOptions
    {
        ArgumentNullException.ThrowIfNull(options);
        options.ListenerInit = logger is not null
            ? _ => new NativeLoggerListener(logger, formatter, includeStructuredScope)
            : null;

        return options;
    }

    /// <summary>
    /// Configures the host to forward real-time log events to a logger created from the specified <see cref="ILoggerFactory"/>.
    /// </summary>
    public static T SetListener<T>(
        this T options,
        ILoggerFactory factory,
        string categoryName = "BindOpen.Hosting",
        IBdoLoggerFormatter formatter = null,
        bool includeStructuredScope = true)
        where T : IBdoHostOptions
    {
        ArgumentNullException.ThrowIfNull(options);
        options.ListenerInit = factory is not null
            ? _ => BdoLogging.NewListener(factory, categoryName, formatter, includeStructuredScope)
            : null;

        return options;
    }

    // Trigger actions -------------------------------------------

    public static T ExecuteOnInitSuccess<T>(this T options, Action<IBdoHost> action)
        where T : IBdoHostOptions
    {
        if (options != null)
        {
            options.EventActions ??= [];
            options.EventActions.Add((HostBdoEventKinds.OnInitSuccess, action));
        }

        return options;
    }

    public static T ExecuteOnInitFailure<T>(this T options, Action<IBdoHost> action)
        where T : IBdoHostOptions
    {
        if (options != null)
        {
            options.EventActions ??= [];
            options.EventActions.Add((HostBdoEventKinds.OnInitFailure, action));
        }

        return options;
    }

    public static T ExecuteOnExecutionSuccess<T>(this T options, Action<IBdoHost> action)
        where T : IBdoHostOptions
    {
        if (options != null)
        {
            options.EventActions ??= [];
            options.EventActions.Add((HostBdoEventKinds.OnExecutionSucess, action));
        }

        return options;
    }

    public static T ExecuteOnExecutionFailure<T>(this T options, Action<IBdoHost> action)
        where T : IBdoHostOptions
    {
        if (options != null)
        {
            options.EventActions ??= [];
            options.EventActions.Add((HostBdoEventKinds.OnExecutionFailure, action));
        }

        return options;
    }

    public static T ThrowExceptionOnInitFailure<T>(this T options, bool throwException = false)
        where T : IBdoHostOptions
    {
        options?.ExecuteOnInitFailure(_ => throw new BdoHostLoadException("BindOpen options failed while loading"));

        return options;
    }

    public static T ThrowExceptionOnExecutionFailure<T>(this T options, bool throwException = false)
        where T : IBdoHostOptions
    {
        options?.ExecuteOnExecutionFailure(_ => throw new BdoHostLoadException("BindOpen options failed while loading"));

        return options;
    }

    // Depots -------------------------------------------

    public static T AddDepotStore<T>(this T options, Action<IBdoDepotStore> action = null)
        where T : IBdoHostOptions
    {
        if (options != null)
        {
            options.DepotStore ??= BdoData.NewDepotStore();
            action?.Invoke(options.DepotStore);
        }

        return options;
    }
}