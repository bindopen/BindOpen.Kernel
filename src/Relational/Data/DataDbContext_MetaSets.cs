using BindOpen.Data.Meta;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BindOpen.Data;

public partial class DataDbContext : DbContext
{
    /// <summary>
    /// Gets the meta set entity by its identifier, including its items.
    /// </summary>
    /// <param name="identifier">The identifier to look for.</param>
    /// <returns>The meta set entity, or null if not found.</returns>
    public MetaSetDb GetMetaSet(string identifier)
    {
        return MetaSets
            .Include(q => q.MetaItems)
            .FirstOrDefault(q => q.Identifier == identifier);
    }

    /// <summary>
    /// Deletes a meta set entity from the database.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <param name="removeItems">True to also remove the items of the set.</param>
    /// <returns>The poco, or null if none was provided.</returns>
    public IBdoMetaSet Delete(IBdoMetaSet poco, bool removeItems = true)
    {
        if (poco == null) return null;

        var dbItem = GetMetaSet(poco.Identifier);

        if (dbItem != null)
        {
            if (removeItems)
            {
                if (poco.Items != null)
                {
                    foreach (var item in poco.Items)
                    {
                        Delete(item);
                    }
                }
            }

            Remove(dbItem);
        }

        return poco;
    }
}
