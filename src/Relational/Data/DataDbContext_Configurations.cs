using BindOpen.Data.Meta;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BindOpen.Data;

public partial class DataDbContext : DbContext
{
    /// <summary>
    /// Gets the configuration entity by its identifier, including related entities.
    /// </summary>
    /// <param name="identifier">The identifier to look for.</param>
    /// <returns>The configuration entity, or null if not found.</returns>
    public ConfigurationDb GetConfiguration(string identifier)
    {
        return Configurations
            .Include(q => q.Children)
            .Include(q => q.Description)
            .Include(q => q.MetaItems)
            .Include(q => q.Title)
            .FirstOrDefault(q => q.Identifier == identifier);
    }

    /// <summary>
    /// Inserts or updates a configuration entity from a poco.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The resulting configuration entity.</returns>
    public ConfigurationDb Upsert(IBdoConfiguration poco)
    {
        if (poco == null) return default;

        var dbItem = GetConfiguration(poco.Identifier);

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
    /// Deletes a configuration entity from the database.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <param name="removeItems">True to also remove the items of the configuration.</param>
    /// <returns>The poco, or null if none was provided.</returns>
    public IBdoConfiguration Delete(IBdoConfiguration poco, bool removeItems = true)
    {
        if (poco == null) return null;

        var dbItem = GetConfiguration(poco.Identifier);

        if (dbItem != null)
        {
            Remove(dbItem);
        }

        return poco;
    }
}
