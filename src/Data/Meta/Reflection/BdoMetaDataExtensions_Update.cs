using BindOpen.Data.Assemblies;
using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using BindOpen.Logging;
using BindOpen.Scoping;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace BindOpen.Data.Meta.Reflection;

/// <summary>
/// Provides reflection-based extension methods for populating CLR objects from metadata sets.
/// </summary>
public static partial class BdoMetaDataExtensions
{
    private sealed record PropertyMappingInfo(
        PropertyInfo Property,
        bool HasMetaAttribute,
        string MappedName,
        BdoReferenceKind? ReferenceKind,
        string ReferenceIdentifier,
        Type PropertyType,
        Type GenericTypeDefinition,
        Type[] GenericArguments,
        bool IsMetaData,
        bool IsEnum,
        bool IsDictionary,
        bool IsList,
        Type TargetScalarType);

    private static readonly ConcurrentDictionary<(Type TargetType, Type AttributeType), PropertyMappingInfo[]> PropertyMappingsCache = new();
    private static readonly ConcurrentDictionary<Type, Func<object>> ActivatorCache = new();
    private static readonly ConcurrentDictionary<(Type CollectionType, Type ItemType), Action<object, object>> ListAddCache = new();
    private static readonly ConcurrentDictionary<(Type DictionaryType, Type ValueType), Action<object, string, object>> DictionaryAddCache = new();

    /// <summary>
    /// Updates the public properties of the specified object from a metadata set
    /// using <see cref="BdoPropertyAttribute"/> mappings.
    /// </summary>
    public static void UpdateFromMeta(
        this object obj,
        IBdoMetaSet set,
        bool onlyMetaAttributes = false,
        string groupId = null,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        obj.UpdateFromMeta<BdoPropertyAttribute>(
            set, onlyMetaAttributes, groupId, scope, varSet, log);
    }

    /// <summary>
    /// Updates the public properties of the specified object from a metadata set
    /// using attribute mappings of type <typeparamref name="T"/>.
    /// </summary>
    public static void UpdateFromMeta<T>(
        this object obj,
        IBdoMetaSet set,
        bool onlyMetaAttributes = false,
        string groupId = null,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        where T : BdoPropertyAttribute
    {
        if (obj == null || set?.Has() != true) return;

        var mappings = GetPropertyMappings(obj.GetType(), typeof(T));

        foreach (var mapping in mappings)
        {
            if (onlyMetaAttributes && !mapping.HasMetaAttribute)
                continue;

            try
            {
                var meta = mapping.ReferenceKind == BdoReferenceKind.Identifier
                    ? set.Descendant<IBdoMetaData>(mapping.ReferenceIdentifier?.Split('/'))
                    : set.GetOfGroup(mapping.MappedName, groupId);

                if (meta == null)
                    continue;

                object value;

                if (mapping.IsMetaData)
                {
                    value = CreateAndPopulateMetaValue(mapping, meta);
                }
                else
                {
                    value = meta.GetData(scope, varSet, log);

                    if (value != null)
                    {
                        if (mapping.IsEnum)
                        {
                            if (!value.GetType().IsEnum && Enum.IsDefined(mapping.PropertyType, value))
                            {
                                value = Enum.Parse(mapping.PropertyType, value as string);
                            }
                        }
                        else if (mapping.IsDictionary)
                        {
                            value = PopulateDictionary(mapping, meta, scope, varSet, log);
                        }
                        else if (mapping.IsList)
                        {
                            value = PopulateList(mapping, value, scope, varSet, log);
                        }
                        else if (mapping.TargetScalarType != null && value.GetType() != mapping.TargetScalarType)
                        {
                            value = ObjectHelper.ConvertValue(value, mapping.TargetScalarType, CultureInfo.InvariantCulture);
                        }
                    }
                    else if (mapping.TargetScalarType == null && meta is IBdoMetaObject metaObject)
                    {
                        var metaObj = AssemblyHelper.CreateInstance(mapping.PropertyType, log);
                        metaObj?.UpdateFromMeta(metaObject.Detail, onlyMetaAttributes, groupId, scope, varSet, log);
                        meta.WithData(metaObj);

                        value = metaObj;
                    }
                }

                mapping.Property.SetValue(obj, value);
            }
            catch (Exception ex)
            {
                log?.AddException(ex);
            }
        }
    }

    private static PropertyMappingInfo[] GetPropertyMappings(Type targetType, Type attributeType)
        => PropertyMappingsCache.GetOrAdd((targetType, attributeType), static key =>
        {
            var props = key.TargetType.GetProperties(BindingFlags.Instance | BindingFlags.Public);
            var list = new List<PropertyMappingInfo>(props.Length);

            foreach (var propInfo in props)
            {
                if (!propInfo.CanWrite)
                    continue;

                var hasMetaAttribute = propInfo.GetCustomAttributes(key.AttributeType, inherit: true).Length > 0;

                var schema = BdoData.NewSchema();
                schema.UpdateFrom(propInfo, key.AttributeType);

                var mappedName = schema?.Name ?? propInfo.Name;
                var propType = propInfo.PropertyType;
                var isGeneric = propType.IsGenericType;
                var genericDef = isGeneric ? propType.GetGenericTypeDefinition() : propType;
                var genericArgs = isGeneric ? propType.GetGenericArguments() : [];

                bool isMetaData = typeof(IBdoMetaData).IsAssignableFrom(propType);
                bool isEnum = !isMetaData && propType.IsEnum;
                bool isDictionary = !isMetaData && isGeneric && (
                    typeof(IBdoDictionary<>).IsAssignableFrom(genericDef)
                    || typeof(TBdoDictionary<>).IsAssignableFrom(genericDef)
                    || typeof(IDictionary<,>).IsAssignableFrom(genericDef)
                    || typeof(Dictionary<,>).IsAssignableFrom(genericDef));
                bool isList = !isMetaData && !isDictionary && isGeneric && (
                    typeof(IList<>).IsAssignableFrom(genericDef)
                    || typeof(List<>).IsAssignableFrom(genericDef));

                var underlyingType = Nullable.GetUnderlyingType(propType) ?? propType;
                Type targetScalarType = (!isMetaData && !isEnum && !isDictionary && !isList && underlyingType.IsScalar())
                    ? underlyingType
                    : null;

                list.Add(new PropertyMappingInfo(
                    Property: propInfo,
                    HasMetaAttribute: hasMetaAttribute,
                    MappedName: mappedName,
                    ReferenceKind: schema?.Reference?.Kind,
                    ReferenceIdentifier: schema?.Reference?.Identifier,
                    PropertyType: propType,
                    GenericTypeDefinition: genericDef,
                    GenericArguments: genericArgs,
                    IsMetaData: isMetaData,
                    IsEnum: isEnum,
                    IsDictionary: isDictionary,
                    IsList: isList,
                    TargetScalarType: targetScalarType));
            }

            return [.. list];
        });

    private static IBdoMetaData CreateAndPopulateMetaValue(PropertyMappingInfo mapping, IBdoMetaData meta)
    {
        IBdoMetaData metaValue = null;
        var itemType = mapping.GenericArguments.GetAt(0);
        var metaType = mapping.GenericTypeDefinition;
        var name = mapping.MappedName;

        if (typeof(ITBdoMetaScalar<>).IsAssignableFrom(metaType) && itemType?.IsScalar() == true)
        {
            var concreteType = typeof(TBdoMetaScalar<>).MakeGenericType(itemType);
            metaValue = (GetOrCreateActivator(concreteType)() as BdoMetaScalar)?.WithName(name);
        }
        else if (typeof(IBdoMetaScalar).IsAssignableFrom(metaType))
        {
            metaValue = BdoData.NewScalar(name, meta?.DataType?.ValueType ?? DataValueTypes.Any);
        }
        else if (typeof(ITBdoMetaObject<>).IsAssignableFrom(metaType) && itemType != null)
        {
            var concreteType = typeof(TBdoMetaObject<>).MakeGenericType(itemType);
            metaValue = (GetOrCreateActivator(concreteType)() as BdoMetaObject)?.WithName(name);
        }
        else if (typeof(IBdoMetaObject).IsAssignableFrom(mapping.PropertyType))
        {
            metaValue = BdoData.NewObject(name);
        }
        else if (typeof(IBdoMetaSet).IsAssignableFrom(metaType))
        {
            var subSet = meta as IBdoMetaSet;
            metaValue = BdoData.NewSet(name).Add(subSet?.Items?.ToArray());
        }

        metaValue?.Update((object)meta);
        return metaValue;
    }

    private static object PopulateDictionary(
        PropertyMappingInfo mapping,
        IBdoMetaData meta,
        IBdoScope scope,
        IBdoMetaSet varSet,
        IBdoLog log)
    {
        var genericArgs = mapping.GenericArguments;
        var itemType = genericArgs.Length == 2 ? genericArgs[1] : genericArgs[0];

        var dictionaryType = mapping.PropertyType.IsInterface
            ? (genericArgs.Length == 2
                ? typeof(Dictionary<,>).MakeGenericType(genericArgs[0], itemType)
                : typeof(TBdoDictionary<>).MakeGenericType(itemType))
            : mapping.PropertyType;

        var dictionary = GetOrCreateActivator(dictionaryType)();
        var addDelegate = GetOrCreateDictionaryAdd(dictionaryType, itemType);

        if (meta is IBdoMetaSet metaSet && addDelegate != null)
        {
            var targetItemType = Nullable.GetUnderlyingType(itemType) ?? itemType;
            foreach (var child in metaSet)
            {
                var childValue = child?.GetData(scope, varSet, log);
                var convertedChildValue = childValue != null && childValue.GetType() != targetItemType
                    ? ObjectHelper.ConvertValue(childValue, targetItemType, CultureInfo.InvariantCulture)
                    : childValue;

                addDelegate(dictionary, child?.Name, convertedChildValue);
            }
        }

        return dictionary;
    }

    private static object PopulateList(
        PropertyMappingInfo mapping,
        object value,
        IBdoScope scope,
        IBdoMetaSet varSet,
        IBdoLog log)
    {
        var itemType = mapping.GenericArguments[0];
        var listType = mapping.PropertyType.IsInterface
            ? typeof(List<>).MakeGenericType(itemType)
            : mapping.PropertyType;

        var list = GetOrCreateActivator(listType)();
        var addDelegate = GetOrCreateListAdd(listType, itemType);

        if (value is IEnumerable enumerable && addDelegate != null)
        {
            var targetItemType = Nullable.GetUnderlyingType(itemType) ?? itemType;
            foreach (var item in enumerable)
            {
                var convertedItem = item != null && item.GetType() != targetItemType
                    ? ObjectHelper.ConvertValue(item, targetItemType, CultureInfo.InvariantCulture)
                    : item;

                addDelegate(list, convertedItem);
            }
        }

        return list;
    }

    private static Func<object> GetOrCreateActivator(Type type)
        => ActivatorCache.GetOrAdd(type, static t =>
        {
            var ctor = t.GetConstructor(Type.EmptyTypes);
            if (ctor == null)
                return () => Activator.CreateInstance(t);

            var newExpr = Expression.New(ctor);
            var convertExpr = Expression.Convert(newExpr, typeof(object));
            return Expression.Lambda<Func<object>>(convertExpr).Compile();
        });

    private static Action<object, object> GetOrCreateListAdd(Type listType, Type itemType)
        => ListAddCache.GetOrAdd((listType, itemType), static key =>
        {
            var addMethod = key.CollectionType.GetMethod("Add", [key.ItemType]);
            if (addMethod == null) return null;

            var targetParam = Expression.Parameter(typeof(object), "target");
            var itemParam = Expression.Parameter(typeof(object), "item");

            var call = Expression.Call(
                Expression.Convert(targetParam, key.CollectionType),
                addMethod,
                Expression.Convert(itemParam, key.ItemType));

            return Expression.Lambda<Action<object, object>>(call, targetParam, itemParam).Compile();
        });

    private static Action<object, string, object> GetOrCreateDictionaryAdd(Type dictionaryType, Type valueType)
        => DictionaryAddCache.GetOrAdd((dictionaryType, valueType), static key =>
        {
            var addMethod = key.DictionaryType.GetMethod("Add", [typeof(string), key.ValueType]);
            if (addMethod == null) return null;

            var targetParam = Expression.Parameter(typeof(object), "target");
            var keyParam = Expression.Parameter(typeof(string), "key");
            var valueParam = Expression.Parameter(typeof(object), "value");

            var call = Expression.Call(
                Expression.Convert(targetParam, key.DictionaryType),
                addMethod,
                keyParam,
                Expression.Convert(valueParam, key.ValueType));

            return Expression.Lambda<Action<object, string, object>>(call, targetParam, keyParam, valueParam).Compile();
        });
}