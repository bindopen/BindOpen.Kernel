using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Helpers;
using BindOpen.Logging;
using BindOpen.Logging.Events;
using BindOpen.Logging.Execution;
using BindOpen.Logging.Logs;
using BindOpen.Logging.Relational.Logs;
using BindOpen.Data.Meta;
using System.Linq;
using BindOpen.Logging.Fluent;

namespace BindOpen.Logging.Relational.Logs;

/// <summary>
/// This class represents a Db converter of logs.
/// </summary>
public static class LogDbConverter
{
    /// <summary>
    /// Converts a log poco into a database entity.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The database entity object.</returns>
    public static LogDb ToDb(
        this IBdoCompleteLog poco,
        LoggingDbContext context)
    {
        if (poco == null) return null;

        LogDb dbItem = new();
        dbItem.UpdateFromPoco(poco, context);

        return dbItem;
    }

    /// <summary>
    /// Updates a log database entity from the given log poco.
    /// </summary>
    /// <typeparam name="T">The type of the database entity.</typeparam>
    /// <param name="dbItem">The database entity to update.</param>
    /// <param name="poco">The poco to consider.</param>
    /// <param name="context">The logging data context to consider.</param>
    /// <returns>The updated database entity.</returns>
    public static LogDb UpdateFromPoco<T>(
        this T dbItem,
        IBdoCompleteLog poco,
        LoggingDbContext context)
        where T : LogDb
    {
        if (dbItem == null) return null;

        if (poco == null) return dbItem;

        poco.Identifier ??= GlobalHelpers.NewGuid();

        dbItem.Description = poco.Description;
        dbItem.Identifier = poco.Identifier;
        dbItem.Name = poco.Name;
        dbItem.ResultCode = poco.ResultCode;
        dbItem.Title = poco.Title;

        if (context != null)
        {
            dbItem.Events ??= [];
            dbItem.Events.RemoveAll(q => poco._Events?.Any(p => p?.Identifier == q?.Identifier) != true);

            if (poco?._Events?.Count > 0)
            {
                foreach (var subItem in poco._Events)
                {
                    var dbSubItem = context.Upsert(subItem);

                    if (dbItem.Events.Any(p => p?.Identifier == dbSubItem?.Identifier) != true)
                    {
                        dbItem.Events.Add(dbSubItem);
                    }
                }
            }

            //dbItem.Detail = context.Upsert(poco.Detail);
            dbItem.ProcessExecution = context.Upsert(poco.Execution);
            dbItem.TaskConfiguration = context.Upsert(poco.TaskConfig);
        }

        return dbItem;
    }

    /// <summary>
    /// Converts a log database entity into a log poco.
    /// </summary>
    /// <param name="dbItem">The database entity to consider.</param>
    /// <returns>The poco object.</returns>
    public static IBdoCompleteLog ToPoco(
        this LogDb dbItem)
    {
        if (dbItem == null) return null;

        var poco = new BdoLog();

        poco
            .WithDescription(dbItem.Description)
            .WithDetail(dbItem.Detail.ToPoco())
            .WithExecution(dbItem.ProcessExecution.ToPoco())
            .WithEvents([.. dbItem.Events.Select(q => q.ToPoco())])
            .WithId(dbItem.Identifier)
            .WithName(dbItem.Name)
            .WithResultCode(dbItem.ResultCode)
            .WithTask(dbItem.TaskConfiguration.ToPoco())
            .WithTitle(dbItem.Title);

        return poco;
    }
}
