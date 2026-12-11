using BindOpen.Data.Objects;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BindOpen.Data;

public partial class DataDbContext : DbContext
{
    /// <summary>
    /// Gets the merger entity by its identifier.
    /// </summary>
    /// <param name="identifier">The identifier to look for.</param>
    /// <returns>The merger entity, or null if not found.</returns>
    public MergerDb GetMerger(string identifier)
    {
        return Mergers
            .FirstOrDefault(q => q.Identifier == identifier);
    }

    /// <summary>
    /// Inserts or updates a merger entity from a poco.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The resulting merger entity.</returns>
    public MergerDb Upsert(IBdoMerger poco)
    {
        if (poco == null) return default;

        var dbItem = GetMerger(poco.Identifier);

        if (dbItem == null)
        {
            dbItem = poco.ToDb();
            Add(dbItem);
        }
        else
        {
            dbItem.UpdateFromPoco(poco);
        }

        return dbItem;
    }
}
