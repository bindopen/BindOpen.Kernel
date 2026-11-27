using BindOpen.Logging;
using BindOpen.Scoping;
using System.Collections.Generic;

namespace BindOpen.Data.Meta
{
    /// <summary>
    /// This class represents a data element set.
    /// </summary>
    public partial class BdoMetaObject : BdoMetaData,
        IBdoMetaObject
    {
        /// <summary>
        /// Returns the specified item of this instance.
        /// </summary>
        /// <param name="key">The key to consider.</param>
        /// <returns>Returns the item of this instance.</returns>
        public IBdoMetaObject Object(
            string key = null)
            => Get<IBdoMetaObject>(key);

        /// <summary>
        /// Returns the specified item of this instance.
        /// </summary>
        /// <param name="index">The index to consider.</param>
        /// <returns>Returns the item of this instance.</returns>
        public IBdoMetaObject Object(
            int index)
            => Get<IBdoMetaObject>(index);

        /// <summary>
        /// Returns the specified item of this instance.
        /// </summary>
        /// <param name="key">The key to consider.</param>
        /// <returns>Returns the item of this instance.</returns>
        public IBdoMetaScalar Scalar(
            string key = null)
            => Get<IBdoMetaScalar>(key);

        /// <summary>
        /// Returns the specified item of this instance.
        /// </summary>
        /// <param name="index">The index to consider.</param>
        /// <returns>Returns the item of this instance.</returns>
        public IBdoMetaScalar Scalar(
            int index)
            => Get<IBdoMetaScalar>(index);

        /// <summary>
        /// Returns the specified item of this instance.
        /// </summary>
        /// <param name="key">The key to consider.</param>
        /// <returns>Returns the item of this instance.</returns>
        public IBdoMetaSet Composite(
            string key = null)
            => Get<IBdoMetaSet>(key);

        /// <summary>
        /// Returns the specified item of this instance.
        /// </summary>
        /// <param name="index">The index to consider.</param>
        /// <returns>Returns the item of this instance.</returns>
        public IBdoMetaSet Composite(
            int index)
            => Get<IBdoMetaSet>(index);

        // Data

        /// <summary>
        /// 
        /// </summary>
        /// <param name="varSet">The variable set used for rule evaluation.</param>
        /// <param name="key">The key parameter.</param>
        /// <param name="elementSet"></param>
        /// <param name="scope"></param>
        /// <param name="metaSet"></param>
        /// <param name="log">The BindOpen log used for tracking.</param>
        /// <returns></returns>
        public IList<object> GetDataList(
            string key,
            IBdoScope scope = null,
            IBdoMetaSet varSet = null,
            IBdoLog log = null)
        {
            var meta = this[key];
            if (meta is IBdoMetaScalar metaScalar)
                return metaScalar.GetDataList(scope, varSet, log);

            return default;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="varSet">The variable set used for rule evaluation.</param>
        /// <param name="key">The key parameter.</param>
        /// <typeparam name="Q"></typeparam>
        /// <param name="elementSet"></param>
        /// <param name="scope"></param>
        /// <param name="metaSet"></param>
        /// <param name="log">The BindOpen log used for tracking.</param>
        /// <returns></returns>
        public IList<Q> GetDataList<Q>(
            string key,
            IBdoScope scope = null,
            IBdoMetaSet varSet = null,
            IBdoLog log = null)
        {
            var meta = this[key];
            if (meta is IBdoMetaScalar metaScalar)
                return metaScalar.GetDataList<Q>(scope, varSet, log);

            return default;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="varSet">The variable set used for rule evaluation.</param>
        /// <param name="key">The key parameter.</param>
        /// <param name="element"></param>
        /// <param name="scope"></param>
        /// <param name="metaSet"></param>
        /// <param name="log">The BindOpen log used for tracking.</param>
        /// <returns></returns>
        public object GetData(
            string key,
            IBdoScope scope = null,
            IBdoMetaSet varSet = null,
            IBdoLog log = null)
        {
            var meta = this[key];
            if (meta is IBdoMetaObject metaObject)
                return metaObject.GetData(scope, varSet, log);
            else if (meta is IBdoMetaScalar metaScalar)
                return metaScalar.GetData(scope, varSet, log);
            else if (meta is IBdoMetaSet metaSet)
                return metaSet.GetData(scope, varSet, log);

            return default;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="varSet">The variable set used for rule evaluation.</param>
        /// <param name="index">The index parameter.</param>
        /// <param name="element"></param>
        /// <param name="scope"></param>
        /// <param name="metaSet"></param>
        /// <param name="log">The BindOpen log used for tracking.</param>
        /// <returns></returns>
        public object GetData(
            int index,
            IBdoScope scope = null,
            IBdoMetaSet varSet = null,
            IBdoLog log = null)
        {
            var meta = this[index];
            if (meta is IBdoMetaObject metaObject)
                return metaObject.GetData(scope, varSet, log);
            else if (meta is IBdoMetaScalar metaScalar)
                return metaScalar.GetData(scope, varSet, log);
            else if (meta is IBdoMetaSet metaSet)
                return metaSet.GetData(scope, varSet, log);

            return default;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="varSet">The variable set used for rule evaluation.</param>
        /// <param name="key">The key parameter.</param>
        /// <param name="elementSet"></param>
        /// <param name="scope"></param>
        /// <param name="metaSet"></param>
        /// <param name="log">The BindOpen log used for tracking.</param>
        /// <returns></returns>
        public Q GetData<Q>(
            string key,
            IBdoScope scope = null,
            IBdoMetaSet varSet = null,
            IBdoLog log = null)
        {
            var meta = this[key];
            if (meta is IBdoMetaObject metaObject)
                return metaObject.GetData<Q>(scope, varSet, log);
            else if (meta is IBdoMetaScalar metaScalar)
                return metaScalar.GetData<Q>(scope, varSet, log);

            return default;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="varSet">The variable set used for rule evaluation.</param>
        /// <param name="index">The index parameter.</param>
        /// <param name="elementSet"></param>
        /// <param name="scope"></param>
        /// <param name="metaSet"></param>
        /// <param name="log">The BindOpen log used for tracking.</param>
        /// <returns></returns>
        public Q GetData<Q>(
            int index,
            IBdoScope scope = null,
            IBdoMetaSet varSet = null,
            IBdoLog log = null)
        {
            var meta = this[index];
            if (meta is IBdoMetaObject metaObject)
                return metaObject.GetData<Q>(scope, varSet, log);
            else if (meta is IBdoMetaScalar metaScalar)
                return metaScalar.GetData<Q>(scope, varSet, log);

            return default;
        }
    }
}

