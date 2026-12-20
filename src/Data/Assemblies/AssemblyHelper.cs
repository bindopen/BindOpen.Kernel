using BindOpen.Data.Helpers;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace BindOpen.Data.Assemblies;

/// <summary>
/// Provides helper methods for working with assembly references and fast cached type instantiation.
/// </summary>
public static class AssemblyHelper
{
    private static readonly ConditionalWeakTable<Type, Func<object>> FactoryCache = new();
    private static readonly ConcurrentDictionary<string, Type> TypeNameCache = new(StringComparer.Ordinal);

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
        if (appDomain == null || reference.IsEmpty() != false)
            return null;

        var assemblies = appDomain.GetAssemblies();
        for (int i = 0; i < assemblies.Length; i++)
        {
            var assembly = assemblies[i];
            if (BdoData.Assembly(assembly) == reference)
            {
                return assembly;
            }
        }

        return null;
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
        if (appDomain != null && references?.Any(q => q.BdoKeyEquals(StringTokens.__Star)) == true)
        {
            return appDomain.GetAssemblies().ToReferences();
        }

        return references;
    }

    /// <summary>
    /// Converts the specified assemblies to assembly references without LINQ iterator allocations.
    /// </summary>
    /// <param name="assemblies">The assemblies to convert.</param>
    /// <returns>The corresponding collection of assembly references.</returns>
    public static IEnumerable<IBdoAssemblyReference> ToReferences(
        this Assembly[] assemblies)
    {
        if (assemblies == null || assemblies.Length == 0)
            return [];

        var references = new IBdoAssemblyReference[assemblies.Length];
        for (int i = 0; i < assemblies.Length; i++)
        {
            references[i] = BdoData.Assembly(assemblies[i]);
        }

        return references;
    }

    /// <summary>
    /// Converts the specified assembly names to assembly references without LINQ iterator allocations.
    /// </summary>
    /// <param name="assemblies">The assembly names to convert.</param>
    /// <returns>The corresponding collection of assembly references.</returns>
    public static IEnumerable<IBdoAssemblyReference> ToReferences(
        this AssemblyName[] assemblies)
    {
        if (assemblies == null || assemblies.Length == 0)
            return [];

        var references = new IBdoAssemblyReference[assemblies.Length];
        for (int i = 0; i < assemblies.Length; i++)
        {
            var asmName = assemblies[i];
            references[i] = BdoData.Assembly(asmName.Name, asmName.Version);
        }

        return references;
    }

    // Create instance --------------------------------

    /// <summary>
    /// Creates a new instance of the specified type using a cached compiled constructor.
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
    /// Creates a new instance of the specified type using a cached compiled parameterless constructor
    /// instead of <see cref="Activator.CreateInstance(Type)"/>.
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

        try
        {
            var factory = FactoryCache.GetValue(type, static t => CompileFactory(t));
            return factory();
        }
        catch (Exception ex)
        {
            log?.AddException(ex);
            return null;
        }
    }

    /// <summary>
    /// Creates a new instance of the type identified by its fully qualified name,
    /// caching both the resolved <see cref="Type"/> and its compiled constructor.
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

        if (string.IsNullOrWhiteSpace(fullyQualifiedName))
        {
            log?.AddEvent(BdoEventKinds.Error, "Unknown type");
            return;
        }

        try
        {
            var type = TypeNameCache.GetOrAdd(fullyQualifiedName, static name => Type.GetType(name));
            if (type == null)
            {
                TypeNameCache.TryRemove(fullyQualifiedName, out _);
                log?.AddEvent(BdoEventKinds.Error, $"Unknown type '{fullyQualifiedName}'");
                return;
            }

            obj = type.CreateInstance(log);
        }
        catch (Exception ex)
        {
            log?.AddException(ex);
        }
    }

    private static Func<object> CompileFactory(Type type)
    {
        if (type.IsAbstract || type.IsInterface || type.ContainsGenericParameters)
        {
            throw new InvalidOperationException(
                $"Cannot instantiate type '{type.FullName}' because it is abstract, an interface, or an open generic type.");
        }

        if (type.IsValueType)
        {
            var defaultExpr = Expression.Convert(Expression.Default(type), typeof(object));
            return Expression.Lambda<Func<object>>(defaultExpr).Compile();
        }

        var ctor = type.GetConstructor(
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            binder: null,
            types: Type.EmptyTypes,
            modifiers: null);

        if (ctor == null)
        {
            throw new MissingMethodException(
                $"Type '{type.FullName}' must expose a parameterless constructor.");
        }

        var newExpr = Expression.New(ctor);
        var castExpr = Expression.Convert(newExpr, typeof(object));

        return Expression.Lambda<Func<object>>(castExpr).Compile();
    }
}