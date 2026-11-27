using BindOpen.Data.Schema;
using System;
using System.Linq;

namespace BindOpen.Data.Meta.Reflection
{
    /// <summary>
    /// This class represents a meta data.
    /// </summary>
    public static partial class BdoMetaDataExtensions
    {
        /// <summary>
        /// Gets information of the specified property.
        /// </summary>
        /// <param name="obj">The obj parameter.</param>
        /// <param name="attributeType">The attributeType parameter.</param>
        /// <param name="objectType">The object type to consider.</param>
        /// <param name="propertyName">The property name to consider.</param>
        /// <param name="attributeTypes"></param>
        /// <param name="attribute">The attribute to return.</param>
        public static object GetPropertyValue(
            this object obj,
            string propertyName,
            Type attributeType)
        {
            if (obj != null && propertyName != null)
            {
                var propertyInfo = obj.GetType().GetProperties().FirstOrDefault(q =>
                {
                    var schema = BdoData.NewSchema();
                    schema.UpdateFrom(q, attributeType);

                    return schema.Name.Equals(propertyName, StringComparison.OrdinalIgnoreCase);
                });

                return propertyInfo?.GetValue(obj);
            }

            return null;
        }
    }
}
