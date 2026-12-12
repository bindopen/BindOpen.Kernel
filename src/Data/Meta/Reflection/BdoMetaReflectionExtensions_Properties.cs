using BindOpen.Data.Schema;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;

namespace BindOpen.Data.Meta.Reflection;

/// <summary>
/// Provides reflection-based property value resolution for metadata objects.
/// </summary>
public static partial class BdoMetaReflectionExtension
{
    private static readonly ConcurrentDictionary<(Type ObjectType, Type AttributeType), Dictionary<string, Func<object, object>>> PropertyGettersCache = new();

    /// <summary>
    /// Gets the value of the specified property on <paramref name="obj"/>, matching either the schema name
    /// defined by <paramref name="attributeType"/> or the CLR property name.
    /// </summary>
    public static object GetPropertyValue(
        this object obj,
        string propertyName,
        Type attributeType)
    {
        if (obj == null || string.IsNullOrEmpty(propertyName))
            return null;

        var getters = PropertyGettersCache.GetOrAdd((obj.GetType(), attributeType), static key =>
        {
            var (targetType, attrType) = key;
            var map = new Dictionary<string, Func<object, object>>(StringComparer.OrdinalIgnoreCase);

            foreach (var prop in targetType.GetProperties(BindingFlags.Instance | BindingFlags.Public))
            {
                if (!prop.CanRead || prop.GetIndexParameters().Length > 0)
                    continue;

                var getter = ReflectionAccessorCache.GetOrCreateGetter(prop);
                map.TryAdd(prop.Name, getter);

                if (attrType != null && prop.IsDefined(attrType, inherit: true))
                {
                    var schema = BdoData.NewSchema();
                    schema.UpdateFrom(prop, attrType);
                    if (!string.IsNullOrEmpty(schema.Name))
                    {
                        map.TryAdd(schema.Name, getter);
                    }
                }
            }

            return map;
        });

        return getters.TryGetValue(propertyName, out var accessor)
            ? accessor(obj)
            : null;
    }
}