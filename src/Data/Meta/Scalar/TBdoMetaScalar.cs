using BindOpen.Data.Helpers;
using BindOpen.Logging;
using BindOpen.Scoping;

namespace BindOpen.Data.Meta;

/// <summary>
/// This class represents a strongly-typed scalar metadata element.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="TBdoMetaScalar{TItem}"/> class.
/// </remarks>
/// <param name="name">The name to consider.</param>
/// <param name="id">The ID to consider.</param>
public class TBdoMetaScalar<TItem>(string name = null, string id = null) : BdoMetaScalar(name, id),
    ITBdoMetaScalar<TItem>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TBdoMetaScalar{TItem}"/> class.
    /// </summary>
    public TBdoMetaScalar() : this(null)
    {
    }

    // Items ----------------------------

    /// <summary>
    /// Returns a text representation of this instance.
    /// </summary>
    /// <returns>The formatted string value.</returns>
    public override string ToString()
    {
        return _data.ToBdoString(DataType?.ValueType ?? DataValueTypes.Any) ?? string.Empty;
    }

    // Data ----------------------------

    /// <summary>
    /// Sets the data of this instance.
    /// </summary>
    /// <param name="obj">The data to set.</param>
    public void SetData(TItem obj)
    {
        base.SetData(obj);
    }

    /// <summary>
    /// Returns the item of type <typeparamref name="TItem"/> of this instance.
    /// </summary>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>Returns the item of this instance.</returns>
    public new TItem GetData(
        IBdoScope scope,
        IBdoMetaSet varSet,
        IBdoLog log = null)
    {
        return base.GetData<TItem>(scope, varSet, log);
    }

    /// <summary>
    /// Returns the item of type <typeparamref name="TItem"/> at the specified index of this instance.
    /// </summary>
    /// <param name="index">The index to consider.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>Returns the item of this instance.</returns>
    public new TItem GetData(
        int index,
        IBdoScope scope,
        IBdoMetaSet varSet,
        IBdoLog log = null)
    {
        return base.GetData<TItem>(index, scope, varSet, log);
    }

    /// <summary>
    /// Clones this instance.
    /// </summary>
    /// <returns>Returns a cloned instance.</returns>
    public override object Clone()
    {
        return base.Clone().As<TBdoMetaScalar<TItem>>();
    }
}