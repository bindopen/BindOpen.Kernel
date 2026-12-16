using BindOpen.Data;
using BindOpen.Data.Assemblies;
using BindOpen.Data.Fluent;
using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using BindOpen.Data.Stores;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using BindOpen.Scoping.Application;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace BindOpen.Scoping.Stores;

/// <summary>
/// This class represents a specialized loader for the BindOpen extension store.
/// </summary>
/// <remarks>
/// It registers pre-built definitions, inspects explicit runtime types, and scans assemblies
/// using a single-pass reflection cache to minimize overhead.
/// </remarks>
internal partial class BdoExtensionStoreLoader(
    AppDomain appDomain,
    IBdoExtensionStore store,
    IExtensionLoadOptions loadOptions) : BdoObject, IBdoExtensionStoreLoader
{
    private readonly AppDomain _appDomain = appDomain ?? AppDomain.CurrentDomain;
    private readonly IBdoExtensionStore _store = store;
    private readonly IExtensionLoadOptions _loadOptions = loadOptions ?? new ExtensionLoadOptions();
    private readonly bool _ownsLoadOptions = loadOptions == null;

    // ------------------------------------------
    // PUBLIC METHODS
    // ------------------------------------------

    /// <summary>
    /// Loads all configured extensions into the store.
    /// </summary>
    /// <param name="log">The log to populate with the loading report.</param>
    /// <returns>Returns True if all extensions were loaded successfully; otherwise, False.</returns>
    public bool LoadAll(IBdoLog log = null)
    {
        if (_store == null) return false;

        var childLog = log?.NewLog();
        bool loaded = true;

        var kindsToLoad = GetEffectiveExtensionKinds();

        // 1. Register pre-built definitions directly (zero reflection)
        if (_loadOptions is ExtensionLoadOptions extOptions)
        {
            if (extOptions.Definitions?.Count > 0)
            {
                for (int i = 0; i < extOptions.Definitions.Count; i++)
                {
                    var def = extOptions.Definitions[i];
                    if (def != null && ShouldLoadKind(def.GetExtensionKind(), kindsToLoad))
                    {
                        _store.Add(def);
                    }
                }
            }

            // 2. Inspect explicit runtime types without scanning their entire assemblies
            if (extOptions.Types?.Count > 0)
            {
                loaded &= LoadExplicitTypes(extOptions.Types, kindsToLoad, childLog);
            }
        }

        // 3. Scan configured assembly references (only if References were provided)
        if (_loadOptions.References?.Count > 0)
        {
            _loadOptions.Sources ??= [];
            if (_loadOptions.Sources.Count == 0)
            {
                _loadOptions.AddSource(DatasourceKind.Memory);
            }

            var resolvedReferences = _appDomain.GetAssemblyReferences(_loadOptions.References.ToArray());
            if (resolvedReferences != null)
            {
                var loadedAssemblyKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (var reference in resolvedReferences)
                {
                    if (reference == null) continue;

                    var refLog = childLog?.NewLog();
                    loaded &= LoadFromReference(reference, kindsToLoad, loadedAssemblyKeys, refLog);

                    string assemblyName = reference.AssemblyName ?? "?";
                    if (refLog?.HasEvent(BdoEventKinds.Error, BdoEventKinds.Exception) == true)
                    {
                        log?.AddChild(refLog, title: $"Issues encountered while loading extension '{assemblyName}'");
                    }
                    else
                    {
                        log?.AddEvent(BdoEventKinds.Message, $"Extension '{assemblyName}' loaded successfully.");
                    }
                }
            }
        }

        return loaded;
    }

    // ------------------------------------------
    // PRIVATE METHODS
    // ------------------------------------------

    private BdoExtensionKinds[] GetEffectiveExtensionKinds()
    {
        if (_loadOptions.ExtensionKinds?.Count > 0)
        {
            return [.. _loadOptions.ExtensionKinds];
        }

        return
        [
            BdoExtensionKinds.Connector,
            BdoExtensionKinds.Entity,
            BdoExtensionKinds.Function,
            BdoExtensionKinds.Task
        ];
    }

    private static bool ShouldLoadKind(BdoExtensionKinds kind, BdoExtensionKinds[] allowedKinds)
    {
        if (kind == BdoExtensionKinds.None || allowedKinds == null || allowedKinds.Length == 0)
            return false;

        for (int i = 0; i < allowedKinds.Length; i++)
        {
            if (allowedKinds[i] == BdoExtensionKinds.Any || allowedKinds[i] == kind)
                return true;
        }

        return false;
    }

    /// <summary>
    /// Loads definitions directly from explicit runtime types without scanning their enclosing assemblies.
    /// </summary>
    private bool LoadExplicitTypes(
        IList<Type> types,
        BdoExtensionKinds[] kindsToLoad,
        IBdoLog log = null)
    {
        bool success = true;
        var packageCache = new Dictionary<Assembly, IBdoPackageDefinition>();

        for (int i = 0; i < types.Count; i++)
        {
            var type = types[i];
            if (type == null) continue;

            try
            {
                var assembly = type.Assembly;
                if (!packageCache.TryGetValue(assembly, out var packageDefinition))
                {
                    packageDefinition = BdoExtensionAssemblyCache.GetOrBuild(assembly, log).PackageDefinition;
                    packageCache[assembly] = packageDefinition;
                }

                RegisterTypeDefinitions(type, packageDefinition, kindsToLoad, log);
            }
            catch (Exception ex)
            {
                log?.AddException(ex);
                success = false;
            }
        }

        return success;
    }

    /// <summary>
    /// Loads extensions from a specific assembly reference and its dependencies using the single-pass assembly cache.
    /// </summary>
    private bool LoadFromReference(
        IBdoAssemblyReference reference,
        BdoExtensionKinds[] kindsToLoad,
        HashSet<string> loadedAssemblyKeys,
        IBdoLog log = null)
    {
        if (reference == null || _loadOptions?.Sources == null) return false;

        string referenceKey = reference.Key();
        if (!string.IsNullOrEmpty(referenceKey) && !loadedAssemblyKeys.Add(referenceKey))
            return true;

        bool loaded = true;
        IBdoLog packageLog = log?.NewLog().WithTitle($"Processing package '{reference.AssemblyName}'");

        try
        {
            Assembly assembly = ResolveAssemblyFromSources(reference, packageLog);
            if (assembly == null)
            {
                log?.AddChild(packageLog);
                return false;
            }

            // Single-pass extraction + caching per Assembly
            var catalog = BdoExtensionAssemblyCache.GetOrBuild(assembly, log);
            var packageDefinition = catalog.PackageDefinition;
            if (packageDefinition != null && !string.IsNullOrEmpty(reference.Alias))
            {
                packageDefinition.Alias = reference.Alias;
            }

            // Recursive loading of dependencies ("Using" references)
            if (packageDefinition?.UsingAssemblyReferences?.Count > 0)
            {
                for (int i = 0; i < packageDefinition.UsingAssemblyReferences.Count; i++)
                {
                    loaded &= LoadFromReference(
                        packageDefinition.UsingAssemblyReferences[i],
                        kindsToLoad,
                        loadedAssemblyKeys,
                        log);
                }
            }

            // Register cached definitions matching requested kinds into the target store
            for (int i = 0; i < kindsToLoad.Length; i++)
            {
                var kind = kindsToLoad[i];
                int itemCount = catalog.RegisterInto(_store, kind, reference.Alias);

                if (itemCount > 0)
                {
                    log?.AddEvent(BdoEventKinds.Message, $"Dictionary '{kind}' loaded with {itemCount} items.");
                }
            }
        }
        catch (Exception ex)
        {
            log?.AddException(ex);
            loaded = false;
        }

        return loaded;
    }

    private Assembly ResolveAssemblyFromSources(IBdoAssemblyReference reference, IBdoLog packageLog)
    {
        Assembly assembly = null;

        for (int i = 0; i < _loadOptions.Sources.Count; i++)
        {
            var source = _loadOptions.Sources[i];
            IBdoLog sourceLog = packageLog?.InsertChild(BdoEventKinds.Message, title: $"Probing source: {source.Kind}");

            switch (source.Kind)
            {
                case DatasourceKind.Memory:
                    assembly = _appDomain.LoadAssembly(reference, sourceLog);
                    break;

                case DatasourceKind.Repository:
                    string fileName = string.IsNullOrEmpty(reference.AssemblyFileName)
                        ? reference.AssemblyName + ".dll"
                        : reference.AssemblyFileName;

                    string filePath = Path.Combine(source.Uri.ToPath(), fileName);

                    if (File.Exists(filePath))
                    {
                        assembly = _appDomain.LoadAssemblyFromFile(filePath, sourceLog);
                    }
                    else
                    {
                        sourceLog?.AddEvent(BdoEventKinds.Error, $"File not found: {filePath}");
                    }
                    break;
            }

            if (assembly != null) break;
        }

        return assembly;
    }

    // ------------------------------------------
    // DISPOSAL
    // ------------------------------------------

    #region IDisposable Implementation

    private bool _isDisposed;

    protected override void Dispose(bool isDisposing)
    {
        if (_isDisposed) return;
        _isDisposed = true;

        if (isDisposing && _ownsLoadOptions)
        {
            _loadOptions?.Dispose();
        }

        base.Dispose(isDisposing);
    }

    #endregion
}