using BindOpen.Data.Objects;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace BindOpen.Scoping.Application;

/// <summary>
/// This class provides thread-safe, reentrancy-protected routines to resolve assembly loading failures.
/// </summary>
/// <remarks>
/// It hooks into the <see cref="AppDomain.AssemblyResolve"/> event to locate missing assemblies
/// from already-loaded domain assemblies, requesting assembly folders, or custom probing paths.
/// </remarks>
public class AssemblyResolver : BdoObject
{
    // ------------------------------------------
    // VARIABLES
    // ------------------------------------------

    #region Variables

    [ThreadStatic]
    private static HashSet<string> _resolvingAssemblies;

    private static readonly ConcurrentDictionary<AppDomain, ResolveEventHandler> AttachedHandlers = new();

    #endregion

    // ------------------------------------------
    // STATIC METHODS
    // ------------------------------------------

    #region Static Methods

    /// <summary>
    /// Attaches the assembly resolving routine to the specified application domain
    /// with optional custom probing directories.
    /// </summary>
    /// <param name="appDomain">The application domain to monitor.</param>
    /// <param name="probingPaths">Optional custom directory paths to probe for missing assemblies.</param>
    /// <returns>Returns the attached <see cref="ResolveEventHandler"/>.</returns>
    public static ResolveEventHandler Resolve(
        AppDomain appDomain,
        params string[] probingPaths)
    {
        if (appDomain == null) return null;

        return AttachToDomain(appDomain, probingPaths);
    }

    /// <summary>
    /// Detaches the previously attached assembly resolving routine from the specified application domain.
    /// </summary>
    /// <param name="appDomain">The application domain to detach from.</param>
    /// <returns>True if a handler was detached; otherwise, False.</returns>
    public static bool Detach(AppDomain appDomain)
    {
        if (appDomain == null) return false;

        if (AttachedHandlers.TryRemove(appDomain, out var handler))
        {
            appDomain.AssemblyResolve -= handler;
            return true;
        }

        return false;
    }

    #endregion

    // ------------------------------------------
    // PRIVATE METHODS
    // ------------------------------------------

    #region Private Methods

    private static ResolveEventHandler AttachToDomain(
        AppDomain appDomain,
        string[] probingPaths)
    {
        return AttachedHandlers.GetOrAdd(appDomain, domain =>
        {
            var normalizedPaths = NormalizeProbingPaths(probingPaths);
            var handler = BuildResolveEventHandler(domain, normalizedPaths);
            domain.AssemblyResolve += handler;
            return handler;
        });
    }

    private static string[] NormalizeProbingPaths(string[] probingPaths)
    {
        if (probingPaths == null || probingPaths.Length == 0)
            return [];

        var list = new List<string>(probingPaths.Length);
        for (int i = 0; i < probingPaths.Length; i++)
        {
            var path = probingPaths[i];
            if (string.IsNullOrWhiteSpace(path))
                continue;

            try
            {
                var fullPath = Path.GetFullPath(path);
                if (Directory.Exists(fullPath))
                {
                    list.Add(fullPath);
                }
            }
            catch
            {
                // Ignore malformed probing paths
            }
        }

        return [.. list];
    }

    private static ResolveEventHandler BuildResolveEventHandler(
        AppDomain targetDomain,
        string[] probingPaths)
    {
        return (sender, args) =>
        {
            if (string.IsNullOrEmpty(args?.Name))
                return null;

            AssemblyName assemblyName;
            try
            {
                assemblyName = new AssemblyName(args.Name);
            }
            catch
            {
                return null;
            }

            string shortName = assemblyName.Name;
            if (string.IsNullOrEmpty(shortName)
                || shortName.EndsWith(".resources", StringComparison.OrdinalIgnoreCase)
                || shortName.EndsWith(".XmlSerializers", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            // Reentrancy guard to prevent infinite recursion if LoadFrom triggers AssemblyResolve
            _resolvingAssemblies ??= new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!_resolvingAssemblies.Add(shortName))
            {
                return null;
            }

            try
            {
                // 1. Check if an assembly with the same short name is already loaded in the domain
                var loadedAssemblies = targetDomain.GetAssemblies();
                for (int i = 0; i < loadedAssemblies.Length; i++)
                {
                    var loaded = loadedAssemblies[i];
                    if (string.Equals(loaded.GetName().Name, shortName, StringComparison.OrdinalIgnoreCase))
                    {
                        return loaded;
                    }
                }

                string dllFileName = shortName + ".dll";

                // 2. Probe the directory of the requesting assembly (common for plugin subfolders)
                var requestingLocation = GetSafeAssemblyDirectory(args.RequestingAssembly);
                if (!string.IsNullOrEmpty(requestingLocation))
                {
                    var candidate = Path.Combine(requestingLocation, dllFileName);
                    if (File.Exists(candidate))
                    {
                        return Assembly.LoadFrom(candidate);
                    }
                }

                // 3. Probe configured custom directories
                for (int i = 0; i < probingPaths.Length; i++)
                {
                    var candidate = Path.Combine(probingPaths[i], dllFileName);
                    if (File.Exists(candidate))
                    {
                        return Assembly.LoadFrom(candidate);
                    }
                }

                // 4. Probe application base directory
                var baseCandidate = Path.Combine(AppContext.BaseDirectory, dllFileName);
                if (File.Exists(baseCandidate))
                {
                    return Assembly.LoadFrom(baseCandidate);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AssemblyResolver Error for '{args.Name}': {ex}");
            }
            finally
            {
                _resolvingAssemblies.Remove(shortName);
            }

            return null;
        };
    }

    private static string GetSafeAssemblyDirectory(Assembly assembly)
    {
        if (assembly == null || assembly.IsDynamic)
            return null;

        try
        {
            var location = assembly.Location;
            return string.IsNullOrEmpty(location) ? null : Path.GetDirectoryName(location);
        }
        catch
        {
            return null;
        }
    }

    #endregion
}