using BindOpen.Data;
using BindOpen.Logging.Logs;
using BindOpen.Logging.Relational.Logs;
using System.Linq;

namespace BindOpen.Logging;

public partial class LoggingDbContext : DataDbContext
{
    /// <summary>
    /// Gets the log with the specified identifier.
    /// </summary>
    /// <param name="identifier">The identifier of the log to consider.</param>
    /// <returns>The log, or a null reference if no such log is found.</returns>
    public LogDb GetLog(string identifier)
    {
        return Logs
            .FirstOrDefault(q => q.Identifier == identifier);
    }

    /// <summary>
    /// Inserts or updates a log entity from the given poco.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The log entity, or a null reference if the poco is null.</returns>
    public LogDb Upsert(IBdoCompleteLog poco)
    {
        if (poco == null) return default;

        var dbItem = GetLog(poco.Identifier);

        if (dbItem == null)
        {
            dbItem = poco.ToDb(this);
            Add(dbItem);
        }
        else
        {
            dbItem.UpdateFromPoco(poco, this);
        }

        return dbItem;
    }
}
