using BindOpen.Data;
using BindOpen.Data.Assemblies;
using BindOpen.Data.Fluent;

namespace BindOpen.Scoping;

/// <summary>
/// This class represents a data element set.
/// </summary>
public static partial class ExtensionLoadOptionsExtensions
{
    /// <summary>
    /// Adds one or more assembly references to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the extension load options.</typeparam>
    /// <param name="obj">The extension load options to update.</param>
    /// <param name="references">The assembly references to add.</param>
    /// <returns>Returns the updated extension load options.</returns>
    public static T AddAssemblies<T>(
        this T obj,
        params IBdoAssemblyReference[] references)
        where T : IExtensionLoadOptions
    {
        if (obj != null)
        {
            obj.References ??= [];
            foreach (var reference in references)
            {
                obj.References.Add(reference);
            }
        }
        return obj;
    }

    /// <summary>
    /// Adds a reference to the assembly that contains the specified type.
    /// </summary>
    /// <typeparam name="Q">The type used to resolve the target assembly.</typeparam>
    /// <param name="options">The extension load options to update.</param>
    /// <param name="referenceAlias">The alias to assign to the new reference.</param>
    /// <returns>Returns the updated extension load options.</returns>
    public static IExtensionLoadOptions AddAssemblyFrom<Q>(
        this IExtensionLoadOptions options,
        string referenceAlias = null)
    {
        var reference = BdoData.AssemblyFrom<Q>().WithAlias(referenceAlias);
        return options.AddAssemblies(reference);
    }

    /// <summary>
    /// Adds a reference to all the currently loaded assemblies.
    /// </summary>
    /// <typeparam name="T">The type of the extension load options.</typeparam>
    /// <param name="obj">The extension load options to update.</param>
    /// <returns>Returns the updated extension load options.</returns>
    public static T AddAllAssemblies<T>(
        this T obj)
        where T : IExtensionLoadOptions
    {
        var reference = BdoData.AssemblyAsAll();
        return obj.AddAssemblies(reference);
    }

    /// <summary>
    /// Adds a reference to the type of the specified class.
    /// </summary>
    /// <typeparam name="Q">The type of the class to reference.</typeparam>
    /// <param name="options">The extension load options to update.</param>
    /// <param name="referenceAlias">The alias to assign to the new reference.</param>
    /// <returns>Returns the updated extension load options.</returns>
    public static IExtensionLoadOptions AddClassFrom<Q>(
        this IExtensionLoadOptions options,
        string referenceAlias)
    {
        var reference = BdoData.Class<Q>().WithAlias(referenceAlias);
        return options.AddAssemblies(reference);
    }
}
