using BindOpen.Data.Meta;
using BindOpen.Logging.Logs;
namespace BindOpen.Data;

/// <summary>
/// This interface defines an updatable object by specifying the class of the object used for update.
/// </summary>
public interface IUpdatable
{
    /// <summary>
    /// Updates this object with the specified item.
    /// </summary>
    /// <param name="item">The item to consider.</param>
    /// <param name="updateModes">The update modes to consider.</param>
    /// <returns></returns>
    void Update(
        object item,
        UpdateModes[] updateModes = null);
}
