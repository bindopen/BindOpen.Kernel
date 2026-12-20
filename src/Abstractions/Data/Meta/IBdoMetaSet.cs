using BindOpen.Data.Objects;
using BindOpen.Logging.Logs;
using BindOpen.Scoping;
using System.Collections.Generic;

namespace BindOpen.Data.Meta;

/// <summary>
/// Defines a BindOpen metadata set.
/// A meta-set is a collection of metadata elements that itself acts as a 
/// metadata element, allowing for hierarchical and recursive data structures.
/// Provides advanced semantic retrieval methods (objects, scalars, composites)
/// and data accessors by key or index.
/// </summary>
public interface IBdoMetaSet : IBdoSet<IBdoMetaData>, IBdoMetaData, INamed, IBdoScoped
{
    /// <summary>
    /// Retrieves the data at the specified index, resolving any dynamic content.
    /// </summary>
    /// <param name="index">The zero-based index of the item to retrieve.</param>
    /// <param name="scope">The scope to use for resolution.</param>
    /// <param name="varSet">The set of variables to use for resolution.</param>
    /// <param name="log">The BindOpen log used for tracking.</param>
    /// <returns>The resolved data object at the specified index.</returns>
    object GetData(
        int index,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null);

    /// <summary>
    /// Retrieves and casts the data at the specified index, resolving any dynamic content.
    /// </summary>
    /// <typeparam name="Q">The type to cast the data to.</typeparam>
    /// <param name="index">The zero-based index of the item to retrieve.</param>
    /// <param name="scope">The scope to use for resolution.</param>
    /// <param name="varSet">The set of variables to use for resolution.</param>
    /// <param name="log">The BindOpen log used for tracking.</param>
    /// <returns>The resolved data at the specified index cast to Q.</returns>
    Q GetData<Q>(
        int index,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null);

    /// <summary>
    /// Retrieves the metadata object associated with the specified key.
    /// </summary>
    /// <param name="key">The key of the object to retrieve.</param>
    /// <returns>The metadata object.</returns>
    IBdoMetaObject Object(string key = null);

    /// <summary>
    /// Retrieves the metadata object at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the object.</param>
    /// <returns>The metadata object.</returns>
    IBdoMetaObject Object(int index);

    /// <summary>
    /// Retrieves the metadata scalar associated with the specified key.
    /// </summary>
    /// <param name="key">The key of the scalar to retrieve.</param>
    /// <returns>The metadata scalar.</returns>
    IBdoMetaScalar Scalar(string key = null);

    /// <summary>
    /// Retrieves the metadata scalar at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the scalar.</param>
    /// <returns>The metadata scalar.</returns>
    IBdoMetaScalar Scalar(int index);

    /// <summary>
    /// Retrieves the metadata set (composite) associated with the specified key.
    /// </summary>
    /// <param name="key">The key of the set to retrieve.</param>
    /// <returns>The metadata set.</returns>
    IBdoMetaSet Composite(string key = null);

    /// <summary>
    /// Retrieves the metadata set (composite) at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the set.</param>
    /// <returns>The metadata set.</returns>
    IBdoMetaSet Composite(int index);

    // --- Data Retrieval ---

    /// <summary>
    /// Retrieves a list of raw data values associated with the specified key.
    /// </summary>
    /// <param name="key">The key of the data element.</param>
    /// <param name="scope">The resolution scope.</param>
    /// <param name="varSet">The variable set for resolution.</param>
    /// <param name="log">The log for tracking.</param>
    /// <returns>A list of resolved data objects.</returns>
    IList<object> GetDataList(
        string key,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null);

    /// <summary>
    /// Retrieves a typed list of raw data values associated with the specified key.
    /// </summary>
    /// <typeparam name="Q">The expected data type.</typeparam>
    /// <param name="key">The key of the data element.</param>
    /// <param name="scope">The resolution scope.</param>
    /// <param name="varSet">The variable set for resolution.</param>
    /// <param name="log">The log for tracking.</param>
    /// <returns>A list of resolved data items of type Q.</returns>
    IList<Q> GetDataList<Q>(
        string key,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null);

    /// <summary>
    /// Retrieves the raw data value associated with the specified key.
    /// </summary>
    /// <param name="key">The key of the data element.</param>
    /// <param name="scope">The resolution scope.</param>
    /// <param name="varSet">The variable set for resolution.</param>
    /// <param name="log">The log for tracking.</param>
    /// <returns>The resolved data object.</returns>
    object GetData(
        string key,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null);

    /// <summary>
    /// Retrieves the typed raw data value associated with the specified key.
    /// </summary>
    /// <typeparam name="Q">The expected data type.</typeparam>
    /// <param name="key">The key of the data element.</param>
    /// <param name="scope">The resolution scope.</param>
    /// <param name="varSet">The variable set for resolution.</param>
    /// <param name="log">The log for tracking.</param>
    /// <returns>The resolved data item of type Q.</returns>
    Q GetData<Q>(
        string key,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null);
}