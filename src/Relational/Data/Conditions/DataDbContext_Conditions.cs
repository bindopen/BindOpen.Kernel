using BindOpen.Data.Conditions;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BindOpen.Data;

public partial class DataDbContext : DbContext
{
    /// <summary>
    /// Gets the condition entity by its identifier, including sub-conditions.
    /// </summary>
    /// <param name="identifier">The identifier to look for.</param>
    /// <returns>The condition entity, or null if not found.</returns>
    public ConditionDb GetCondition(string identifier)
    {
        return Conditions
            .Include(q => q.Conditions)
            .FirstOrDefault(q => q.Identifier == identifier);
    }

    /// <summary>
    /// Inserts or updates a condition entity from a poco.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The resulting condition entity.</returns>
    public ConditionDb Upsert(IBdoCondition poco)
    {
        if (poco == null) return default;

        var dbItem = GetCondition(poco.Identifier);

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
    /// Deletes a condition entity from the database.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The poco, or null if none was provided.</returns>
    public IBdoCondition Delete(IBdoCondition poco)
    {
        if (poco == null) return null;

        var dbItem = GetCondition(poco.Identifier);

        if (dbItem != null)
        {
            Remove(dbItem);
        }

        return poco;
    }
}
