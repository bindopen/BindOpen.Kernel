using BindOpen.Data.Assemblies;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BindOpen.Data;

public partial class DataDbContext : DbContext
{
    /// <summary>
    /// Gets the class reference entity by its identifier.
    /// </summary>
    /// <param name="identifier">The identifier to look for.</param>
    /// <returns>The class reference entity, or null if not found.</returns>
    public ClassReferenceDb GetClassReference(string identifier)
    {
        return ClassReferences
            .FirstOrDefault(q => q.Identifier == identifier);
    }

    /// <summary>
    /// Inserts or updates a class reference entity from a poco.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The resulting class reference entity.</returns>
    public ClassReferenceDb Upsert(IBdoClassReference poco)
    {
        if (poco == null) return default;

        var dbItem = GetClassReference(poco.Identifier);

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
