using BindOpen.Logging.Logs;
using BindOpen.Scoping;

namespace BindOpen.Data.Meta;

/// <summary>
/// Represents a strongly-typed BindOpen metadata object encapsulating a CLR instance
/// of type <typeparamref name="TItem"/> and its property metadata elements.
/// </summary>
/// <typeparam name="TItem">The type of the CLR object mapped by this metadata object.</typeparam>
/// <param name="name">The name of the metadata object.</param>
/// <param name="namePreffix">The prefix used when generating a default name.</param>
/// <param name="id">The unique identifier of the metadata object.</param>
public partial class BdoMetaObject<TItem>(
    string name = null,
    string namePreffix = "object_",
    string id = null) :
    BdoMetaObject(name, namePreffix, id),
    IBdoMetaObject<TItem>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BdoMetaObject{TItem}"/> class.
    /// </summary>
    public BdoMetaObject() : this(null)
    {
    }

    /// <summary>
    /// Sets the underlying CLR object data for this metadata instance.
    /// </summary>
    /// <param name="obj">The strongly-typed object to store.</param>
    public void SetData(TItem obj)
    {
        base.SetData(obj);
    }

    /// <summary>
    /// Retrieves the strongly-typed CLR object represented by this metadata instance.
    /// </summary>
    /// <param name="scope">The scope used for resolution.</param>
    /// <param name="varSet">The set of variables available for resolution.</param>
    /// <param name="log">Optional log used for tracking.</param>
    /// <returns>The resolved object of type <typeparamref name="TItem"/>.</returns>
    public new TItem GetData(
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        return base.GetData<TItem>(scope, varSet, log);
    }
}