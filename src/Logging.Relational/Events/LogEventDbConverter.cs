using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Logging.Events;
using BindOpen.Logging.Fluent;
using BindOpen.Logging.Relational.Logs;

namespace BindOpen.Logging.Events;

/// <summary>
/// This class represents a Db converter of log events.
/// </summary>
public static class LogEventDbConverter
{
    /// <summary>
    /// Converts a log event poco into a database entity.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The database entity object.</returns>
    public static LogEventDb ToDb(
        this IBdoLogEvent poco,
        LoggingDbContext context)
    {
        if (poco == null) return null;

        LogEventDb dbItem = new();
        dbItem.UpdateFromPoco(poco, context);

        return dbItem;
    }

    /// <summary>
    /// Updates a log event database entity from the given log event poco.
    /// </summary>
    /// <typeparam name="T">The type of the database entity.</typeparam>
    /// <param name="dbItem">The database entity to update.</param>
    /// <param name="poco">The poco to consider.</param>
    /// <param name="context">The logging data context to consider.</param>
    /// <returns>The updated database entity.</returns>
    public static LogEventDb UpdateFromPoco<T>(
        this T dbItem,
        IBdoLogEvent poco,
        LoggingDbContext context)
        where T : LogEventDb
    {
        if (dbItem == null) return null;

        if (poco == null) return dbItem;

        poco.Identifier ??= GlobalHelpers.NewGuid();

        dbItem.CreationDate = poco.CreationDate;
        dbItem.Criticality = poco.Criticality;
        dbItem.Date = poco.Date;
        dbItem.Description = poco.Description;
        dbItem.Kind = poco.Kind;
        dbItem.Identifier = poco.Identifier;
        dbItem.LastModificationDate = poco.LastModificationDate;
        dbItem.LongDescription = poco.LongDescription;
        dbItem.Name = poco.Name;
        dbItem.Source = poco.Source;
        dbItem.ResultCode = poco.ResultCode;
        dbItem.Title = poco.Title;

        if (context != null)
        {
            //dbItem.Detail = context.Upsert(poco.Detail);
            dbItem.Log = context.Upsert(poco.Log);
        }

        return dbItem;
    }

    /// <summary>
    /// Converts a log event database entity into a log event poco.
    /// </summary>
    /// <param name="dbItem">The database entity to consider.</param>
    /// <returns>The poco object.</returns>
    public static IBdoLogEvent ToPoco(
        this LogEventDb dbItem)
    {
        if (dbItem == null) return null;

        var poco = new BdoLogEvent();

        poco
            .WithCreationDate(dbItem.CreationDate)
            .WithCriticality(dbItem.Criticality)
            .WithDescription(dbItem.Description)
            .WithDate(dbItem.Date)
            .WithDetail(dbItem.Detail.ToPoco())
            .WithKind(dbItem.Kind)
            .WithLastModificationDate(dbItem.LastModificationDate)
            .WithLog(dbItem.Log.ToPoco())
            .WithLongDescription(dbItem.LongDescription)
            .WithId(dbItem.Identifier)
            .WithName(dbItem.Name)
            .WithResultCode(dbItem.ResultCode)
            .WithSource(dbItem.Source)
            .WithTitle(dbItem.Title);

        return poco;
    }
}
