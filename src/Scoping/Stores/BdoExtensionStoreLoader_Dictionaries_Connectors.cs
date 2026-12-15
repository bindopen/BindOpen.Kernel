using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using BindOpen.Scoping.Connectors;
using BindOpen.Scoping.Entities;
using System;
using System.Reflection;

namespace BindOpen.Scoping.Stores;

/// <summary>
/// This partial class handles the discovery and registration of connector definitions from assemblies.
/// </summary>
internal partial class BdoExtensionStoreLoader : BdoObject, IBdoExtensionStoreLoader
{
    /// <summary>
    /// Builds a connector definition from the specified runtime type and optional XML dictionary metadata.
    /// </summary>
    internal static IBdoConnectorDefinition BuildConnectorDefinition(
        Type type,
        IBdoPackageDefinition packageDefinition,
        IBdoExtensionDictionary<IBdoConnectorDefinition> dictionary)
    {
        if (type == null || type.IsAbstract || type.IsInterface || !typeof(IBdoConnector).IsAssignableFrom(type))
            return null;

        var definition = new BdoConnectorDefinition(null, packageDefinition)
        {
            LibraryId = packageDefinition?.Identifier,
            RuntimeType = type
        };

        // Update metadata from class attributes (e.g., [BdoConnector])
        definition.UpdateFrom(type);

        // Build schema from property attributes without allocating attribute arrays
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        for (int i = 0; i < properties.Length; i++)
        {
            var prop = properties[i];
            if (Attribute.IsDefined(prop, typeof(BdoPropertyAttribute), inherit: true))
            {
                var schema = BdoData.NewSchema();
                schema.UpdateFrom<BdoPropertyAttribute>(prop);
                definition.AddItems(schema);
            }
        }

        // Merge with XML dictionary metadata if available
        if (dictionary != null && !string.IsNullOrEmpty(definition.Name))
        {
            var indexDefinition = dictionary.Get(definition.Name);
            if (indexDefinition != null)
            {
                definition.Update(indexDefinition);
            }
        }

        return definition;
    }
}