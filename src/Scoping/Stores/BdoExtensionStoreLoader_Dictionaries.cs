using BindOpen.Data;
using BindOpen.Data.Objects;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using BindOpen.Scoping.Connectors;
using BindOpen.Scoping.Entities;
using BindOpen.Scoping.Functions;
using BindOpen.Scoping.Tasks;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Reflection;
using System.Xml.Serialization;

namespace BindOpen.Scoping.Stores;

/// <summary>
/// This partial class handles the extraction and loading of extension dictionaries from assemblies
/// and explicit runtime types.
/// </summary>
internal partial class BdoExtensionStoreLoader : BdoObject, IBdoExtensionStoreLoader
{
    private static readonly ConcurrentDictionary<Type, XmlSerializer> SerializerCache = new();

    // ------------------------------------------
    // PRIVATE METHODS
    // ------------------------------------------

    #region Private Methods

    /// <summary>
    /// Loads the extension dictionary of the specified kind from the given assembly
    /// using the single-pass assembly cache.
    /// </summary>
    private int LoadDictionary(
        Assembly assembly,
        BdoExtensionKinds kind,
        IBdoPackageDefinition packageDefinition = null,
        IBdoLog log = null)
    {
        if (assembly == null) return -1;

        var catalog = BdoExtensionAssemblyCache.GetOrBuild(assembly, log);
        return catalog.RegisterInto(_store, kind, packageDefinition?.Alias);
    }

    /// <summary>
    /// Inspects a single runtime type and registers matching extension definitions into the store
    /// without scanning its enclosing assembly.
    /// </summary>
    private void RegisterTypeDefinitions(
        Type type,
        IBdoPackageDefinition packageDefinition,
        BdoExtensionKinds[] kindsToLoad,
        IBdoLog log = null)
    {
        if (type == null || _store == null) return;

        if (!type.IsAbstract && !type.IsInterface)
        {
            if (ShouldLoadKind(BdoExtensionKinds.Connector, kindsToLoad)
                && typeof(IBdoConnector).IsAssignableFrom(type))
            {
                var def = BuildConnectorDefinition(type, packageDefinition, dictionary: null);
                if (def != null) _store.Add(def);
            }

            if (ShouldLoadKind(BdoExtensionKinds.Entity, kindsToLoad)
                && typeof(IBdoEntity).IsAssignableFrom(type))
            {
                var def = BuildEntityDefinition(type, packageDefinition, dictionary: null);
                if (def != null) _store.Add(def);
            }

            if (ShouldLoadKind(BdoExtensionKinds.Task, kindsToLoad)
                && typeof(IBdoTask).IsAssignableFrom(type))
            {
                var def = BuildTaskDefinition(type, packageDefinition, dictionary: null);
                if (def != null) _store.Add(def);
            }
        }

        if (ShouldLoadKind(BdoExtensionKinds.Function, kindsToLoad))
        {
            var funcDefs = BuildFunctionDefinitions(type, packageDefinition, dictionary: null, log);
            for (int i = 0; i < funcDefs.Count; i++)
            {
                _store.Add(funcDefs[i]);
            }
        }
    }

    /// <summary>
    /// Extracts a dictionary of the specified type from an assembly's manifest resources
    /// using cached <see cref="XmlSerializer"/> instances.
    /// </summary>
    internal static IBdoExtensionDictionary<T> ExtractDictionaryFromAssembly<T>(
        Assembly assembly,
        string[] manifestResourceNames = null,
        IBdoLog log = null) where T : IBdoExtensionDefinition
    {
        if (assembly == null) return default;

        string resourceFileName = GetDictionaryResourceName<T>();
        if (string.IsNullOrEmpty(resourceFileName)) return default;

        manifestResourceNames ??= assembly.GetManifestResourceNames();

        string resourceFullName = Array.Find(
            manifestResourceNames,
            p => p.EndsWith(resourceFileName, StringComparison.OrdinalIgnoreCase));

        if (resourceFullName == null)
        {
            return default;
        }

        try
        {
            using Stream stream = assembly.GetManifestResourceStream(resourceFullName);
            if (stream == null)
            {
                log?.AddEvent(BdoEventKinds.Error, $"Could not open the resource stream '{resourceFullName}'.");
                return default;
            }

            Type type = GetDictionaryType<T>();
            if (type != null)
            {
                var serializer = SerializerCache.GetOrAdd(type, static t => new XmlSerializer(t));
                return (BdoExtensionDictionary<T>)serializer.Deserialize(stream);
            }
        }
        catch (Exception ex)
        {
            log?.AddException(ex);
        }

        return default;
    }

    /// <summary>
    /// Gets the standard resource name for the specified extension definition kind.
    /// </summary>
    private static string GetDictionaryResourceName<T>() where T : IBdoExtensionDefinition
    {
        BdoExtensionKinds itemKind = typeof(T).GetExtensionKind();

        return itemKind switch
        {
            BdoExtensionKinds.Connector => "BindOpen.Connectors",
            BdoExtensionKinds.Entity => "BindOpen.Entities",
            BdoExtensionKinds.Function => "BindOpen.Functions",
            BdoExtensionKinds.Task => "BindOpen.Tasks",
            _ => null
        };
    }

    /// <summary>
    /// Gets the concrete dictionary type associated with the extension definition kind.
    /// </summary>
    private static Type GetDictionaryType<T>() where T : IBdoExtensionDefinition
    {
        BdoExtensionKinds itemKind = typeof(T).GetExtensionKind();

        return itemKind switch
        {
            BdoExtensionKinds.Connector => typeof(BdoConnectorDictionary),
            BdoExtensionKinds.Entity => typeof(BdoEntityDictionary),
            BdoExtensionKinds.Function => typeof(BdoFunctionDictionary),
            BdoExtensionKinds.Task => typeof(BdoTaskDictionary),
            _ => null
        };
    }

    #endregion
}