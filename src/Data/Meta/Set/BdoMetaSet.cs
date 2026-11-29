using BindOpen.Data.Helpers;
using BindOpen.Logging;
using BindOpen.Scoping;
using System.Linq;

namespace BindOpen.Data.Meta
{
    /// <summary>
    /// This class represents a catalog el that is an el whose els are entities.
    /// </summary>
    public partial class BdoMetaSet : TBdoSet<IBdoMetaData>, IBdoMetaSet
    {
        // ------------------------------------------
        // CONVERTERS
        // ------------------------------------------

        #region Converters

        /// <summary>
        /// Converts from data element array.
        /// </summary>
        /// <param name="elems">The elems to consider.</param>
        public static explicit operator BdoMetaSet(IBdoMetaData[] elems)
        {
            return BdoData.NewSet(elems);
        }

        /// <summary>
        /// Converts from data element array.
        /// </summary>
        /// <param name="metaSet">The metaSet parameter.</param>
        /// <param name="elems">The elems to consider.</param>
        public static explicit operator IBdoMetaData[](BdoMetaSet metaSet)
        {
            return metaSet?.ToArray();
        }

        #endregion

        // --------------------------------------------------
        // PROPERTIES
        // --------------------------------------------------

        #region Properties

        /// <summary>
        /// The scope of the service.
        /// </summary>
        public IBdoScope Scope { get; set; }

        #endregion

        // --------------------------------------------------
        // CONSTRUCTORS
        // --------------------------------------------------

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BdoMetaSet class.
        /// </summary>
        public BdoMetaSet() : base()
        {
        }

        #endregion

        /// <summary>
        /// Returns the element with the specified name.
        /// </summary>
        public new IBdoMetaData this[string key]
        {
            get => Get(key);
            set
            {
                Insert(value.WithName(key));
            }
        }

        // ------------------------------------------
        // IReferenced Implementation
        // ------------------------------------------

        #region IReferenced

        /// <summary>
        /// 
        /// </summary>
        public override string Key() => Name;

        #endregion

        // ------------------------------------------
        // INamed Implementation
        // ------------------------------------------

        #region INamed

        /// <summary>
        /// 
        /// </summary>
        [BdoProperty("name")]
        public string Name { get; set; }

        #endregion

        // --------------------------------------------------
        // IBdoMetaSet Implementation
        // --------------------------------------------------

        #region IBdoMetaSet

        /// <summary>
        /// Returns the item object of this instance.
        /// </summary>
        /// <param name="index">The index parameter.</param>
        /// <param name="log">The log to populate.</param>
        /// <param name="scope">The scope to consider.</param>
        /// <param name="varSet">The variable element set to use.</param>
        /// <returns>Returns the items of this instance.</returns>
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
        /// Returns the item object of this instance.
        /// </summary>
        /// <param name="index">The index parameter.</param>
        /// <param name="log">The log to populate.</param>
        /// <param name="scope">The scope to consider.</param>
        /// <param name="varSet">The variable element set to use.</param>
        /// <returns>Returns the items of this instance.</returns>
        public Q GetData<Q>(
            int index,
            IBdoScope scope = null,
            IBdoMetaSet varSet = null,
            IBdoLog log = null)
        {
            var list = GetDataList(scope, varSet, log);
            var obj = list?.FirstOrDefault(q =>
                q is Q
                && q is IIndexed indexed
                && indexed.Index == index);
            if (obj == null)
            {
                obj = list?.GetAt(index);
                if (obj is not Q)
                    obj = default;
            }
            return (Q)obj;
        }

        ///// <summary>
        ///// Returns the item object of this instance.
        ///// </summary>
        ///// <param name="log">The log to populate.</param>
        ///// <param name="scope">The scope to consider.</param>
        ///// <param name="varSet">The variable element set to use.</param>
        ///// <returns>Returns the items of this instance.</returns>
        //private IList<object> GetDataList(
        //    IBdoScope scope = null,
        //    IBdoMetaSet varSet = null,
        //    IBdoLog log = null)
        //{
        //    return Items?
        //        .Select(q => q?.GetData(scope, varSet, log))
        //        .ToList();
        //}

        // Accessors --------------------------

        /// <summary>
        /// Returns a text node representing this instance.
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return string.Empty;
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
            var el = base.Clone().As<BdoMetaSet>();
            return el;
        }

        #endregion
    }
}
