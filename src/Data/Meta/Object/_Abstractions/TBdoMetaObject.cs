using BindOpen.Data.Meta;
using BindOpen.Logging;
using BindOpen.Scoping;

namespace BindOpen.Data.Meta
{
    /// <summary>
    /// This class represents a catalog el that is an el whose els are carriers.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the CollectionElement class.
    /// </remarks>
    /// <param name="namePreffix">The namePreffix parameter.</param>
    /// <param name="name">The name to consider.</param>
    /// <param name="id">The ID to consider.</param>
    public partial class TBdoMetaObject<TItem>(
        string name = null,
        string namePreffix = "object_",
        string id = null) :
        BdoMetaObject(name, namePreffix, id),
        ITBdoMetaObject<TItem>
    {
        // --------------------------------------------------
        // CONSTRUCTORS
        // --------------------------------------------------

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the CollectionElement class.
        /// </summary>
        public TBdoMetaObject() : this(null)
        {
        }

        #endregion

        // ------------------------------------------
        // TBdoMetaObject Implementation
        // ------------------------------------------

        #region TBdoMetaObject

        /// <summary>
        /// Sets the data of this instance.
        /// </summary>
        /// <param name="obj">The item to set as the data of this instance.</param>
        public void SetData(TItem obj)
        {
            base.SetData(obj);
        }

        /// <summary>
        /// Returns the item of this instance.
        /// </summary>
        /// <param name="scope">The scope to consider.</param>
        /// <param name="varSet">The variable set used for rule evaluation.</param>
        /// <param name="log">The log to populate.</param>
        /// <returns>Returns the item of this instance.</returns>
        public new TItem GetData(
            IBdoScope scope,
            IBdoMetaSet varSet,
            IBdoLog log = null)
        {
            return base.GetData<TItem>(scope, varSet, log);
        }

        #endregion
    }
}
