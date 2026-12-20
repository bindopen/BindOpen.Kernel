namespace BindOpen.Data.Meta;

/// <summary>
/// Defines a BindOpen metadata object.
/// A meta-object represents a typed or composite object instance whose properties
/// are described by an underlying <see cref="IBdoMetaSet"/>.
/// </summary>
public interface IBdoMetaObject : IBdoMetaData, IBdoDetailed
{
    /// <summary>
    /// Gets or sets the property metadata with the specified key.
    /// </summary>
    /// <param name="key">The key of the property metadata.</param>
    /// <returns>The matching metadata element, or <see langword="null"/> if not found.</returns>
    IBdoMetaData this[string key] { get; set; }

    /// <summary>
    /// Synchronizes the underlying CLR object data with the metadata object's property items.
    /// </summary>
    /// <returns><see langword="true"/> if the object instance was created and hydrated; otherwise, <see langword="false"/>.</returns>
    bool UpdateObjectData();
}