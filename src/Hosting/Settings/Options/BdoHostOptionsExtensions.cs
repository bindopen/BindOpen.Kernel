using BindOpen.Data;
using BindOpen.Data.Helpers;
using BindOpen.Data.Stores;
using BindOpen.Hosting.Settings;
using BindOpen.Logging.Loggers;
using System;
using System.Collections.Generic;

namespace BindOpen.Hosting;

/// <summary>
/// This static class provides extension methods for <see cref="IBdoHostOptions"/>.
/// </summary>
public static class BdoHostOptionsExtensions
{
    // Paths -------------------------------------------

    /// <summary>
    /// Adds a root folder path assignment.
    /// </summary>
    /// <param name="predicate">The condition that must be satisfied.</param>
    /// <param name="rootFolderPath">The root folder path.</param>
    /// <returns>Returns the options instance.</returns>
    public static T AddRootFolder<T>(this T options, Predicate<IBdoHostOptions> predicate, string rootFolderPath)
        where T : IBdoHostOptions
    {
        if (options != null)
        {
            options.RootFolderPathAssignments ??= new List<(Predicate<IBdoHostOptions> Predicate, string RootFolderPath)>();
            options.RootFolderPathAssignments.Add((predicate, rootFolderPath));
        }

        return options;
    }

    /// <summary>
    /// Sets the specified root folder path.
    /// </summary>
    /// <param name="path">The path to consider.</param>
    /// <returns>Returns the options instance.</returns>
    public static T SetRootFolder<T>(this T options, string path)
        where T : IBdoHostOptions
    {
        if (options != null)
        {
            options.RootFolderPathAssignments ??= new List<(Predicate<IBdoHostOptions> Predicate, string RootFolderPath)>();
            options.RootFolderPathAssignments.Add((_ => true, path?.EndingWith(@"\").ToPath()));
        }

        return options;
    }


    // Settings -------------------------------------------

    /// <summary>
    /// Adds the specified configuration file path.
    /// </summary>
    /// <param name="path">The configuration file path.</param>
    /// <param name="isRequired">Indicates whether the configuration file is required.</param>
    /// <returns>Returns the options instance.</returns>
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

    // Logs -------------------------------------------

    /// <summary>
    /// Sets the logger initialization function.
    /// </summary>
    /// <param name="initLogger">The logger initialization to consider.</param>
    /// <returns>Returns the options instance.</returns>
    public static T SetLogger<T>(this T options, Func<IBdoHost, IBdoLogger> initLogger)
        where T : IBdoHostOptions
    {
        if (options != null)
        {
            options.LoggerInit = initLogger;
        }

        return options;
    }

    // Trigger actions -------------------------------------------

    /// <summary>  
    /// The action that is executed when the start of this instance succedes.
    /// </summary>
    /// <param name="action">The action to execute.</param>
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

    /// <summary>
    /// The action that is executed when the start of this instance fails.
    /// </summary>
    /// <param name="action">The action to execute.</param>
    public static T ExecuteOnInitFailure<T>(this T options, Action<IBdoHost> action)
        where T : IBdoHostOptions
    {
        if (options != null)
        {
            options.EventActions ??= new();
            options.EventActions.Add((HostBdoEventKinds.OnInitFailure, action));
        }

        return options;
    }

    /// <summary>
    /// The action that is executed when this instance is successfully completed.
    /// </summary>
    /// <param name="action">The action to execute.</param>
    public static T ExecuteOnExecutionSuccess<T>(this T options, Action<IBdoHost> action)
        where T : IBdoHostOptions
    {
        if (options != null)
        {
            options.EventActions ??= new();
            options.EventActions.Add((HostBdoEventKinds.OnExecutionSucess, action));
        }

        return options;
    }

    /// <summary>
    /// The action that is executed when this instance execution fails.
    /// </summary>
    /// <param name="action">The action to execute.</param>
    public static T ExecuteOnExecutionFailure<T>(this T options, Action<IBdoHost> action)
        where T : IBdoHostOptions
    {
        if (options != null)
        {
            options.EventActions ??= new();
            options.EventActions.Add((HostBdoEventKinds.OnExecutionFailure, action));
        }

        return options;
    }

    /// <summary>
    /// Throws an exception when initialization fails.
    /// </summary>
    /// <param name="throwException">Indicates whether the exception should be thrown.</param>
    /// <returns>Returns the options instance.</returns>
    public static T ThrowExceptionOnInitFailure<T>(this T options, bool throwException = false)
        where T : IBdoHostOptions
    {
        if (options != null)
        {
            options.ExecuteOnInitFailure(_ => throw new BdoHostLoadException("BindOpen options failed while loading"));
        }

        return options;
    }

    /// <summary>
    /// Throws an exception when execution fails.
    /// </summary>
    /// <param name="throwException">Indicates whether the exception should be thrown.</param>
    /// <returns>Returns the options instance.</returns>
    public static T ThrowExceptionOnExecutionFailure<T>(this T options, bool throwException = false)
        where T : IBdoHostOptions
    {
        if (options != null)
        {
            options.ExecuteOnExecutionFailure(_ => throw new BdoHostLoadException("BindOpen options failed while loading"));
        }

        return options;
    }

    // Depots -------------------------------------------

    /// <summary>
    /// Adds the data store executing the specified action.
    /// </summary>
    /// <param name="action">The action to execute on the created data store.</param>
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