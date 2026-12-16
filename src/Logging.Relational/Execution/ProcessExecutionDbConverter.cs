using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Helpers;
using BindOpen.Logging.Fluent;
using BindOpen.Logging.Process;

namespace BindOpen.Logging.Execution;

/// <summary>
/// This class represents a Db converter of process executions.
/// </summary>
public static class ProcessExecutionDbConverter
{
    /// <summary>
    /// Converts a process execution poco into a database entity.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The database entity object.</returns>
    public static ProcessExecutionDb ToDb(
        this IBdoProcessExecution poco,
        LoggingDbContext context)
    {
        if (poco == null) return null;

        ProcessExecutionDb dbItem = new();
        dbItem.UpdateFromPoco(poco, context);

        return dbItem;
    }

    /// <summary>
    /// Updates a process execution database entity from the given process execution poco.
    /// </summary>
    /// <typeparam name="T">The type of the database entity.</typeparam>
    /// <param name="dbItem">The database entity to update.</param>
    /// <param name="poco">The poco to consider.</param>
    /// <param name="context">The logging data context to consider.</param>
    /// <returns>The updated database entity.</returns>
    public static ProcessExecutionDb UpdateFromPoco<T>(
        this T dbItem,
        IBdoProcessExecution poco,
        LoggingDbContext context)
        where T : ProcessExecutionDb
    {
        if (dbItem == null) return null;

        if (poco == null) return dbItem;

        poco.Identifier ??= GlobalHelpers.NewGuid();

        dbItem.CustomStatus = poco.CustomStatus;
        dbItem.EndDate = poco.EndDate;
        dbItem.Identifier = poco.Identifier;
        dbItem.Location = poco.Location;
        dbItem.ProgressIndex = poco.ProgressIndex;
        dbItem.ProgressMax = poco.ProgressMax;
        dbItem.RestartDate = poco.RestartDate;
        dbItem.ResultLevel = poco.ResultLevel;
        dbItem.StartDate = poco.StartDate;
        dbItem.State = poco.State;
        dbItem.Status = poco.Status;

        return dbItem;
    }

    /// <summary>
    /// Converts a process execution database entity into a process execution poco.
    /// </summary>
    /// <param name="dbItem">The database entity to consider.</param>
    /// <returns>The poco object.</returns>
    public static IBdoProcessExecution ToPoco(
        this ProcessExecutionDb dbItem)
    {
        if (dbItem == null) return null;

        var poco = new BdoProcessExecution();

        poco
            .WithCustomStatus(dbItem.CustomStatus)
            .WithEndDate(dbItem.EndDate)
            .WithId(dbItem.Identifier)
            .WithLocation(dbItem.Location)
            .WithProgressIndex(dbItem.ProgressIndex)
            .WithProgressMax(dbItem.ProgressMax)
            .WithRestartDate(dbItem.RestartDate)
            .WithResultLevel(dbItem.ResultLevel)
            .WithStartDate(dbItem.StartDate)
            .WithState(dbItem.State)
            .WithStatus(dbItem.Status);

        return poco;
    }
}
