using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;

namespace BindOpen.Data.Schema;

/// <summary>
/// This class represents a rule converter.
/// </summary>
public static class SchemaRuleDbConverter
{
    /// <summary>
    /// Converts a schema rule poco into a database entity.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The database entity object.</returns>
    public static SchemaRuleDb ToDb(
        this IBdoSchemaRule poco,
        DataDbContext context)
    {
        if (poco == null) return null;

        var dbItem = new SchemaRuleDb()
        {
            Condition = poco.Condition.ToDb(context),
            GroupId = poco.GroupId,
            Identifier = poco.Identifier,
            Kind = poco.Kind,
            Reference = poco.Reference.ToDb(context),
            ResultCode = poco.ResultCode,
            ResultDescription = poco.ResultDescription,
            ResultEventLevel = poco.ResultEventLevel,
            ResultTitle = poco.ResultTitle,
            Value = BdoData.NewScalar(poco.Value).ToDb(context)
        };

        return dbItem;
    }

    /// <summary>
    /// Converts a schema rule database entity into a poco one.
    /// </summary>
    /// <param name="dbItem">The database entity to consider.</param>
    /// <returns>The poco object.</returns>
    public static IBdoSchemaRule ToPoco(this SchemaRuleDb dbItem)
    {
        if (dbItem == null) return null;

        var poco = new BdoSchemaRule()
        {
            Condition = dbItem.Condition.ToPoco(),
            GroupId = dbItem.GroupId,
            Kind = dbItem.Kind,
            Identifier = dbItem.Identifier,
            Reference = dbItem.Reference.ToPoco(),
            ResultCode = dbItem.ResultCode,
            ResultDescription = dbItem.ResultDescription,
            ResultEventLevel = dbItem.ResultEventLevel,
            ResultTitle = dbItem.ResultTitle,
            Value = dbItem.Value
        };

        return poco;
    }
}
