using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Scoping.Entities;
using System;
using System.Reflection;

namespace BindOpen.Scoping.Tasks;

/// <summary>
/// This class provides extension methods for <see cref="IBdoTaskDefinition"/>.
/// </summary>
public static partial class BdoTaskDefinitionExtensions
{
    /// <summary>
    /// Updates this instance with the definition of the specified type.
    /// </summary>
    /// <param name="definition">The definition to update.</param>
    /// <param name="type">The type to consider.</param>
    public static void UpdateFrom(
        this IBdoTaskDefinition definition,
        Type type)
    {
        if (definition == null || type == null)
            return;

        definition.Name ??= type.Name;
        definition.ClassReference = BdoData.Class(type);
        definition.RuntimeType = type;

        // Iterate over all [BdoTask] attributes (AllowMultiple = true)
        foreach (var connectorAttribute in type.GetCustomAttributes<BdoTaskAttribute>())
        {
            definition.UpdateFrom(connectorAttribute);
        }
    }

    /// <summary>
    /// Updates this instance with metadata from the specified reference definition.
    /// </summary>
    /// <param name="definition">The definition to update.</param>
    /// <param name="refDef">The reference definition to copy metadata from.</param>
    public static void Update(
        this IBdoTaskDefinition definition,
        IBdoTaskDefinition refDef)
    {
        if (definition == null || refDef == null || ReferenceEquals(definition, refDef))
            return;

        // Cast to base interface to avoid infinite recursion on this extension method
        ((IBdoExtensionDefinition)definition).Update(refDef);

        if (refDef.Outputs != null)
        {
            definition.Outputs?.Update(refDef.Outputs);
        }
    }
}