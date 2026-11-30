using BindOpen.Data.Objects;
using System.Xml.Linq;

namespace BindOpen.Data.Meta
{
    /// <summary>
    /// This class represents a meta data.
    /// </summary>
    public static partial class TBdoDictionaryExtensions
    {
        /// <summary>
        /// Converts this instance to a meta set.
        /// </summary>
        /// <param name="dictionary">The dictionary to convert.</param>
        /// <returns>Returns the meta set.</returns>
        public static TMetaSet ToMetaSet<TMetaSet, TItem>(
            this ITBdoDictionary<TItem> dictionary)
            where TMetaSet : class, IBdoMetaSet, new()
        {
            if (dictionary == null) return default;

            var set = BdoData.NewSet<TMetaSet>();

            foreach (var item in dictionary)
            {
                set.Add(item.Key, item.Value);
            }

            return set;
        }

        /// <summary>
        /// Converts this instance to a meta set.
        /// </summary>
        /// <param name="dictionary">The dictionary to convert.</param>
        /// <returns>Returns the meta set.</returns>
        public static IBdoMetaSet ToMetaSet<TItem>(
            this ITBdoDictionary<TItem> dictionary)
            => ToMetaSet<BdoMetaSet, TItem>(dictionary);

        /// <summary>
        /// Converts this instance to an HTML string.
        /// </summary>
        /// <param name="dictionary">The dictionary to convert.</param>
        /// <param name="className">The CSS class name to apply.</param>
        /// <returns>Returns the HTML string.</returns>
        public static string ToHtml<TItem>(
            this ITBdoDictionary<TItem> dictionary,
            string className = null)
        {
            if (dictionary == null) return "";

            var el = new XElement("table");

            if (!string.IsNullOrEmpty(className))
            {
                el.Add(new XAttribute("class", className));
            }

            foreach (var item in dictionary)
            {
                el.Add(
                    new XElement(
                        "tr",
                        new XElement("td", item.Key),
                        new XElement("td", item.Value)));
            }

            var html = el.ToString();
            return html;
        }
    }
}
