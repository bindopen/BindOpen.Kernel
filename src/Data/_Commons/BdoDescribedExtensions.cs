using System.Collections.Generic;

namespace BindOpen.Data
{
    /// <summary>
    /// This interface defines an described data item.
    /// </summary>
    public static class BdoDescribedExtensions
    {
        /// <summary>
        /// Adds a description entry to the described object.
        /// </summary>
        /// <typeparam name="T">The type of the described object.</typeparam>
        /// <param name="obj">The described object.</param>
        /// <param name="item">The description entry to add.</param>
        /// <returns>Returns the object with the description entry added.</returns>
        public static T AddDescription<T>(
            this T obj,
            KeyValuePair<string, string> item)
            where T : IBdoDescribed
        {
            if (obj != null)
            {
                obj.Description ??= BdoData.NewDictionary<string>();
                obj.Description.Add(item);
            }

            return obj;
        }

        /// <summary>
        /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
        /// </summary>
        /// <param name="st">The st parameter.</param>
        /// <param name="obj">The obj parameter.</param>
        /// <param name="values">The values to consider.</param>
        public static T WithDescription<T>(
            this T obj,
            string st)
            where T : IBdoDescribed
        {
            obj?.Description = BdoData.NewDictionary<string>(st);

            return obj;
        }

        /// <summary>
        /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
        /// </summary>
        /// <param name="obj">The obj parameter.</param>
        /// <param name="pairs">The pairs parameter.</param>
        /// <param name="values">The values to consider.</param>
        public static T WithDescription<T>(
            this T obj,
            params KeyValuePair<string, string>[] pairs)
            where T : IBdoDescribed
        {
            obj?.Description = BdoData.NewDictionary<string>(pairs);

            return obj;
        }

        /// <summary>
        /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
        /// </summary>
        /// <param name="pairs">The pairs parameter.</param>
        /// <param name="obj">The obj parameter.</param>
        /// <param name="values">The values to consider.</param>
        public static T WithDescription<T>(
            this T obj,
            params (string Key, string Value)[] pairs)
            where T : IBdoDescribed
        {
            obj?.Description = BdoData.NewDictionary<string>(pairs);

            return obj;
        }
    }
}
