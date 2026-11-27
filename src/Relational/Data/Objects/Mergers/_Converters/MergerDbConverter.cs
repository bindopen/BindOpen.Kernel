using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using System.Collections.Generic;

namespace BindOpen.Data;

/// <summary>
/// This class represents a Db converter of mergers.
/// </summary>
public static class MergerDbConverter
{
    /// <summary>
    /// Converts a merger poco into a database entity one.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The database entity object.</returns>
    public static MergerDb ToDb(
        this IBdoMerger poco)
    {
        if (poco == null) return null;

        MergerDb dbItem = new();
        dbItem.UpdateFromPoco(poco);

        return dbItem;
    }

    /// <summary>
    /// Updates a merger database entity from a poco.
    /// </summary>
    /// <param name="dbItem">The database entity to update.</param>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The updated database entity object.</returns>
    public static MergerDb UpdateFromPoco(
        this MergerDb dbItem,
        IBdoMerger poco)
    {
        if (dbItem == null) return null;

        if (poco == null) return dbItem;

        poco.Identifier ??= StringHelper.NewGuid();

        dbItem.Identifier = poco.Identifier;
        dbItem.AddedValues = poco.AddedValues == null ? null : new List<string>(poco.AddedValues);
        dbItem.RemovedValues = poco.RemovedValues == null ? null : new List<string>(poco.RemovedValues);

        return dbItem;
    }

    /// <summary>
    /// Converts a merger database entity into a poco one.
    /// </summary>
    /// <param name="dbItem">The database entity to consider.</param>
    /// <returns>The poco object.</returns>
    public static IBdoMerger ToPoco(this MergerDb dbItem)
    {
        if (dbItem == null) return null;

        BdoMerger poco = new()
        {
            Identifier = dbItem.Identifier,
            AddedValues = dbItem.AddedValues == null ? null : new List<string>(dbItem.AddedValues),
            RemovedValues = dbItem.RemovedValues == null ? null : new List<string>(dbItem.RemovedValues)
        };

        return poco;
    }
}
