using BindOpen.Data;
using BindOpen.Data.Stores;
using BindOpen.Logging.Logs;
using BindOpen.Scoping.Connectors;
using BindOpen.Scoping.Entities;
using BindOpen.Scoping.Functions;
using BindOpen.Scoping.Stores;
using BindOpen.Scoping.Tasks;
using System;
using System.Reflection;

namespace BindOpen.Scoping;

/// <summary>
/// This static class provides high-performance extension methods for <see cref="IBdoScope"/>,
/// leveraging O(1) store lookups and the single-pass assembly reflection cache.
/// </summary>
public static class BdoScopeExtensions
{
    // ------------------------------------------
    // EXTENSION LOADING
    // ------------------------------------------

    /// <summary>
    /// Loads extensions into the specified scope using the provided load options.
    /// </summary>
    public static bool LoadExtensions<T>(
        this T scope,
        IExtensionLoadOptions options,
        IBdoLog log = null)
        where T : IBdoScope
    {
        if (scope?.ExtensionStore == null) return false;

        using var loader = new BdoExtensionStoreLoader(
            scope.AppDomain,
            scope.ExtensionStore,
            options);

        return loader.LoadAll(log);
    }

    /// <summary>
    /// Loads extensions into the specified scope using a configuration action for load options.
    /// </summary>
    public static bool LoadExtensions<T>(
        this T scope,
        Action<IExtensionLoadOptions> loadOptionsAction,
        IBdoLog log = null)
        where T : IBdoScope
    {
        if (scope?.ExtensionStore == null) return false;

        using var loadOptions = loadOptionsAction != null ? new ExtensionLoadOptions() : null;
        loadOptionsAction?.Invoke(loadOptions);

        return scope.LoadExtensions(loadOptions, log);
    }

    /// <summary>
    /// Loads extensions from the assembly containing <typeparamref name="TAssemblyMarker"/>
    /// directly via <see cref="BdoExtensionAssemblyCache"/>, bypassing reference resolution and disk probing.
    /// </summary>
    public static bool LoadExtensionsFrom<TScope, TAssemblyMarker>(
        this TScope scope,
        BdoExtensionKinds kind = BdoExtensionKinds.Any,
        string alias = null,
        IBdoLog log = null)
        where TScope : IBdoScope
    {
        return scope.LoadExtensionsFrom(typeof(TAssemblyMarker).Assembly, kind, alias, log);
    }

    /// <summary>
    /// Loads extensions from the specified <see cref="Assembly"/> directly via <see cref="BdoExtensionAssemblyCache"/>.
    /// </summary>
    public static bool LoadExtensionsFrom<TScope>(
        this TScope scope,
        Assembly assembly,
        BdoExtensionKinds kind = BdoExtensionKinds.Any,
        string alias = null,
        IBdoLog log = null)
        where TScope : IBdoScope
    {
        if (scope?.ExtensionStore == null || assembly == null) return false;

        var catalog = BdoExtensionAssemblyCache.GetOrBuild(assembly, log);

        if (kind == BdoExtensionKinds.Any)
        {
            catalog.RegisterInto(scope.ExtensionStore, BdoExtensionKinds.Connector, alias);
            catalog.RegisterInto(scope.ExtensionStore, BdoExtensionKinds.Entity, alias);
            catalog.RegisterInto(scope.ExtensionStore, BdoExtensionKinds.Function, alias);
            catalog.RegisterInto(scope.ExtensionStore, BdoExtensionKinds.Task, alias);
            return true;
        }

        if ((kind & BdoExtensionKinds.Connector) != 0)
            catalog.RegisterInto(scope.ExtensionStore, BdoExtensionKinds.Connector, alias);

        if ((kind & BdoExtensionKinds.Entity) != 0)
            catalog.RegisterInto(scope.ExtensionStore, BdoExtensionKinds.Entity, alias);

        if ((kind & BdoExtensionKinds.Function) != 0)
            catalog.RegisterInto(scope.ExtensionStore, BdoExtensionKinds.Function, alias);

        if ((kind & BdoExtensionKinds.Task) != 0)
            catalog.RegisterInto(scope.ExtensionStore, BdoExtensionKinds.Task, alias);

        return true;
    }

    /// <summary>
    /// Registers a single extension runtime type into the scope without scanning its enclosing assembly.
    /// </summary>
    public static bool LoadExtensionType<TScope, TExtension>(
        this TScope scope,
        IBdoLog log = null)
        where TScope : IBdoScope
    {
        return scope.LoadExtensionTypes(log, typeof(TExtension));
    }

    /// <summary>
    /// Registers explicit extension runtime types into the scope without scanning their enclosing assemblies.
    /// </summary>
    public static bool LoadExtensionTypes<TScope>(
        this TScope scope,
        IBdoLog log = null,
        params Type[] types)
        where TScope : IBdoScope
    {
        if (scope?.ExtensionStore == null || types == null || types.Length == 0) return false;

        return scope.LoadExtensions(options => options.AddTypes(types), log);
    }

    /// <summary>
    /// Registers pre-built extension definitions directly into the scope's store in O(1) with zero reflection.
    /// </summary>
    public static TScope AddExtensionDefinitions<TScope>(
        this TScope scope,
        params IBdoExtensionDefinition[] definitions)
        where TScope : IBdoScope
    {
        if (scope?.ExtensionStore == null || definitions == null) return scope;

        for (int i = 0; i < definitions.Length; i++)
        {
            if (definitions[i] != null)
            {
                scope.ExtensionStore.Add(definitions[i]);
            }
        }

        return scope;
    }

    // ------------------------------------------
    // O(1) EXTENSION LOOKUPS
    // ------------------------------------------

    /// <summary>
    /// Retrieves a strongly-typed extension definition by its unique name in O(1).
    /// </summary>
    public static TDefinition GetExtensionDefinition<TDefinition>(
        this IBdoScope scope,
        string uniqueName)
        where TDefinition : class, IBdoExtensionDefinition
    {
        if (scope?.ExtensionStore == null || string.IsNullOrEmpty(uniqueName))
            return null;

        BdoExtensionKinds kind = typeof(TDefinition) switch
        {
            Type t when typeof(IBdoConnectorDefinition).IsAssignableFrom(t) => BdoExtensionKinds.Connector,
            Type t when typeof(IBdoEntityDefinition).IsAssignableFrom(t) => BdoExtensionKinds.Entity,
            Type t when typeof(IBdoFunctionDefinition).IsAssignableFrom(t) => BdoExtensionKinds.Function,
            Type t when typeof(IBdoTaskDefinition).IsAssignableFrom(t) => BdoExtensionKinds.Task,
            _ => BdoExtensionKinds.Any
        };

        return scope.ExtensionStore.GetDefinition(kind, uniqueName) as TDefinition;
    }

    /// <summary>
    /// Retrieves the extension definition associated with <typeparamref name="TExtension"/> in O(1).
    /// </summary>
    public static IBdoExtensionDefinition GetExtensionDefinitionFromType<TExtension>(
        this IBdoScope scope)
    {
        return scope?.ExtensionStore?.GetDefinitionFromType(typeof(TExtension));
    }

    /// <summary>
    /// Retrieves the extension definition associated with the specified runtime <paramref name="type"/> in O(1).
    /// </summary>
    public static IBdoExtensionDefinition GetExtensionDefinitionFromType(
        this IBdoScope scope,
        Type type)
    {
        if (type == null) return null;
        return scope?.ExtensionStore?.GetDefinitionFromType(type);
    }
}