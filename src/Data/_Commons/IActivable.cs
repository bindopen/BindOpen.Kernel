namespace BindOpen.Data;

/// <summary>
/// This interface defines an object that can be activable.
/// </summary>
public interface IActivable
{
    /// <summary>
    /// Gets or sets a value indicating whether the object is active.
    /// </summary>
    bool IsActive { get; set; }
}