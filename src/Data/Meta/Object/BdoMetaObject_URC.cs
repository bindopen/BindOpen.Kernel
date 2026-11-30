using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging;

namespace BindOpen.Data.Meta
{
    /// <summary>
    /// This class represents a catalog el that is an el whose els are carriers.
    /// </summary>
    public partial class BdoMetaObject : BdoMetaData,
        IBdoMetaObject
    {
        /// <summary>
        /// Updates this instance from the specified reference set.
        /// </summary>
        /// <param name="refSet">The reference set to update from.</param>
        /// <param name="areas">The areas to consider.</param>
        /// <param name="updateModes">The update modes to consider.</param>
        /// <param name="log">The log to populate.</param>
        public void Update(
            ITBdoSet<IBdoMetaData> refSet,
            string[] areas = null,
            UpdateModes[] updateModes = null,
            IBdoLog log = null)
        {
            TBdoSetExtensions.Update(this, refSet, updateModes, areas, log);
        }
    }
}
