using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using System;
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
        ((IBdoMetaSet)config).UpdateTrees(onlyMetaAttributes, includeNullValues);
        if (config?._Children != null)
        {
            foreach (var child in config._Children)
            {
                child.UpdateTrees(onlyMetaAttributes, includeNullValues);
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
        var obj = meta?.Reference == null ? meta.GetData() : null;

        if (obj != null)
        {
            var type = obj.GetType();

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
                            subMeta.UpdateTree(onlyMetaAttributes, includeNullValues);
                        }
                        else
                        {
                            subMeta = propValue.ToMeta(prop.PropertyType, prop.PropertyName, onlyMetaAttributes, includeNullValues);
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
                    metaObject.AddItems([.. newItems]);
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
                        existing.UpdateTree(onlyMetaAttributes, includeNullValues);
                        rebuiltItems.Add(existing);
                    }
                    else
                    {
                        var subMeta = subObj.ToMeta(null, onlyMetaAttributes, includeNullValues);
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