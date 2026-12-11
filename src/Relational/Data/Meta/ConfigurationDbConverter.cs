using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using System.Linq;

namespace BindOpen.Data.Meta;

/// <summary>
/// This class represents a IO converter of configurations.
/// </summary>
public static class ConfigurationDbConverter
{
    /// <summary>
    /// Converts a configuration poco into a database entity one.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <param name="context">The database context to use.</param>
    /// <returns>The database entity object.</returns>
    public static ConfigurationDb ToDb(
        this IBdoConfiguration poco,
        DataDbContext context)
    {
        if (poco == null) return null;

        ConfigurationDb db = new();
        db.UpdateFromPoco(poco, context);

        return db;
    }

    /// <summary>
    /// Updates a configuration database entity from a poco.
    /// </summary>
    /// <param name="dbItem">The database entity to update.</param>
    /// <param name="poco">The poco to consider.</param>
    /// <param name="context">The database context to use.</param>
    /// <returns>The updated database entity object.</returns>
    public static ConfigurationDb UpdateFromPoco(
        this ConfigurationDb dbItem,
        IBdoConfiguration poco,
        DataDbContext context)
    {
        if (poco == null) return dbItem;

        (dbItem as MetaSetDb).UpdateFromPoco(poco, context);

        dbItem.CreationDate = poco.CreationDate;
        dbItem.LastModificationDate = poco.LastModificationDate;
        dbItem.UsedItemIds = poco.UsedItemIds?.ToList();

        if (context != null)
        {
            dbItem.Children ??= [];
            dbItem.Children.RemoveAll(q => poco._Children?.Any(p => p?.Identifier == q?.Identifier) != true);

            if (poco?._Children?.Count > 0)
            {
                foreach (var subItem in poco._Children)
                {
                    context.Upsert(subItem);
                }
            }

            dbItem.Description = context.Upsert(poco.Description);
            dbItem.Title = context.Upsert(poco.Title);
        }

        return dbItem;
    }

    /// <summary>
    /// Converts a configuration database entity into a poco one.
    /// </summary>
    /// <param name="db">The database entity to consider.</param>
    /// <returns>The poco object.</returns>
    public static IBdoConfiguration ToPoco(this ConfigurationDb db)
    {
        if (db == null) return default;

        BdoConfiguration poco = [];

        poco.CreationDate = db.CreationDate;
        poco.LastModificationDate = db.CreationDate;
        poco.UsedItemIds = db.UsedItemIds?.Select(q => q).ToList();

        poco
            .WithTitle(db.Title.ToPoco<string>())
            .WithDescription(db.Description.ToPoco<string>())
            .WithChildren(db.Children?.Select(q => q.ToPoco()).ToArray())
            .AddItems([.. db.MetaItems.Select(q => q.ToPoco())]);

        return poco;
    }
}
