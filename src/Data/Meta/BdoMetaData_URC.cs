using BindOpen.Logging;

namespace BindOpen.Data.Meta;

/// <summary>
/// This class represents a data element.
/// </summary>
public abstract partial class BdoMetaData : BdoObject, IBdoMetaData
{
    /// <summary>
    /// Updates this instance from the specified item.
    /// </summary>
    /// <param name="item">The item to update from.</param>
    /// <param name="areas">The areas to consider.</param>
    /// <param name="updateModes">The update modes to consider.</param>
    /// <param name="log">The log to populate.</param>
    public virtual void Update(
        object item,
        string[] areas = null,
        UpdateModes[] updateModes = null,
        IBdoLog log = null)
    {
        if (item is IBdoMetaData meta)
        {
            BdoMetaDataExtensions.Update(this, meta, areas, updateModes, log);
        }
    }
}
