using BindOpen.Data;
using System;
using System.Reflection;

namespace BindOpen.Scoping.Connectors;

/// <summary>
/// This class provides extension methods for <see cref="IBdoConnectorDefinition"/>.
/// </summary>
public static partial class BdoConnectorDefinitionExtensions
{
    /// <summary>
    /// Updates this instance with the definition of the specified type.
    /// </summary>
    /// <param name="definition">The definition to update.</param>
    /// <param name="type">The type to consider.</param>
    public static void UpdateFrom(
        this IBdoConnectorDefinition definition,
        Type type)
    {
        if (definition == null || type == null)
            return;

        definition.Name ??= type.Name;
        definition.ClassReference = BdoData.Class(type);
        definition.RuntimeType = type;

        // Iterate over all [BdoConnector] attributes (AllowMultiple = true)
        foreach (var connectorAttribute in type.GetCustomAttributes<BdoConnectorAttribute>())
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
        this IBdoConnectorDefinition definition,
        IBdoConnectorDefinition refDef)
    {
        if (definition == null || refDef == null || ReferenceEquals(definition, refDef))
            return;

        // Cast to base interface to avoid infinite recursion on this extension method
        ((IBdoExtensionDefinition)definition).Update(refDef);
    }
}