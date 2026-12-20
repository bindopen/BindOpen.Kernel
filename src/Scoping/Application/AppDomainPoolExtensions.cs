using BindOpen.Data.Assemblies;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Reflection;

namespace BindOpen.Scoping.Application;

/// <summary>
/// This static class provides extension methods for <see cref="AppDomain"/> 
/// to handle assembly discovery and loading.
/// </summary>
public static class AppDomainPoolExtensions
{
    private static readonly StringComparison PathComparison = OperatingSystem.IsWindows()
        ? StringComparison.OrdinalIgnoreCase
        : StringComparison.Ordinal;

    private static readonly StringComparer PathComparer = OperatingSystem.IsWindows()
        ? StringComparer.OrdinalIgnoreCase
        : StringComparer.Ordinal;

    private static readonly ConcurrentDictionary<AppDomain, ConcurrentDictionary<string, Assembly>> LoadedFileAssembliesCache = new();

    /// <summary>
    /// Loads or retrieves an assembly from the specified file path.
    /// </summary>
    /// <param name="appDomain">The application domain to use for loading.</param>
    /// <param name="filePath">The path to the assembly file.</param>
    /// <param name="log">The log to populate with loading events.</param>
    /// <returns>Returns the loaded <see cref="Assembly"/>; otherwise, null.</returns>
    public static Assembly LoadAssemblyFromFile(
        this AppDomain appDomain,
        string filePath,
        IBdoLog log = null)
    {
        if (appDomain == null || string.IsNullOrWhiteSpace(filePath))
        {
            return null;
        }

        string fullTargetPath;
        try
        {
            fullTargetPath = Path.GetFullPath(filePath);
        }
        catch (Exception ex)
        {
            log?.AddEvent(BdoEventKinds.Exception,
                $"Invalid assembly file path '{filePath}'",
                ex.ToString());
            return null;
        }

        if (!File.Exists(fullTargetPath))
        {
            return null;
        }

        var domainCache = LoadedFileAssembliesCache.GetOrAdd(
            appDomain,
            static _ => new ConcurrentDictionary<string, Assembly>(PathComparer));

        if (domainCache.TryGetValue(fullTargetPath, out var cachedAssembly))
        {
            return cachedAssembly;
        }

        Assembly assembly = null;

        // 1. Check if the assembly is already loaded in the AppDomain
        var loadedAssemblies = appDomain.GetAssemblies();
        for (int i = 0; i < loadedAssemblies.Length; i++)
        {
            var currentAssembly = loadedAssemblies[i];
            if (currentAssembly.IsDynamic)
                continue;

            string location;
            try
            {
                location = currentAssembly.Location;
            }
            catch
            {
                continue;
            }

            if (!string.IsNullOrEmpty(location)
                && string.Equals(Path.GetFullPath(location), fullTargetPath, PathComparison))
            {
                assembly = currentAssembly;
                break;
            }
        }

        // 2. If not found, attempt to load it from the file system
        if (assembly == null)
        {
            try
            {
                assembly = Assembly.LoadFrom(fullTargetPath);
            }
            catch (Exception ex)
            {
                log?.AddEvent(BdoEventKinds.Exception,
                    $"Error while attempting to load assembly from file '{fullTargetPath}'",
                    ex.ToString());
            }
        }

        if (assembly != null)
        {
            domainCache.TryAdd(fullTargetPath, assembly);
        }

        return assembly;
    }

    /// <summary>
    /// Loads or retrieves an assembly based on a BindOpen assembly reference.
    /// </summary>
    /// <param name="appDomain">The application domain to use for loading.</param>
    /// <param name="reference">The assembly reference containing name and version.</param>
    /// <param name="log">The log to populate with loading events.</param>
    /// <returns>Returns the loaded <see cref="Assembly"/>; otherwise, null.</returns>
    public static Assembly LoadAssembly(
        this AppDomain appDomain,
        IBdoAssemblyReference reference,
        IBdoLog log = null)
    {
        if (appDomain == null) return null;

        if (reference?.IsEmpty() != false)
        {
            log?.AddEvent(BdoEventKinds.Warning, "Assembly reference is missing or empty.");
            return null;
        }

        // 1. Attempt to retrieve from already loaded assemblies
        Assembly assembly = appDomain.GetAssembly(reference);

        // 2. If not found, attempt a standard assembly load
        if (assembly == null)
        {
            try
            {
                var assemblyName = new AssemblyName
                {
                    Name = reference.AssemblyName,
                    Version = reference.AssemblyVersion
                };
                assembly = Assembly.Load(assemblyName);
            }
            catch (FileNotFoundException)
            {
                log?.AddEvent(BdoEventKinds.Error, $"Could not find the assembly '{reference}'");
            }
            catch (Exception ex)
            {
                log?.AddEvent(BdoEventKinds.Exception,
                    $"Error while attempting to load assembly '{reference}'",
                    ex.ToString());
            }
        }

        return assembly;
    }
}