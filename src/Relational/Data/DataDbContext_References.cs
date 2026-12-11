using BindOpen.Data.Objects;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BindOpen.Data;

public partial class DataDbContext : DbContext
{
    /// <summary>
    /// Gets the reference entity by its identifier, including its expression and meta data.
    /// </summary>
    /// <param name="identifier">The identifier to look for.</param>
    /// <returns>The reference entity, or null if not found.</returns>
    public ReferenceDb GetReference(string identifier)
    {
        return References
            .Include(q => q.Expression)
            .Include(q => q.MetaData)
            .FirstOrDefault(q => q.Identifier == identifier);
    }

    /// <summary>
    /// Inserts or updates a reference entity from a poco.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The resulting reference entity.</returns>
    public ReferenceDb Upsert(IBdoReference poco)
    {
        if (poco == null) return default;

        var dbItem = GetReference(poco.Identifier);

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
    /// Deletes a reference entity from the database.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The deleted reference poco.</returns>
    public IBdoReference Delete(IBdoReference poco)
    {
        if (poco == null) return null;

        var dbItem = GetReference(poco.Identifier);

        if (dbItem != null)
        {
            Remove(dbItem);
        }

        return poco;
    }
}
