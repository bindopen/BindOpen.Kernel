using BindOpen.Data.Meta;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data
{
    /// <summary>
    /// This interface defines a named data.
    /// </summary>
    public static class IBdoDetailedExtensions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj">The obj parameter.</param>
        /// <param name="detail"></param>
        public static T WithDetail<T>(
            this T obj,
            IBdoMetaSet detail)
            where T : IBdoDetailed
        {
            obj?.Detail = detail;
            return obj;
        }

        // Flag

        /// <summary>
        /// 
        /// </summary>
        /// <param name="flagName">The flagName parameter.</param>
        /// <param name="detailed">The detailed parameter.</param>
        /// <param name="isAllocatable"></param>
        /// <returns></returns>
        public static bool GetFlagValue(
            this IBdoDetailed detailed,
            string flagName)
        {
            return detailed?.Detail?.GetData<bool?>(flagName) ?? false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj">The obj parameter.</param>
        /// <param name="detail"></param>
        public static IBdoMetaSet GetOrNewDetail(this IBdoDetailed obj)
        {
            return obj.Detail ??= BdoData.NewSet();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metas">The metas parameter.</param>
        /// <param name="obj">The obj parameter.</param>
        /// <param name="detail"></param>
        public static T WithDetailData<T>(
            this T obj,
            params IBdoMetaData[] metas)
            where T : IBdoDetailed
        {
            if (obj != null)
            {
                obj.GetOrNewDetail().Clear();
                obj.Detail.AddItems(metas);
            }
            return obj;
        }

        /// <summary>
        /// Adds a new value to this instance.
        /// </summary>
        /// <param name="obj">The obj parameter.</param>
        /// <param name="pairs">The value to add.</param>
        public static T WithDetail<T>(
            this T obj,
            params KeyValuePair<string, object>[] pairs)
            where T : IBdoDetailed
        {
            obj?.WithDetailData(pairs?.Select(q => BdoData.NewMeta(q.Key, q.Value)).ToArray());

            return obj;
        }

        /// <summary>
        /// Adds a new value to this instance with the specified key and text.
        /// </summary>
        /// <param name="pairs">The pairs parameter.</param>
        /// <param name="obj">The obj parameter.</param>
        /// <param name="text">The text to consider.</param>
        /// <returns>Returns the added data key value.</returns>
        public static T WithDetail<T>(
            this T obj,
            params (string Name, object Value)[] pairs)
            where T : IBdoDetailed
        {
            obj?.WithDetailData(pairs?.Select(q => BdoData.NewMeta(q.Name, q.Value)).ToArray());

            return obj;
        }

        /// <summary>
        /// Adds a new value to this instance with the specified key and text.
        /// </summary>
        /// <param name="pairs">The pairs parameter.</param>
        /// <param name="obj">The obj parameter.</param>
        /// <param name="text">The text to consider.</param>
        /// <returns>Returns the added data key value.</returns>
        public static T WithDetail<T>(
            this T obj,
            params (string Name, DataValueTypes ValueType, object Value)[] pairs)
            where T : IBdoDetailed
        {
            obj?.WithDetailData(pairs?.Select(q => BdoData.NewMeta(q.Name, q.ValueType, q.Value)).ToArray());

            return obj;
        }

        // Flag

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isFlag">The isFlag parameter.</param>
        /// <param name="flagName">The flagName parameter.</param>
        /// <param name="schema">The schema to consider.</param>
        /// <param name="isAllocatable"></param>
        /// <returns></returns>
        public static T SetFlagValue<T>(
            this T schema,
            string flagName,
            bool isFlag = true)
            where T : IBdoDetailed
        {
            schema?.GetOrNewDetail().Add(flagName, isFlag);

            return schema;
        }
    }
}
