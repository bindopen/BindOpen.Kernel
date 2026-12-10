using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging;
using BindOpen.Scoping;
using System;
using System.Collections.Generic;

namespace BindOpen.Data;

/// <summary>
/// Provides fluent and delegation extension methods for <see cref="IBdoMetaObject"/>
/// to interact with its underlying <see cref="IBdoDetailed.Detail"/> set.
/// </summary>
public static class IBdoMetaObjectExtensions
{
    // --- Add & Insert -----------------------------------

    /// <summary>
    /// Adds the specified property items to the metadata object's <see cref="IBdoDetailed.Detail"/> set.
    /// </summary>
    public static T Add<T>(this T metaObject, params object[] items)
        where T : class, IBdoMetaObject
    {
        ArgumentNullException.ThrowIfNull(metaObject);
        if (items == null || items.Length == 0) return metaObject;

        metaObject.Detail ??= BdoData.NewSet();
        metaObject.Detail.Add(items);

        foreach (var prop in metaObject.Detail)
        {
            if (prop != null && prop.Parent == null)
            {
                prop.Parent = metaObject;
            }
        }

        return metaObject;
    }

    /// <summary>
    /// Adds a property item with the specified key and value to the metadata object.
    /// </summary>
    public static T Add<T>(this T metaObject, string key, object value)
        where T : class, IBdoMetaObject
    {
        ArgumentNullException.ThrowIfNull(metaObject);
        metaObject.Detail ??= BdoData.NewSet();
        metaObject.Detail.Add(key, value);

        var added = metaObject.Detail[key];
        if (added != null)
        {
            added.Parent = metaObject;
        }

        return metaObject;
    }

    /// <summary>
    /// Adds the specified key-value pairs to the metadata object's <see cref="IBdoDetailed.Detail"/> set.
    /// </summary>
    public static T Add<T>(this T metaObject, params KeyValuePair<string, object>[] pairs)
        where T : class, IBdoMetaObject
    {
        ArgumentNullException.ThrowIfNull(metaObject);
        if (pairs != null)
        {
            foreach (var pair in pairs)
            {
                metaObject.Add(pair.Key, pair.Value);
            }
        }

        return metaObject;
    }

    /// <summary>
    /// Adds the specified tuples to the metadata object's <see cref="IBdoDetailed.Detail"/> set.
    /// </summary>
    public static T Add<T>(this T metaObject, params (string Name, object Value)[] pairs)
        where T : class, IBdoMetaObject
    {
        ArgumentNullException.ThrowIfNull(metaObject);
        if (pairs != null)
        {
            foreach (var (name, value) in pairs)
            {
                metaObject.Add(name, value);
            }
        }

        return metaObject;
    }

    /// <summary>
    /// Adds the specified typed tuples to the metadata object's <see cref="IBdoDetailed.Detail"/> set.
    /// </summary>
    public static T Add<T>(this T metaObject, params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : class, IBdoMetaObject
    {
        ArgumentNullException.ThrowIfNull(metaObject);
        if (pairs == null || pairs.Length == 0) return metaObject;

        metaObject.Detail ??= BdoData.NewSet();
        metaObject.Detail.Add(pairs);

        foreach (var (name, _, _) in pairs)
        {
            var added = metaObject.Detail[name];
            if (added != null)
            {
                added.Parent = metaObject;
            }
        }

        return metaObject;
    }

    /// <summary>
    /// Adds the specified metadata items to the metadata object's <see cref="IBdoDetailed.Detail"/> set.
    /// </summary>
    public static T AddItems<T>(this T metaObject, params IBdoMetaData[] items)
        where T : class, IBdoMetaObject
    {
        ArgumentNullException.ThrowIfNull(metaObject);
        if (items == null || items.Length == 0) return metaObject;

        metaObject.Detail ??= BdoData.NewSet();

        foreach (var item in items)
        {
            if (item != null)
            {
                item.Parent = metaObject;
            }
        }

        metaObject.Detail.AddItems(items);

        return metaObject;
    }

    /// <summary>
    /// Inserts a new data value into the metadata object's <see cref="IBdoDetailed.Detail"/> set.
    /// </summary>
    public static T InsertData<T>(this T metaObject, object obj)
        where T : class, IBdoMetaObject
    {
        ArgumentNullException.ThrowIfNull(metaObject);
        metaObject.Detail ??= BdoData.NewSet();

        IBdoMetaData meta = obj is IBdoMetaData data ? data : BdoData.NewMeta(obj);
        if (meta != null)
        {
            meta.Parent = metaObject;
            metaObject.Detail.AddItems(meta);
        }

        return metaObject;
    }

    // --- Remove & Query ---------------------------------

    /// <summary>
    /// Removes the property items with the specified keys from the metadata object's <see cref="IBdoDetailed.Detail"/> set.
    /// </summary>
    public static int Remove<T>(this T metaObject, params string[] keys)
        where T : IBdoMetaObject
        => metaObject?.Detail?.Remove(keys) ?? 0;

    /// <summary>
    /// Removes the property items matching the specified filter from the metadata object's <see cref="IBdoDetailed.Detail"/> set.
    /// </summary>
    public static int Remove<T>(this T metaObject, Predicate<IBdoMetaData> filter)
        where T : IBdoMetaObject
        => metaObject?.Detail?.Remove(filter) ?? 0;

    /// <summary>
    /// Determines whether the metadata object contains a property with the specified key.
    /// </summary>
    public static bool Has<T>(this T metaObject, string key = null)
        where T : IBdoMetaObject
        => metaObject?.Detail?.Has(key) ?? false;

    /// <summary>
    /// Retrieves a descendant element along the specified path of keys or indices.
    /// </summary>
    public static TChild Descendant<TChild>(this IBdoMetaObject metaObject, params object[] tokens)
        where TChild : IReferenced
        => metaObject?.Detail == null ? default : metaObject.Detail.Descendant<TChild>(tokens);

    /// <summary>
    /// Returns the property metadata elements of this object as an array.
    /// </summary>
    public static IBdoMetaData[] ToPropertyArray(this IBdoMetaObject metaObject)
        => metaObject?.Detail?.ToArray() ?? [];

    // --- Semantic Accessors -----------------------------

    /// <summary>
    /// Retrieves the child metadata object associated with the specified key.
    /// </summary>
    public static IBdoMetaObject Object(this IBdoMetaObject metaObject, string key = null)
        => metaObject?.Detail?.Object(key);

    /// <summary>
    /// Retrieves the child metadata object at the specified index.
    /// </summary>
    public static IBdoMetaObject Object(this IBdoMetaObject metaObject, int index)
        => metaObject?.Detail?.Object(index);

    /// <summary>
    /// Retrieves the child metadata scalar associated with the specified key.
    /// </summary>
    public static IBdoMetaScalar Scalar(this IBdoMetaObject metaObject, string key = null)
        => metaObject?.Detail?.Scalar(key);

    /// <summary>
    /// Retrieves the child metadata scalar at the specified index.
    /// </summary>
    public static IBdoMetaScalar Scalar(this IBdoMetaObject metaObject, int index)
        => metaObject?.Detail?.Scalar(index);

    /// <summary>
    /// Retrieves the child metadata set (composite) associated with the specified key.
    /// </summary>
    public static IBdoMetaSet Composite(this IBdoMetaObject metaObject, string key = null)
        => metaObject?.Detail?.Composite(key);

    /// <summary>
    /// Retrieves the child metadata set (composite) at the specified index.
    /// </summary>
    public static IBdoMetaSet Composite(this IBdoMetaObject metaObject, int index)
        => metaObject?.Detail?.Composite(index);

    // --- Data Retrieval ---------------------------------

    /// <summary>
    /// Retrieves the raw data value of the property associated with the specified key.
    /// </summary>
    public static object GetData(
        this IBdoMetaObject metaObject,
        string key,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => metaObject?.Detail?.GetData(key, scope, varSet, log);

    /// <summary>
    /// Retrieves the typed raw data value of the property associated with the specified key.
    /// </summary>
    public static Q GetData<Q>(
        this IBdoMetaObject metaObject,
        string key,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => metaObject == null || metaObject.Detail == null
            ? default
            : metaObject.Detail.GetData<Q>(key, scope, varSet, log);

    /// <summary>
    /// Retrieves the raw data value of the property at the specified index.
    /// </summary>
    public static object GetData(
        this IBdoMetaObject metaObject,
        int index,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => metaObject?.Detail?.GetData(index, scope, varSet, log);

    /// <summary>
    /// Retrieves the typed raw data value of the property at the specified index.
    /// </summary>
    public static Q GetData<Q>(
        this IBdoMetaObject metaObject,
        int index,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => metaObject == null || metaObject.Detail == null
            ? default
            : metaObject.Detail.GetData<Q>(index, scope, varSet, log);

    /// <summary>
    /// Retrieves a list of raw data values of the property associated with the specified key.
    /// </summary>
    public static IList<object> GetDataList(
        this IBdoMetaObject metaObject,
        string key,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => metaObject?.Detail?.GetDataList(key, scope, varSet, log);

    /// <summary>
    /// Retrieves a typed list of raw data values of the property associated with the specified key.
    /// </summary>
    public static IList<Q> GetDataList<Q>(
        this IBdoMetaObject metaObject,
        string key,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => metaObject?.Detail?.GetDataList<Q>(key, scope, varSet, log);
}