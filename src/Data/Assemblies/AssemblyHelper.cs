using BindOpen.Data.Helpers;
using BindOpen.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace BindOpen.Data.Assemblies;

/// <summary>
/// Provides helper methods for working with assembly references.
/// </summary>
public static class AssemblyHelper
{
    // Assemblies --------------------------------

    /// <summary>
    /// Gets the assembly matching the specified reference.
    /// </summary>
    /// <param name="appDomain">The application domain to search.</param>
    /// <param name="reference">The assembly reference to match.</param>
    /// <returns>The matching assembly, or null if not found.</returns>
    public static Assembly GetAssembly(
        this AppDomain appDomain,
        IBdoAssemblyReference reference)
    {
        if (appDomain == null) return null;

        Assembly assembly = null;

        if (reference.IsEmpty() == false)
        {
            assembly = Array.Find(appDomain.GetAssemblies(),
                q => BdoData.Assembly(q) == reference);
        }

        return assembly;
    }

    /// <summary>
    /// Gets the collection of the specified assembly references.
    /// If a reference matches all assemblies, all loaded assemblies are returned.
    /// </summary>
    /// <param name="appDomain">The application domain to consider.</param>
    /// <param name="references">The assembly references to consider.</param>
    /// <returns>The resolved collection of assembly references.</returns>
    public static IEnumerable<IBdoAssemblyReference> GetAssemblyReferences(
        this AppDomain appDomain,
        params IBdoAssemblyReference[] references)
    {
        if (references?.Any(q => q.BdoKeyEquals(StringHelper.__Star)) == true)
        {
            return appDomain.GetAssemblies().ToReferences();
        }

        return references;
    }

    /// <summary>
    /// Converts the specified assemblies to assembly references.
    /// </summary>
    /// <param name="assemblies">The assemblies to convert.</param>
    /// <returns>The corresponding collection of assembly references.</returns>
    public static IEnumerable<IBdoAssemblyReference> ToReferences(
        this Assembly[] assemblies)
    {
        return assemblies?.Select(q => BdoData.Assembly(q))
            .Cast<IBdoAssemblyReference>() ?? Enumerable.Empty<IBdoAssemblyReference>();
    }

    /// <summary>
    /// Converts the specified assembly names to assembly references.
    /// </summary>
    /// <param name="assemblies">The assembly names to convert.</param>
    /// <returns>The corresponding collection of assembly references.</returns>
    public static IEnumerable<IBdoAssemblyReference> ToReferences(
        this AssemblyName[] assemblies)
    {
        return assemblies?.Select(q => BdoData.Assembly(q.Name, q.Version))
            .Cast<IBdoAssemblyReference>() ?? Enumerable.Empty<IBdoAssemblyReference>();
    }

    // Create instance

    /// <summary>
    /// Creates a new instance of the specified type.
    /// </summary>
    /// <typeparam name="T">The type to create.</typeparam>
    /// <param name="log">Optional log used to track errors.</param>
    /// <returns>The created instance.</returns>
    public static T CreateInstance<T>(IBdoLog log = null)
        where T : class, new()
    {
        return CreateInstance(typeof(T), log) as T;
    }

    /// <summary>
    /// Creates a new instance of the specified type.
    /// </summary>
    /// <param name="type">The type to create.</param>
    /// <param name="log">Optional log used to track errors.</param>
    /// <returns>The created instance, or null if creation failed.</returns>
    public static object CreateInstance(
        this Type type,
        IBdoLog log = null)
    {
        if (type == null)
        {
            log?.AddEvent(BdoEventKinds.Error, "Unknown type");
            return null;
        }

        object obj = null;

        try
        {
            obj = Activator.CreateInstance(type);
        }
        catch (Exception ex)
        {
            log?.AddException(ex);
        }

        return obj;
    }

    /// <summary>
    /// Creates a new instance of the type identified by its fully qualified name.
    /// </summary>
    /// <param name="fullyQualifiedName">The fully qualified name of the type to create.</param>
    /// <param name="obj">The created instance, set to null if creation failed.</param>
    /// <param name="log">Optional log used to track errors.</param>
    public static void CreateInstance(
        string fullyQualifiedName,
        out object obj,
        IBdoLog log = null)
    {
        obj = null;

        try
        {
            Type type = Type.GetType(fullyQualifiedName);
            if (type == null)
            {
                log?.AddEvent(BdoEventKinds.Error, "Unknown type");
            }
            else
            {
                obj = type.CreateInstance();
            }
        }
        catch (Exception ex)
        {
            log?.AddException(ex);
        }
    }
}
