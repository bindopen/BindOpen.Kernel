using BindOpen.Data;
using BindOpen.Logging.Logs;
using BindOpen.Scoping.Connectors;
using BindOpen.Scoping.Entities;
using BindOpen.Scoping.Functions;
using BindOpen.Scoping.Tasks;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;

namespace BindOpen.Scoping.Stores;

/// <summary>
/// Thread-safe, single-pass reflection cache for extension definitions discovered in an <see cref="Assembly"/>.
/// </summary>
internal sealed class BdoExtensionAssemblyCache
{
    private static readonly ConcurrentDictionary<Assembly, BdoExtensionAssemblyCache> Cache = new();

    public IBdoPackageDefinition PackageDefinition { get; }
    public IReadOnlyList<IBdoConnectorDefinition> Connectors { get; }
    public IReadOnlyList<IBdoEntityDefinition> Entities { get; }
    public IReadOnlyList<IBdoFunctionDefinition> Functions { get; }
    public IReadOnlyList<IBdoTaskDefinition> Tasks { get; }

    private BdoExtensionAssemblyCache(
        IBdoPackageDefinition packageDefinition,
        List<IBdoConnectorDefinition> connectors,
        List<IBdoEntityDefinition> entities,
        List<IBdoFunctionDefinition> functions,
        List<IBdoTaskDefinition> tasks)
    {
        PackageDefinition = packageDefinition;
        Connectors = connectors;
        Entities = entities;
        Functions = functions;
        Tasks = tasks;
    }

    public static BdoExtensionAssemblyCache GetOrBuild(Assembly assembly, IBdoLog log = null)
    {
        if (assembly == null)
            return new BdoExtensionAssemblyCache(null, [], [], [], []);

        return Cache.GetOrAdd(assembly, asm => Build(asm, log));
    }

    public int RegisterInto(IBdoExtensionStore store, BdoExtensionKinds kind, string alias = null)
    {
        if (store == null) return -1;

        return kind switch
        {
            BdoExtensionKinds.Connector => AddAll(store, Connectors, alias),
            BdoExtensionKinds.Entity => AddAll(store, Entities, alias),
            BdoExtensionKinds.Function => AddAll(store, Functions, alias),
            BdoExtensionKinds.Task => AddAll(store, Tasks, alias),
            _ => -1
        };
    }

    private static int AddAll<T>(IBdoExtensionStore store, IReadOnlyList<T> items, string alias)
        where T : IBdoExtensionDefinition
    {
        if (items == null || items.Count == 0) return 0;

        bool hasCustomAlias = !string.IsNullOrEmpty(alias);

        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            if (hasCustomAlias && item.PackageDefinition != null
                && !string.Equals(item.PackageDefinition.Alias, alias, StringComparison.OrdinalIgnoreCase))
            {
                // Clone only when an caller-specific alias overrides the cached package alias
                var cloned = item.Clone<T>();
                if (cloned?.PackageDefinition != null)
                {
                    cloned.PackageDefinition.Alias = alias;
                    store.Add(cloned);
                    continue;
                }
            }

            store.Add(item);
        }

        return items.Count;
    }

    private static BdoExtensionAssemblyCache Build(Assembly assembly, IBdoLog log)
    {
        string[] resourceNames;
        try
        {
            resourceNames = assembly.GetManifestResourceNames();
        }
        catch
        {
            resourceNames = [];
        }

        var packageDefinition = BdoExtensionStoreLoader.ExtractPackageDefinition(assembly, null, resourceNames, log);

        // Skip dictionary resource lookups completely when the assembly has no embedded resources
        IBdoExtensionDictionary<IBdoConnectorDefinition> connectorDict = null;
        IBdoExtensionDictionary<IBdoEntityDefinition> entityDict = null;
        IBdoExtensionDictionary<IBdoFunctionDefinition> functionDict = null;
        IBdoExtensionDictionary<IBdoTaskDefinition> taskDict = null;

        if (resourceNames.Length > 0)
        {
            connectorDict = BdoExtensionStoreLoader.ExtractDictionaryFromAssembly<IBdoConnectorDefinition>(assembly, resourceNames, log);
            entityDict = BdoExtensionStoreLoader.ExtractDictionaryFromAssembly<IBdoEntityDefinition>(assembly, resourceNames, log);
            functionDict = BdoExtensionStoreLoader.ExtractDictionaryFromAssembly<IBdoFunctionDefinition>(assembly, resourceNames, log);
            taskDict = BdoExtensionStoreLoader.ExtractDictionaryFromAssembly<IBdoTaskDefinition>(assembly, resourceNames, log);
        }

        var connectors = new List<IBdoConnectorDefinition>();
        var entities = new List<IBdoEntityDefinition>();
        var functions = new List<IBdoFunctionDefinition>();
        var tasks = new List<IBdoTaskDefinition>();

        Type[] types;
        try
        {
            // GetTypes() avoids resolving TypeForwardedTo assemblies unlike GetExportedTypes()
            types = assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            types = ex.Types;
        }

        for (int i = 0; i < types.Length; i++)
        {
            var type = types[i];
            if (type == null || (!type.IsPublic && !type.IsNestedPublic))
                continue;

            bool isExtensionObject = false;

            if (!type.IsAbstract && !type.IsInterface)
            {
                if (typeof(IBdoConnector).IsAssignableFrom(type))
                {
                    isExtensionObject = true;
                    var def = BdoExtensionStoreLoader.BuildConnectorDefinition(type, packageDefinition, connectorDict);
                    if (def != null) connectors.Add(def);
                }

                if (typeof(IBdoEntity).IsAssignableFrom(type))
                {
                    isExtensionObject = true;
                    var def = BdoExtensionStoreLoader.BuildEntityDefinition(type, packageDefinition, entityDict);
                    if (def != null) entities.Add(def);
                }

                if (typeof(IBdoTask).IsAssignableFrom(type))
                {
                    isExtensionObject = true;
                    var def = BdoExtensionStoreLoader.BuildTaskDefinition(type, packageDefinition, taskDict);
                    if (def != null) tasks.Add(def);
                }
            }

            // Skip method scanning on standard extension classes unless they explicitly declare functions
            if (!isExtensionObject)
            {
                var typeFunctions = BdoExtensionStoreLoader.BuildFunctionDefinitions(type, packageDefinition, functionDict, log);
                if (typeFunctions.Count > 0)
                {
                    functions.AddRange(typeFunctions);
                }
            }
        }

        return new BdoExtensionAssemblyCache(
            packageDefinition,
            connectors,
            entities,
            functions,
            tasks);
    }
}