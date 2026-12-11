using BindOpen.Data.Meta;
using Microsoft.EntityFrameworkCore;

namespace BindOpen.Data;

public partial class DataDbContext : DbContext
{
    /// <summary>
    /// Inserts or updates a meta set as a data element entity from a poco.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The resulting data element entity.</returns>
    public MetaDataDb Upsert(IBdoMetaSet poco)
    {
        if (poco == null) return default;

        var dbItem = GetMetaData(poco.Identifier);

        if (dbItem == null)
        {
            dbItem = (poco as IBdoMetaData).ToDb(this);
            Add(dbItem);
        }
        else
        {
            dbItem.UpdateFromPoco(poco, this);
        }

        return dbItem;
    }
}
