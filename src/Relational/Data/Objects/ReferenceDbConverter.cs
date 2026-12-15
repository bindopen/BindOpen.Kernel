using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;

namespace BindOpen.Data.Objects;

/// <summary>
/// This class represents a Db converter of references.
/// </summary>
public static class ReferenceDbConverter
{
    /// <summary>
    /// Converts a reference poco into a database entity one.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <param name="context">The database context to use.</param>
    /// <returns>The database entity object.</returns>
    public static ReferenceDb ToDb(
        this IBdoReference poco,
        DataDbContext context)
    {
        if (poco == null) return null;

        ReferenceDb dbItem = new();
        dbItem.UpdateFromPoco(poco, context);

        return dbItem;
    }

    /// <summary>
    /// Updates a reference database entity from a poco.
    /// </summary>
    /// <param name="dbItem">The database entity to update.</param>
    /// <param name="poco">The poco to consider.</param>
    /// <param name="context">The database context to use.</param>
    /// <returns>The updated database entity object.</returns>
    public static ReferenceDb UpdateFromPoco(
        this ReferenceDb dbItem,
        IBdoReference poco,
        DataDbContext context)
    {
        if (dbItem == null) return null;

        if (poco == null) return dbItem;

        poco.Identifier ??= GlobalHelpers.NewGuid();

        dbItem.Identifier = poco.Identifier;
        dbItem.Kind = poco.Kind;
        dbItem.MetaData = poco.MetaData.ToDb(context);

        // Expression

        dbItem.Expression = context?.Upsert(poco.Expression);
        if (dbItem.Expression != null)
        {
            dbItem.Expression.Reference = dbItem;
            dbItem.ExpressionId = dbItem.Expression.Identifier;
        }

        dbItem.MetaData = context?.Upsert(poco.MetaData);
        if (dbItem.MetaData != null)
        {
            dbItem.MetaData.Reference = dbItem;
            dbItem.MetaDataId = dbItem.MetaData.Identifier;
        }

        return dbItem;
    }

    /// <summary>
    /// Converts a reference database entity into a poco one.
    /// </summary>
    /// <param name="dbItem">The database entity to consider.</param>
    /// <returns>The poco object.</returns>
    public static IBdoReference ToPoco(
        this ReferenceDb dbItem)
    {
        if (dbItem == null) return null;

        BdoReference poco = new()
        {
            Identifier = dbItem.Identifier,
            Expression = dbItem.Expression.ToPoco(),
            Kind = dbItem.Kind,
            MetaData = dbItem.MetaData.ToPoco()
        };

        return poco;
    }
}
