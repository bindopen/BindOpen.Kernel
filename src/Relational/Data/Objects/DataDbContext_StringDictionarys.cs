using BindOpen.Data.Objects;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BindOpen.Data;

public partial class DataDbContext : DbContext
{
    /// <summary>
    /// Gets the string dictionary entity by its identifier, including its values.
    /// </summary>
    /// <param name="identifier">The identifier to look for.</param>
    /// <returns>The string dictionary entity, or null if not found.</returns>
    public StringDictionaryDb GetStringDictionary(string identifier)
    {
        return StringDictionaries
            .Include(q => q.Values)
            .FirstOrDefault(q => q.Identifier == identifier);
    }

    /// <summary>
    /// Inserts or updates a string dictionary entity from a poco.
    /// </summary>
    /// <typeparam name="TItem">The type of value to consider.</typeparam>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The resulting string dictionary entity.</returns>
    public StringDictionaryDb Upsert<TItem>(ITBdoDictionary<TItem> poco)
    {
        if (poco == null) return default;

        var dbItem = GetStringDictionary(poco.Identifier);

        if (dbItem == null)
        {
            dbItem = poco.ToDb(this);
            Add(dbItem);
        }
        else
        {
            dbItem.UpdateFromPoco(poco, this);
        }

        return dbItem;
    }

    /// <summary>
    /// Deletes a string dictionary entity from the database.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The deleted string dictionary entity, or null if none was found.</returns>
    public StringDictionaryDb Delete(ITBdoDictionary<string> poco)
    {
        if (poco == null) return null;

        var dbItem = GetStringDictionary(poco.Identifier);

        if (dbItem != null)
        {
            Remove(dbItem);
        }

        return dbItem;
    }
}
