using BindOpen.Data.Meta;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BindOpen.Data;

public partial class DataDbContext : DbContext
{
    /// <summary>
    /// Gets the data element entity by its identifier, including related entities.
    /// </summary>
    /// <param name="identifier">The identifier to look for.</param>
    /// <returns>The data element entity, or null if not found.</returns>
    public MetaDataDb GetMetaData(string identifier)
    {
        var metaData = MetaDatas
            .Include(q => q.ClassReference)
            .Include(q => q.Reference)
            .Include(q => q.Schema)
            .Include(q => q.MetaItems)
            .FirstOrDefault(q => q.Identifier == identifier);

        return metaData;
    }

    /// <summary>
    /// Inserts or updates a data element entity from a poco.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The resulting data element entity.</returns>
    public MetaDataDb Upsert(IBdoMetaData poco)
    {
        if (poco == null) return default;

        var dbItem = GetMetaData(poco.Identifier);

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
    /// Deletes a data element entity from the database.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The poco, or null if none was provided.</returns>
    public IBdoMetaData Delete(IBdoMetaData poco)
    {
        if (poco == null) return null;

        var dbItem = GetMetaData(poco.Identifier);

        if (dbItem != null)
        {
            Remove(dbItem);
        }

        return poco;
    }
    //public static MetaDataDb GetMetaData(
    //    this DataDbContext context,
    //    string identifier)
    //{
    //    return context.MetaDatas
    //        .Include(q => q.ClassReference)
    //        .Include(q => q.Reference)
    //        .Include(q => q.Schema)
    //        .Include(q => q.Supers)
    //        .FirstOrDefault(q => q.Identifier == identifier);
    //}

    //public static MetaDataDb Upsert(
    //    this DataDbContext context,
    //    IBdoMetaData poco)
    //{
    //    if (context == null || poco?.Name == null) return default;

    //    var dbItem = context.GetMetaData(poco.Name);

    //    if (dbItem == null)
    //    {
    //        var dbItem = poco.ToDb(this);
    //        context.Add(dbItem);
    //    }
    //    else
    //    {
    //        dbItem.UpdateFromPoco(poco, this);
    //    }

    //    return dbItem;
    //}
}
