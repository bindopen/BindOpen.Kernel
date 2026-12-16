using BindOpen.Data.Helpers;
using BindOpen.Logging.Logs;
using BindOpen.Scoping;
using System.Linq;

namespace BindOpen.Data.Meta;

/// <summary>
/// This class represents a scalar meta that is a meta whose items are scalars.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="BdoMetaScalar"/> class.
/// </remarks>
/// <param name="name">The name to consider.</param>
/// <param name="id">The ID to consider.</param>
public class BdoMetaScalar(string name = null, string id = null) : BdoMetaData(name, "scalar_", id),
    IBdoMetaScalar
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BdoMetaScalar"/> class.
    /// </summary>
    public BdoMetaScalar() : this(null)
    {
    }

    // Items ----------------------------

    /// <summary>
    /// Returns a text representation of this instance.
    /// </summary>
    /// <returns>The formatted string value, or empty if no data is set.</returns>
    public override string ToString()
    {
        return _data.ToBdoString(DataType?.ValueType ?? DataValueTypes.Any) ?? string.Empty;
    }

    // Data ----------------------------

    /// <summary>
    /// Returns the number of items of this instance.
    /// </summary>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>Returns the number of items of this instance.</returns>
    public int Count(
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        var list = GetDataList(scope, varSet, log);
        return list?.Count ?? 0;
    }

    /// <summary>
    /// Returns the item of type <typeparamref name="Q"/> of this instance.
    /// </summary>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>Returns the first item of this instance.</returns>
    public override Q GetData<Q>(
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        var list = GetDataList<Q>(scope, varSet, log);
        if (list == null)
        {
            return default;
        }

        return list.FirstOrDefault();
    }

    /// <summary>
    /// Returns the item of this instance at the specified index.
    /// </summary>
    /// <param name="index">The index to consider.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>Returns the item of this instance.</returns>
    public object GetData(
        int index,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        return GetData<object>(index, scope, varSet, log);
    }

    /// <summary>
    /// Returns the item of type <typeparamref name="Q"/> of this instance at the specified index.
    /// </summary>
    /// <param name="index">The index to consider.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>Returns the item of this instance.</returns>
    public Q GetData<Q>(
        int index,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        var list = GetDataList<Q>(scope, varSet, log);
        return list.GetAt(index);
    }
}