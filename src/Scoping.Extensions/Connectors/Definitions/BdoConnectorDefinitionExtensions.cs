using BindOpen.Data;
using BindOpen.Scoping.Connectors;
using System;
using System.Reflection;

namespace BindOpen.Scoping;

/// <summary>
/// This class represents a connection service.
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
        if (definition != null && type != null)
        {
            definition.Name = type.Name;
            definition.ClassReference = BdoData.Class(type);
            definition.RuntimeType = type;

            // we update definition from connector attribute

            foreach (var attribute in type.GetCustomAttributes(typeof(BdoConnectorAttribute)))
            {
                var connectorAttribute = attribute as BdoConnectorAttribute;
                definition.UpdateFrom(connectorAttribute);
            }
        }
    }

    /// <summary>
    /// Updates this instance with the specified attribute information.
    /// </summary>
    /// <param name="definition">The definition to consider.</param>
    /// <param name="attribute">The attribute to consider.</param>
    public static void Update(
        this IBdoConnectorDefinition definition,
        IBdoConnectorDefinition refDef)
    {
        if (definition != null && refDef != null)
        {
            definition.Update(refDef);
        }
    }
}
