using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using BindOpen.Scoping.Tasks;
using System;
using System.Reflection;

namespace BindOpen.Scoping.Stores;

/// <summary>
/// This partial class provides methods to build and load task definitions from assemblies.
/// </summary>
internal partial class BdoExtensionStoreLoader : BdoObject, IBdoExtensionStoreLoader
{
    /// <summary>
    /// Builds a task definition from the specified runtime type and optional XML dictionary metadata.
    /// </summary>
    internal static IBdoTaskDefinition BuildTaskDefinition(
        Type type,
        IBdoPackageDefinition packageDefinition,
        IBdoExtensionDictionary<IBdoTaskDefinition> dictionary)
    {
        if (type == null || type.IsAbstract || type.IsInterface || !typeof(IBdoTask).IsAssignableFrom(type))
            return null;

        var definition = new BdoTaskDefinition(null, packageDefinition)
        {
            LibraryId = packageDefinition?.Identifier,
            RuntimeType = type
        };

        // Update metadata from class attributes (e.g., [BdoTask])
        definition.UpdateFrom(type);

        // Scan public instance properties for BindOpen attributes without allocating attribute arrays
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

            if (Attribute.IsDefined(prop, typeof(BdoInputAttribute), inherit: true))
            {
                var schema = BdoData.NewSchema();
                schema.UpdateFrom<BdoInputAttribute>(prop);
                definition.AddItems(schema);
            }

            if (Attribute.IsDefined(prop, typeof(BdoOutputAttribute), inherit: true))
            {
                definition.Outputs ??= BdoData.NewSchemaSet();
                var schema = BdoData.NewSchema();
                schema.UpdateFrom<BdoOutputAttribute>(prop);
                definition.Outputs.AddItems(schema);
            }
        }

        // Enrich with XML indexed metadata if available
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