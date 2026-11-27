using System.Linq;

namespace BindOpen.Data.Schema;

/// <summary>
/// This class represents a Db converter of definitions.
/// </summary>
public static class DefinitionDbConverter
{
    /// <summary>
    /// Converts a definition poco into a database entity.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The database entity object.</returns>
    public static DefinitionDb ToDb(
        this IBdoDefinition poco,
        DataDbContext context) => poco.ToDb<DefinitionDb>(context);

    /// <summary>
    /// Converts a definition poco of the specified class into a database entity.
    /// </summary>
    /// <typeparam name="T">The type of definition database entity to consider.</typeparam>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The database entity object.</returns>
    public static T ToDb<T>(
        this IBdoDefinition poco,
        DataDbContext context)
        where T : DefinitionDb, new()
    {
        if (poco == null) return null;

        T dbItem = new()
        {
            CreationDate = poco.CreationDate ?? new(),
            Description = poco.Description.ToDb(context),
            Items = poco.Items == null ? null : poco.Items.Select(q => q.ToDb(context)).ToList(),
            LastModificationDate = poco.LastModificationDate ?? new(),
            Title = poco.Title.ToDb(context),
            UsedItemIds = poco.UsedItemIds == null ? null : poco.UsedItemIds.Select(q => q).ToList()
        };

        return dbItem;
    }

    /// <summary>
    /// Converts a definition database entity to a poco one.
    /// </summary>
    /// <param name="dbItem">The database entity to consider.</param>
    /// <returns>The poco object.</returns>
    public static IBdoDefinition ToPoco(
        this DefinitionDb dbItem) => dbItem.ToPoco<BdoDefinition>();

    /// <summary>
    /// Converts a definition database entity of the specified class to a poco one.
    /// </summary>
    /// <typeparam name="T">The type of definition database entity to consider.</typeparam>
    /// <param name="dbItem">The database entity to consider.</param>
    /// <returns>The poco object.</returns>
    public static T ToPoco<T>(
        this DefinitionDb dbItem)
        where T : IBdoDefinition, new()
    {
        if (dbItem == null) return default;

        T poco = new()
        {
            CreationDate = dbItem.CreationDate,
            LastModificationDate = dbItem.LastModificationDate,
            UsedItemIds = dbItem.UsedItemIds == null ? null : dbItem.UsedItemIds.Select(q => q).ToList()
        };

        TBdoSetExtensions.AddItems(poco
            .WithTitle(dbItem.Title.ToPoco<string>())
            .WithDescription(dbItem.Description.ToPoco<string>())
, dbItem.Items.Select(q => q.ToPoco()).ToArray());

        return poco;
    }
}
