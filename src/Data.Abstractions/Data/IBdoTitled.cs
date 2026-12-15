using BindOpen.Data.Objects;
namespace BindOpen.Data;

/// <summary>
/// This interface defines a globally titled data.
/// </summary>
public interface IBdoTitled
{
    /// <summary>
    /// The title of this object that is a string dictionary.
    /// </summary>
    IBdoDictionary<string> Title { get; set; }
}
