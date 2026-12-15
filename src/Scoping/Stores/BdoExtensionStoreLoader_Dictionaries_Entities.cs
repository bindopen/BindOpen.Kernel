using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using BindOpen.Scoping.Entities;
using System;
using System.Reflection;

namespace BindOpen.Scoping.Stores;

/// <summary>
/// This partial class provides methods to build and load entity definitions from assemblies.
/// </summary>
internal partial class BdoExtensionStoreLoader : BdoObject, IBdoExtensionStoreLoader
{
    /// <summary>
    /// Builds an entity definition from the specified runtime type and optional XML dictionary metadata.
    /// </summary>
    internal static IBdoEntityDefinition BuildEntityDefinition(
        Type type,
        IBdoPackageDefinition packageDefinition,
        IBdoExtensionDictionary<IBdoEntityDefinition> dictionary)
    {
        if (type == null || type.IsAbstract || type.IsInterface || !typeof(IBdoEntity).IsAssignableFrom(type))
            return null;

        var definition = new BdoEntityDefinition(null, packageDefinition)
        {
            LibraryId = packageDefinition?.Identifier,
            RuntimeType = type
        };

        // Extract metadata from class-level attributes
        definition.UpdateFrom(type);

        // Scan public instance properties for BindOpen schema attributes without allocating attribute arrays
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

        // Enrich the definition with indexed XML metadata if available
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