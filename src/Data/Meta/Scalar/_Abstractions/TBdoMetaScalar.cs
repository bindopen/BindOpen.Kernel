using BindOpen.Data.Meta;
using BindOpen.Data.Helpers;
using BindOpen.Logging;
using BindOpen.Scoping;

namespace BindOpen.Data.Meta
{
    /// <summary>
    /// This class represents a scalar meta that is an meta whose items are scalars.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the TBdoMetaScalar class.
    /// </remarks>
    /// <param name="name">The name to consider.</param>
    /// <param name="id">The ID to consider.</param>
    public class TBdoMetaScalar<TItem>(string name = null, string id = null) : BdoMetaScalar(name, id),
        ITBdoMetaScalar<TItem>
    {
        // --------------------------------------------------
        // CONSTRUCTORS
        // --------------------------------------------------

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the TBdoMetaScalar class.
        /// </summary>
        public TBdoMetaScalar() : this(null)
        {
        }

        #endregion

        // --------------------------------------------------
        // IBdoMetaScalar Implementation
        // --------------------------------------------------

        #region IBdoMetaScalar

        // Items ----------------------------

        /// <summary>
        /// Returns a text node representing this instance.
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return _data.ToBdoString(DataType.ValueType);
        }

        // Data ----------------------------

        /// <summary>
        /// Sets the data of this instance.
        /// </summary>
        /// <param name="obj">The data to set.</param>
        public void SetData(TItem obj)
        {
            base.SetData(obj);
        }

        /// <summary>
        /// Returns the item TItem of this instance.
        /// </summary>
        /// <param name="scope">The scope to consider.</param>
        /// <param name="varSet">The variable element set to use.</param>
        /// <param name="log">The log to populate.</param>
        /// <returns>Returns the item of this instance.</returns>
        public new TItem GetData(
            IBdoScope scope,
            IBdoMetaSet varSet,
            IBdoLog log = null)
        {
            return base.GetData<TItem>(scope, varSet, log);
        }

        /// <summary>
        /// Returns the item TItem at the specified index of this instance.
        /// </summary>
        /// <param name="index">The index to consider.</param>
        /// <param name="scope">The scope to consider.</param>
        /// <param name="varSet">The variable element set to use.</param>
        /// <param name="log">The log to populate.</param>
        /// <returns>Returns the item of this instance.</returns>
        public new TItem GetData(
            int index,
            IBdoScope scope,
            IBdoMetaSet varSet,
            IBdoLog log = null)
        {
            return base.GetData<TItem>(index, scope, varSet, log);
        }

        #endregion

        // --------------------------------------------------
        // CLONING
        // --------------------------------------------------

        #region Cloning

        /// <summary>
        /// Clones this instance.
        /// </summary>
        /// <returns>Returns a cloned instance.</returns>
        public override object Clone()
        {
            var scalarElement = base.Clone().As<BdoMetaScalar>();
            return scalarElement;
        }

        #endregion
    }
}
