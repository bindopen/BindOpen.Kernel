using BindOpen.Logging.Logs;
using BindOpen.Scoping;
using System.Collections.Generic;

namespace BindOpen.Data.Meta;

/// <summary>
/// Provides fluent and delegation extension methods for <see cref="IBdoMetaObject"/>
/// to interact with its underlying <see cref="IBdoDetailed.Detail"/> set.
/// </summary>
public static class IBdoMetaObjectExtensions
{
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