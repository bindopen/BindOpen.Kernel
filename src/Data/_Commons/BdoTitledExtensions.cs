using System.Collections.Generic;

namespace BindOpen.Data
{
    /// <summary>
    /// This interface defines an described data item.
    /// </summary>
    public static class BdoTitledExtensions
    {
        /// <summary>
        /// Adds a title entry to the titled object.
        /// </summary>
        /// <typeparam name="T">The type of the titled object.</typeparam>
        /// <param name="obj">The titled object.</param>
        /// <param name="item">The title entry to add.</param>
        /// <returns>Returns the object with the title entry added.</returns>
        public static T AddTitle<T>(
            this T obj,
            KeyValuePair<string, string> item)
            where T : IBdoTitled
        {
            if (obj != null)
            {
                obj.Title ??= BdoData.NewDictionary<string>();
                obj.Title.Add(item);
            }

            return obj;
        }

        /// <summary>
        /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
        /// </summary>
        /// <param name="st">The st parameter.</param>
        /// <param name="obj">The obj parameter.</param>
        /// <param name="values">The values to consider.</param>
        public static T WithTitle<T>(
            this T obj,
            string st)
            where T : IBdoTitled
        {
            obj?.Title = BdoData.NewDictionary(st);

            return obj;
        }

        /// <summary>
        /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
        /// </summary>
        /// <param name="obj">The obj parameter.</param>
        /// <param name="pairs">The pairs parameter.</param>
        /// <param name="values">The values to consider.</param>
        public static T WithTitle<T>(
            this T obj,
            params KeyValuePair<string, string>[] pairs)
            where T : IBdoTitled
        {
            obj?.Title = BdoData.NewDictionary(pairs);

            return obj;
        }

        /// <summary>
        /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
        /// </summary>
        /// <param name="pairs">The pairs parameter.</param>
        /// <param name="obj">The obj parameter.</param>
        /// <param name="values">The values to consider.</param>
        public static T WithTitle<T>(
            this T obj,
            params (string Key, string Value)[] pairs)
            where T : IBdoTitled
        {
            obj?.Title = BdoData.NewDictionary(pairs);

            return obj;
        }
    }
}
