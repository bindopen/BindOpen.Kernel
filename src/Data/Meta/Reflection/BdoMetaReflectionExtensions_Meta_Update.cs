using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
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
    /// <param name="set">The set of items to consider.</param>
    /// <param name="onlyMetaAttributes">Specifies whether to consider only the meta attributes.</param>
    /// <param name="includeNullValues">Specifies whether to include null values.</param>
    public static void UpdateTrees(
        this IBdoMetaSet set,
        bool onlyMetaAttributes = false,
        bool includeNullValues = true)
    {
        if (set != null)
        {
            foreach (var meta in set)
            {
                meta?.UpdateTree(onlyMetaAttributes, includeNullValues);
            }
        }
    }

    /// <summary>
    /// Updates the meta data tree of the specified configuration and its children.
    /// </summary>
    /// <param name="config">The configuration to consider.</param>
    /// <param name="onlyMetaAttributes">Specifies whether to consider only the meta attributes.</param>
    /// <param name="includeNullValues">Specifies whether to include null values.</param>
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

            // Prevent infinite recursion on circular object graphs
            if (!type.IsValueType && !visited.Add(obj))
            {
                return meta;
            }

            if (meta is IBdoMetaObject metaObject)
            {
                var newItems = new List<IBdoMetaData>();

                if (!type.IsScalar() && !type.IsList()
                    && !typeof(IBdoObjectNotMetable).IsAssignableFrom(type))
                {
                    var properties = GetTreeProperties(type);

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
                                newItems.Add(subMeta);
                            }
                        }
                    }
                }

                if (newItems.Count > 0)
                {
                    if (metaObject is IBdoConfiguration config)
                    {
                        var childConfigs = newItems.OfType<IBdoConfiguration>().ToArray();
                        var otherItems = newItems.Where(x => x is not IBdoConfiguration).ToArray();

                        if (childConfigs.Length > 0)
                        {
                            config.AddChildren(childConfigs);
                        }
                        if (otherItems.Length > 0)
                        {
                            metaObject.AddItems(otherItems);
                        }
                    }
                    else
                    {
                        metaObject.AddItems([.. newItems]);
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
                if (rebuiltItems.Count > 0)
                {
                    metaSet.AddItems([.. rebuiltItems]);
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
            if (meta != null) meta.Name = name;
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

                var hasMetaAttribute = propInfo.GetCustomAttributes<BdoPropertyAttribute>(inherit: true).Any();

                var schema = BdoData.NewSchema();
                var hasSchemaChanges = schema.UpdateFrom<BdoPropertyAttribute>(propInfo);

                var propName = schema.Name ?? propInfo.Name;
                schema.Name = null;

                list.Add(new TreePropertyInfo(
                    PropertyName: propName,
                    PropertyType: propInfo.PropertyType,
                    HasMetaAttribute: hasMetaAttribute,
                    HasSchemaChanges: hasSchemaChanges,
                    SchemaTemplate: hasSchemaChanges ? schema : null,
                    Getter: CompileGetter(type, propInfo)));
            }

            return [.. list];
        });

    private static Func<object, object> CompileGetter(Type targetType, PropertyInfo propInfo)
    {
        var instanceParam = Expression.Parameter(typeof(object), "instance");
        var typedInstance = Expression.Convert(instanceParam, targetType);
        var propertyAccess = Expression.Property(typedInstance, propInfo);
        var boxedResult = Expression.Convert(propertyAccess, typeof(object));

        return Expression.Lambda<Func<object, object>>(boxedResult, instanceParam).Compile();
    }
}