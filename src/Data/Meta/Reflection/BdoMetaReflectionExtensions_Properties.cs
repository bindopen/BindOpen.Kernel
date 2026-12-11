using BindOpen.Data.Schema;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq.Expressions;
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
    /// <param name="obj">The object instance to inspect.</param>
    /// <param name="propertyName">The property name or schema alias to look up (case-insensitive).</param>
    /// <param name="attributeType">The attribute type used to resolve custom schema property names.</param>
    /// <returns>The property value if found; otherwise, <see langword="null"/>.</returns>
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

                string resolvedName = prop.Name;

                if (attrType != null)
                {
                    var schema = BdoData.NewSchema();
                    schema.UpdateFrom(prop, attrType);
                    if (!string.IsNullOrEmpty(schema.Name))
                    {
                        resolvedName = schema.Name;
                    }
                }

                var getter = CompilePropertyGetter(targetType, prop);
                map.TryAdd(resolvedName, getter);
                map.TryAdd(prop.Name, getter);
            }

            return map;
        });

        return getters.TryGetValue(propertyName, out var accessor)
            ? accessor(obj)
            : null;
    }

    private static Func<object, object> CompilePropertyGetter(Type targetType, PropertyInfo propInfo)
    {
        var instanceParam = Expression.Parameter(typeof(object), "instance");
        var typedInstance = Expression.Convert(instanceParam, targetType);
        var propertyAccess = Expression.Property(typedInstance, propInfo);
        var boxedResult = Expression.Convert(propertyAccess, typeof(object));

        return Expression.Lambda<Func<object, object>>(boxedResult, instanceParam).Compile();
    }
}