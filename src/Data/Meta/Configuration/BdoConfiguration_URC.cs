using BindOpen.Data.Objects;
using BindOpen.Logging;
using System.Linq;

namespace BindOpen.Data.Meta
{
    /// <summary>
    /// This class represents a data item set.
    /// </summary>
    public partial class BdoConfiguration : BdoMetaSet, IBdoConfiguration
    {
        /// <summary>
        /// Updates this instance from the specified item.
        /// </summary>
        /// <param name="item">The item to update from.</param>
        /// <param name="areas">The areas to consider.</param>
        /// <param name="updateModes">The update modes to consider.</param>
        /// <param name="log">The log to populate.</param>
        public override void Update(
            object item,
            string[] areas = null,
            UpdateModes[] updateModes = null,
            IBdoLog log = null)
        {
            if (item is IBdoConfiguration config)
            {
                base.Update(item, areas, updateModes, log);

                // we update the children

                if (config._Children?.Count > 0)
                {
                    _children ??= BdoData.NewItemSet<IBdoConfiguration>();

                    _children?.Update(config._Children, areas, updateModes, log);
                }
            }
            else if (item is ITBdoSet<IBdoMetaData> set)
            {
                TBdoSetExtensions.Update(this, set, updateModes, areas, log);
            }
            else if (item is IBdoMetaData setItem)
            {
                TBdoSetExtensions.Update(this, setItem, updateModes, areas, log);
            }
        }
    }
}
