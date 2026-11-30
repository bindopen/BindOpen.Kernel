using BindOpen.Data.Helpers;
using System.Collections.Generic;

namespace BindOpen.Data
{
    /// <summary>
    /// This class represents a Db converter of key value pairs.
    /// </summary>
    public static class KeyValuePairDbConverter
    {
        /// <summary>
        /// Converts a key value pair poco into a database entity one.
        /// </summary>
        /// <typeparam name="TItem">The type of value to consider.</typeparam>
        /// <param name="poco">The poco to consider.</param>
        /// <returns>The database entity object.</returns>
        public static KeyValuePairDb ToDb<TItem>(
            this KeyValuePair<string, TItem> poco)
        {
            KeyValuePairDb dbItem = new();
            dbItem.UpdateFromPoco(poco);

            return dbItem;
        }

        /// <summary>
        /// Updates a key value pair database entity from a poco.
        /// </summary>
        /// <typeparam name="TItem">The type of value to consider.</typeparam>
        /// <param name="dbItem">The database entity to update.</param>
        /// <param name="poco">The poco to consider.</param>
        /// <returns>The updated database entity object.</returns>
        public static KeyValuePairDb UpdateFromPoco<TItem>(
            this KeyValuePairDb dbItem,
            KeyValuePair<string, TItem> poco)
        {
            if (dbItem == null) return null;

            var valueType = typeof(TItem).GetValueType();

            dbItem.Value = poco.Value.ToBdoString(valueType);
            dbItem.Key = poco.Key;

            return dbItem;
        }

        /// <summary>
        /// Converts a key value pair database entity into a poco one.
        /// </summary>
        /// <typeparam name="TItem">The type of value to consider.</typeparam>
        /// <param name="dbItem">The database entity to consider.</param>
        /// <returns>The poco object.</returns>
        public static KeyValuePair<string, TItem> ToPoco<TItem>(this KeyValuePairDb dbItem)
        {
            var valueType = typeof(TItem).GetValueType();

            TItem item = dbItem == null ? default : dbItem.Value.ToObject(valueType).As<TItem>();

            KeyValuePair<string, TItem> poco = new(dbItem?.Key, item);

            return poco;
        }
    }
}
