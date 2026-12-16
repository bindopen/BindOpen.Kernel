using BindOpen.Data.Assemblies;
using BindOpen.Data.Meta;
using BindOpen.Data.Meta.Reflection;
using System;

namespace BindOpen.Data.Schema;

/// <summary>
/// This class represents a data element set.
/// </summary>
public static partial class BdoSchemaExtensions
{
    // Specification

    /// <summary>
    /// Creates a schema specification of the specified type.
    /// </summary>
    public static T ToSpec<T>(
        this Type type,
        string name = null,
        bool onlyMetaAttributes = true)
        where T : IBdoSchema, new()
    {
        var obj = AssemblyHelper.CreateInstance(type);

        var schema = obj.ToMeta(name, onlyMetaAttributes).ToSpec<T>(name, onlyMetaAttributes);

        return schema;
    }

    /// <summary>
    /// Creates a schema specification of the specified type.
    /// </summary>
    public static IBdoSchema ToSpec(
        this Type type,
        string name = null,
        bool onlyMetaAttributes = true)
        => type.ToSpec<BdoSchema>(name, onlyMetaAttributes);

    /// <summary>
    /// Converts the meta data to a BDO schema specification.
    /// </summary>
    /// <param name="meta">The meta data to convert.</param>
    /// <param name="name">The name of the schema.</param>
    /// <param name="onlyMetaAttributes">Indicates whether to include only meta attributes.</param>
    /// <returns>The schema specification.</returns>
    public static IBdoSchema ToSpec(
        this IBdoMetaData meta,
        string name = null,
        bool onlyMetaAttributes = true)
        => ToSpec<BdoSchema>(meta, name, onlyMetaAttributes);

    /// <summary>
    /// Converts the meta data to a typed BDO schema specification.
    /// </summary>
    /// <typeparam name="T">The schema type.</typeparam>
    /// <param name="meta">The meta data to convert.</param>
    /// <param name="name">The name of the schema.</param>
    /// <param name="onlyMetaAttributes">Indicates whether to include only meta attributes.</param>
    /// <returns>The typed schema specification.</returns>
    public static T ToSpec<T>(
        this IBdoMetaData meta,
        string name = null,
        bool onlyMetaAttributes = true)
        where T : IBdoSchema, new()
    {
        T schema = default;

        if (meta != null)
        {
            schema = BdoData.NewSchema<T>();

            if (schema != null)
            {
                schema.Update(meta.Schema);
                schema.Name = name;
                schema.Name ??= meta.Name;
                schema.DataType = meta.DataType;

                var subItems = (meta as IBdoMetaSet) ?? (meta as IBdoMetaObject)?.Detail;
                if (subItems != null)
                {
                    foreach (var subMeta in subItems)
                    {
                        var subSpec = subMeta.ToSpec<BdoSchema>(null, onlyMetaAttributes);
                        schema.AddChildren(subSpec);
                    }
                }
            }
        }

        return schema;
    }
}