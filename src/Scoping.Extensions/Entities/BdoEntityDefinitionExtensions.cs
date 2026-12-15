using BindOpen.Data;
using BindOpen.Scoping.Connectors;
using System;
using System.Reflection;

namespace BindOpen.Scoping.Entities;

/// <summary>
/// This class provides extension methods for <see cref="IBdoEntityDefinition"/>.
/// </summary>
public static partial class BdoEntityDefinitionExtensions
{
    /// <summary>
    /// Updates this instance with the definition of the specified type.
    /// </summary>
    /// <param name="definition">The definition to update.</param>
    /// <param name="type">The type to consider.</param>
    public static void UpdateFrom(
        this IBdoEntityDefinition definition,
        Type type)
    {
        if (definition == null || type == null)
            return;

        definition.Name ??= type.Name;
        definition.ClassReference = BdoData.Class(type);
        definition.RuntimeType = type;

        // Iterate over all [BdoEntity] attributes (AllowMultiple = true)
        foreach (var connectorAttribute in type.GetCustomAttributes<BdoEntityAttribute>())
        {
            definition.UpdateFrom(connectorAttribute);
        }
    }

    /// <summary>
    /// Updates this instance with metadata from the specified reference definition.
    /// </summary>
    /// <param name="definition">The definition to update.</param>
    /// <param name="refDef">The reference definition to copy metadata from.</param>
    /// <returns>Returns the updated definition instance.</returns>
    public static T Update<T>(
        this T definition,
        IBdoEntityDefinition refDef)
        where T : IBdoEntityDefinition
    {
        if (definition == null || refDef == null || ReferenceEquals(definition, refDef))
            return definition;

        // Cast to base interface to avoid infinite recursion on this generic extension method
        ((IBdoExtensionDefinition)definition).Update(refDef);

        return definition;
    }
}