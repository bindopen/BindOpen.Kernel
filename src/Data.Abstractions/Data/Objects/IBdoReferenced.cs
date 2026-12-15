namespace BindOpen.Data.Objects;

/// <summary>
/// This interface defines a referenced object.
/// </summary>
public interface IBdoReferenced
{
    /// <summary>
    /// The reference of this object.
    /// </summary>
    IBdoReference Reference { get; set; }
}
