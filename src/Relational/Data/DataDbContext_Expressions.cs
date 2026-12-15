using BindOpen.Data.Objects;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BindOpen.Data;

public partial class DataDbContext : DbContext
{
    /// <summary>
    /// Gets the expression entity by its identifier, including its script word.
    /// </summary>
    /// <param name="identifier">The identifier to look for.</param>
    /// <returns>The expression entity, or null if not found.</returns>
    public ExpressionDb GetExpression(string identifier)
    {
        return Expressions
            .Include(q => q.Scriptword)
            .FirstOrDefault(q => q.Identifier == identifier);
    }

    /// <summary>
    /// Inserts or updates an expression entity from a poco.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The resulting expression entity.</returns>
    public ExpressionDb Upsert(IBdoExpression poco)
    {
        if (poco == null) return default;

        var dbItem = GetExpression(poco.Identifier);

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
    /// Deletes an expression entity from the database.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The deleted expression entity, or null if none was found.</returns>
    public ExpressionDb Delete(IBdoExpression poco)
    {
        if (poco == null) return null;

        var dbItem = GetExpression(poco.Identifier);

        if (dbItem != null)
        {
            Remove(dbItem);
        }

        return dbItem;
    }
}
