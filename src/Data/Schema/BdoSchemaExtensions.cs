using BindOpen.Data;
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
    /// Creates a meta data of the specified object.
    /// </summary>
    /// <param name="onlyMetaAttributes">The onlyMetaAttributes parameter.</param>
    /// <param name="type">The type parameter.</param>
    /// <param name="name">The name to consider.</param>
    /// <param name="items">The items to consider.</param>
    public static T ToSpec<T>(
        this Type type,
        string name = null,
        bool onlyMetaAttributes = true)
        where T : IBdoSchema, new()
    {
        var obj = AssemblyHelper.CreateInstance(type);

        var schema = obj.ToMeta(name, onlyMetaAttributes).ToSpec<T>();

        return schema;
    }

    /// <summary>
    /// Creates a meta data of the specified object.
    /// </summary>
    /// <param name="onlyMetaAttributes">The onlyMetaAttributes parameter.</param>
    /// <param name="type">The type parameter.</param>
    /// <param name="name">The name to consider.</param>
    /// <param name="items">The items to consider.</param>
    public static IBdoSchema ToSpec(
        this Type type,
        string name = null,
        bool onlyMetaAttributes = true)
        => type.ToSpec<BdoSchema>(name, onlyMetaAttributes);

    public static IBdoSchema ToSpec(
        this IBdoMetaData meta,
        string name = null,
        bool onlyMetaAttributes = true)
        => ToSpec<BdoSchema>(meta, name, onlyMetaAttributes);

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

                if (meta is IBdoMetaSet metaComposite)
                {
                    foreach (var subMeta in metaComposite)
                    {
                        var subSpec = subMeta.ToSpec<T>(null, onlyMetaAttributes);
                        schema.AddChildren(subSpec);
                    }
                }
            }
        }

        return schema;
    }
}