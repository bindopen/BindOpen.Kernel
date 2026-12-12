using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;

namespace BindOpen.Data.Meta.Reflection;

/// <summary>
/// Provides reflection-based extension methods for building and updating metadata trees from CLR objects.
/// </summary>
public static partial class BdoMetaReflectionExtension
{
    private sealed record TreePropertyInfo(
        string PropertyName,
        Type PropertyType,
        bool HasMetaAttribute,
        bool HasSchemaChanges,
        BdoSchema SchemaTemplate,
        Func<object, object> Getter);

    private static readonly ConcurrentDictionary<Type, TreePropertyInfo[]> TreePropertiesCache = new();

    /// <summary>
    /// Updates the meta data tree of all the items of the specified set.
    /// </summary>
    public static void UpdateTrees(
        this IBdoMetaSet set,
        bool onlyMetaAttributes = false,
        bool includeNullValues = true)
    {
        if (set == null) return;

        foreach (var meta in set)
        {
            meta?.UpdateTree(onlyMetaAttributes, includeNullValues);
        }
    }

    /// <summary>
    /// Updates the meta data tree of the specified configuration and its children.
    /// </summary>
    public static void UpdateTrees(
        this IBdoConfiguration config,
        bool onlyMetaAttributes = false,
        bool includeNullValues = true)
    {
        if (config == null) return;

        ((IBdoMetaSet)config).UpdateTrees(onlyMetaAttributes, includeNullValues);

        if (config._Children != null)
        {
            foreach (var child in config._Children)
            {
                child?.UpdateTrees(onlyMetaAttributes, includeNullValues);
            }
        }
    }

    /// <summary>
    /// Populates or updates the child metadata tree of <paramref name="meta"/> from its underlying CLR object.
    /// </summary>
    public static T UpdateTree<T>(
        this T meta,
        bool onlyMetaAttributes = false,
        bool includeNullValues = true)
        where T : IBdoMetaData
    {
        var visited = new HashSet<object>(ReferenceEqualityComparer.Instance);
        return UpdateTree(meta, onlyMetaAttributes, includeNullValues, visited);
    }

    private static T UpdateTree<T>(
        this T meta,
        bool onlyMetaAttributes,
        bool includeNullValues,
        HashSet<object> visited)
        where T : IBdoMetaData
    {
        if (meta == null) return meta;

        var obj = meta.Reference == null ? meta.GetData() : null;

        if (obj != null)
        {
            var type = obj.GetType();

            if (!type.IsValueType && !visited.Add(obj))
            {
                return meta;
            }

            if (meta is IBdoMetaObject metaObject)
            {
                if (!type.IsScalar() && !type.IsList()
                    && !typeof(IBdoObjectNotMetable).IsAssignableFrom(type))
                {
                    var properties = GetTreeProperties(type);
                    var config = metaObject as IBdoConfiguration;

                    foreach (var prop in properties)
                    {
                        if (onlyMetaAttributes && !prop.HasMetaAttribute)
                            continue;

                        object propValue = prop.Getter(obj);

                        IBdoMetaData subMeta = metaObject[prop.PropertyName];
                        if (subMeta != null)
                        {
                            subMeta.WithData(propValue);
                            subMeta.UpdateTree(onlyMetaAttributes, includeNullValues, visited);
                        }
                        else
                        {
                            subMeta = CreateChildMeta(propValue, prop.PropertyType, prop.PropertyName, onlyMetaAttributes, includeNullValues, visited);
                            if (subMeta != null)
                            {
                                if (prop.HasSchemaChanges)
                                {
                                    subMeta.WithSchema(prop.SchemaTemplate.Clone<BdoSchema>());
                                }

                                if (config != null && subMeta is IBdoConfiguration childConfig)
                                {
                                    config.AddChildren(childConfig);
                                }
                                else
                                {
                                    metaObject.AddItems(subMeta);
                                }
                            }
                        }
                    }
                }
            }
            else if (type.IsList() && meta is IBdoMetaSet metaSet)
            {
                var objList = obj.ToObjectList() ?? [];
                var rebuiltItems = new List<IBdoMetaData>(objList.Count);

                int i = 0;
                foreach (var subObj in objList)
                {
                    var existing = metaSet?[i];
                    if (existing != null)
                    {
                        existing.WithData(subObj);
                        existing.UpdateTree(onlyMetaAttributes, includeNullValues, visited);
                        rebuiltItems.Add(existing);
                    }
                    else
                    {
                        var subMeta = CreateChildMeta(subObj, null, null, onlyMetaAttributes, includeNullValues, visited);
                        if (subMeta != null)
                        {
                            rebuiltItems.Add(subMeta);
                        }
                    }

                    i++;
                }

                metaSet.Clear();
                foreach (var item in rebuiltItems)
                {
                    metaSet.AddItems(item);
                }
            }
        }

        return meta;
    }

    private static IBdoMetaData CreateChildMeta(
        object obj,
        Type type,
        string name,
        bool onlyMetaAttributes,
        bool includeNullValues,
        HashSet<object> visited)
    {
        if (obj == null && !includeNullValues) return null;

        IBdoMetaData meta;
        if (type != null && typeof(IBdoMetaData).IsAssignableFrom(type) && obj != null)
        {
            meta = obj as IBdoMetaData;
            if (meta != null && name != null) meta.Name = name;
        }
        else
        {
            meta = BdoData.NewMeta(name, type, obj);
        }

        return meta?.UpdateTree(onlyMetaAttributes, includeNullValues, visited);
    }

    private static TreePropertyInfo[] GetTreeProperties(Type targetType)
        => TreePropertiesCache.GetOrAdd(targetType, static type =>
        {
            var props = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
            var list = new List<TreePropertyInfo>(props.Length);

            foreach (var propInfo in props)
            {
                if (!propInfo.CanRead || propInfo.GetIndexParameters().Length > 0)
                    continue;

                var hasMetaAttribute = propInfo.IsDefined(typeof(BdoPropertyAttribute), inherit: true);

                string propName = propInfo.Name;
                bool hasSchemaChanges = false;
                BdoSchema schemaTemplate = null;

                if (hasMetaAttribute)
                {
                    var schema = BdoData.NewSchema();
                    hasSchemaChanges = schema.UpdateFrom<BdoPropertyAttribute>(propInfo);

                    if (!string.IsNullOrEmpty(schema.Name))
                        propName = schema.Name;

                    schema.Name = null;
                    if (hasSchemaChanges)
                        schemaTemplate = schema;
                }

                list.Add(new TreePropertyInfo(
                    PropertyName: propName,
                    PropertyType: propInfo.PropertyType,
                    HasMetaAttribute: hasMetaAttribute,
                    HasSchemaChanges: hasSchemaChanges,
                    SchemaTemplate: schemaTemplate,
                    Getter: ReflectionAccessorCache.GetOrCreateGetter(propInfo)));
            }

            return [.. list];
        });
}