using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using System.Linq;

namespace BindOpen.Data.Schema;

/// <summary>
/// This class represents a Db converter of schema sets.
/// </summary>
public static class SchemaSetDbConverter
{
    /// <summary>
    /// Converts a schema set poco into a database entity.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The database entity object.</returns>
    public static SchemaSetDb ToDb(
        this IBdoSchemaSet poco,
        DataDbContext context)
    {
        if (poco == null) return null;

        SchemaSetDb dbItem = new()
        {
            Name = poco.Name,
            Identifier = poco.Identifier,
            Items = poco.Items?.Select(q => q.ToDb(context)).ToList()
        };

        return dbItem;
    }

    /// <summary>
    /// Converts a schema set database entity to a poco one.
    /// </summary>
    /// <param name="dbItem">The database entity to consider.</param>
    /// <returns>The poco object.</returns>
    public static IBdoSchemaSet ToPoco(
        this SchemaSetDb dbItem)
    {
        if (dbItem == null) return null;

        BdoSchemaSet poco = new()
        {
            Name = dbItem.Name,
            Identifier = dbItem.Identifier
        };
        BdoSetExtensions.AddItems(poco, dbItem.Items?.Select(q => q.ToPoco()).ToArray());

        return poco;
    }
}
