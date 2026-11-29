using BindOpen.Data.Helpers;
using BindOpen.Logging;
using BindOpen.Scoping;
using System.Linq;

namespace BindOpen.Data.Meta
{
    /// <summary>
    /// This class represents a scalar meta that is an meta whose items are scalars.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the ScalarElement class.
    /// </remarks>
    /// <param name="name">The name to consider.</param>
    /// <param name="id">The ID to consider.</param>
    public partial class BdoMetaScalar(string name = null, string id = null) : BdoMetaData(name, "scalar_", id),
        IBdoMetaScalar
    {
        // --------------------------------------------------
        // CONSTRUCTORS
        // --------------------------------------------------

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the ScalarElement class.
        /// </summary>
        public BdoMetaScalar() : this(null)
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
        /// Returns the number of items of this instance.
        /// </summary>
        /// <param name="scope">The scope to consider.</param>
        /// <param name="varSet">The variable element set to use.</param>
        /// <param name="log">The log to populate.</param>
        /// <returns>Returns the number of items of this instance.</returns>
        public int Count(
            IBdoScope scope = null,
            IBdoMetaSet varSet = null,
            IBdoLog log = null)
        {
            var list = GetDataList(scope, varSet, log);
            return list.Count;
        }


        /// <summary>
        /// Returns the item TItem of this instance.
        /// </summary>
        /// <param name="varSet">The variable set used for rule evaluation.</param>
        /// <param name="log">The log to populate.</param>
        /// <param name="scope">The scope to consider.</param>
        /// <param name="metaSet">The variable meta set to use.</param>
        /// <returns>Returns the items of this instance.</returns>
        public override Q GetData<Q>(
            IBdoScope scope = null,
            IBdoMetaSet varSet = null,
            IBdoLog log = null)
        {
            var list = GetDataList<Q>(scope, varSet, log);
            if (list == null)
            {
                return default;
            }

            return list.FirstOrDefault();
        }

        /// <summary>
        /// Returns the item of this instance at the specified index.
        /// </summary>
        /// <param name="index">The index to consider.</param>
        /// <param name="scope">The scope to consider.</param>
        /// <param name="varSet">The variable element set to use.</param>
        /// <param name="log">The log to populate.</param>
        /// <returns>Returns the item of this instance.</returns>
        public object GetData(
            int index,
            IBdoScope scope = null,
            IBdoMetaSet varSet = null,
            IBdoLog log = null)
        {
            var obj = GetData<object>(index, scope, varSet, log); ;
            return obj;
        }

        /// <summary>
        /// Returns the item Q of this instance at the specified index.
        /// </summary>
        /// <param name="index">The index to consider.</param>
        /// <param name="scope">The scope to consider.</param>
        /// <param name="varSet">The variable element set to use.</param>
        /// <param name="log">The log to populate.</param>
        /// <returns>Returns the item of this instance.</returns>
        public Q GetData<Q>(
            int index,
            IBdoScope scope = null,
            IBdoMetaSet varSet = null,
            IBdoLog log = null)
        {
            var list = GetDataList<Q>(scope, varSet, log); ;
            var obj = list.GetAt(index);
            return obj;
        }

        #endregion
    }
}
