using BindOpen.Data.Meta.Reflection;
using BindOpen.Data.Objects;
using BindOpen.Scoping;

namespace BindOpen.Data.Meta;

/// <summary>
/// Represents an abstract meta binder wrapping a typed detail metadata set.
/// </summary>
/// <typeparam name="TDetail">The concrete type of the detail metadata set.</typeparam>
/// <param name="scope">The application scope associated with this instance.</param>
/// <param name="detail">The initial detail metadata set. If <see langword="null"/>, a new instance of <typeparamref name="TDetail"/> is created.</param>
public abstract class BdoMetaBinder<TDetail>(IBdoScope scope, TDetail detail) : BdoObject, IBdoMetaBinder<TDetail>
    where TDetail : IBdoMetaSet, new()
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BdoMetaBinder{TDetail}"/> class
    /// with a <see langword="null"/> scope and a default detail metadata set.
    /// </summary>
    public BdoMetaBinder() : this(null, default)
    {
    }

    /// <summary>
    /// Gets or sets the application scope of this instance.
    /// </summary>
    public IBdoScope Scope { get; set; } = scope;

    /// <inheritdoc />
    IBdoMetaSet IBdoDetailed.Detail
    {
        get => Detail;
        set => Detail = value.As<TDetail>();
    }

    /// <summary>
    /// Gets or sets the detail metadata set associated with this instance.
    /// </summary>
    public TDetail Detail { get; set; } = detail ?? new TDetail();

    /// <summary>
    /// Returns the unique key identifying this instance.
    /// </summary>
    /// <returns>The identifier of the underlying <see cref="Detail"/> set, or <see langword="null"/> if not set.</returns>
    public virtual string Key()
    {
        return Detail?.Identifier;
    }

    /// <summary>
    /// Gets the strongly-typed data value associated with the specified metadata item name.
    /// </summary>
    /// <typeparam name="T">The expected return type of the data value.</typeparam>
    /// <param name="name">The name of the metadata item to retrieve.</param>
    /// <returns>The retrieved value cast to <typeparamref name="T"/>, or <see langword="default"/> if <see cref="Detail"/> is <see langword="null"/>.</returns>
    public T GetData<T>(string name)
    {
        return Detail == null ? default : Detail.GetData<T>(name, Scope);
    }

    /// <summary>
    /// Gets the data value associated with the specified metadata item name.
    /// </summary>
    /// <param name="name">The name of the metadata item to retrieve.</param>
    /// <returns>The retrieved value, or <see langword="null"/> if not found or if <see cref="Detail"/> is <see langword="null"/>.</returns>
    public object GetData(string name)
    {
        return Detail?.GetData(name, Scope);
    }

    /// <summary>
    /// Updates the <see cref="Detail"/> metadata set from the provided set, or reflects
    /// the current object's properties when <paramref name="detail"/> is <see langword="null"/>.
    /// </summary>
    /// <param name="detail">The source metadata set to apply. If <see langword="null"/>, metadata is generated from this instance.</param>
    /// <param name="onlyMetaAttributes">If <see langword="true"/>, only properties decorated with metadata attributes are reflected when generating metadata.</param>
    public void UpdateDetail(
        IBdoMetaSet detail = null,
        bool onlyMetaAttributes = true)
    {
        Detail ??= new TDetail();

        if (detail == null)
        {
            var meta = this.ToMeta(null, onlyMetaAttributes, false);
            var items = meta is IBdoMetaObject metaObj
                ? metaObj.Detail?.ToArray()
                : meta?.ToArray();

            detail = BdoData.NewSet(items);
        }

        Detail.Update(detail);
    }

    /// <summary>
    /// Updates this instance's properties from the current <see cref="Detail"/> metadata set.
    /// </summary>
    /// <param name="onlyMetaAttributes">If <see langword="true"/>, only properties decorated with metadata attributes are updated.</param>
    public void UpdateProperties(
        bool onlyMetaAttributes = true)
    {
        this.UpdateFromMeta(Detail, onlyMetaAttributes);
    }

    private bool _isDisposed = false;

    /// <summary>
    /// Releases unmanaged and, optionally, managed resources used by this instance.
    /// </summary>
    /// <param name="isDisposing"><see langword="true"/> to release both managed and unmanaged resources; <see langword="false"/> to release only unmanaged resources.</param>
    protected override void Dispose(bool isDisposing)
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;

        base.Dispose(isDisposing);
    }
}