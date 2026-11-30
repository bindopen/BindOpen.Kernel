using BindOpen.Data.Assemblies;
using System;

namespace BindOpen.Data;

/// <summary>
/// Provides extension methods for adding assembly references to a collection.
/// </summary>
public static class BdoAssemblyReferenceExtensions
{
    /// <summary>
    /// Creates a assembly reference from the specified extension one.
    /// </summary>
    /// <param name="references">The reference set to consider.</param>
    /// <param name="name">The name to consider.</param>
    /// <param name="version">The version to consider.</param>
    /// <returns>Returns the itemized list of the specified library list.</returns>
    public static IBdoAssemblyReference AddAssembly(
        this IBdoAssemblyReferenceCollection references,
        string name,
        Version version = null)
    {
        var reference = BdoData.Assembly(name, version);
        references.Add(reference);
        return reference;
    }

    /// <summary>
    /// Creates an assembly reference of the specified type and adds it to the collection.
    /// </summary>
    /// <typeparam name="T">The type to consider.</typeparam>
    /// <param name="references">The reference collection to add to.</param>
    /// <returns>The created assembly reference.</returns>
    public static IBdoAssemblyReference AddAssembly<T>(this IBdoAssemblyReferenceCollection references)
    {
        var reference = BdoData.AssemblyFrom<T>();
        references.Add(reference);
        return reference;
    }

    /// <summary>
    /// Creates a assembly reference that represents all the references.
    /// </summary>
    /// <param name="references">The reference set to consider.</param>
    /// <returns>Returns a assembly reference that represents all the references.</returns>
    public static IBdoAssemblyReference AddAllAssemblies(this IBdoAssemblyReferenceCollection references)
    {
        var reference = BdoData.AssemblyAsAll();
        references.Add(reference);
        return reference;
    }
}