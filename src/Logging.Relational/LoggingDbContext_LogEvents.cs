using BindOpen.Data;
using BindOpen.Logging.Events;
using BindOpen.Logging.Relational.Logs;
using System.Linq;

namespace BindOpen.Logging;

public partial class LoggingDbContext : DataDbContext
{
    /// <summary>
    /// Gets the log event with the specified identifier.
    /// </summary>
    /// <param name="identifier">The identifier of the log event to consider.</param>
    /// <returns>The log event, or a null reference if no such log event is found.</returns>
    public LogEventDb GetLogEvent(string identifier)
    {
        return LogEvents
            .FirstOrDefault(q => q.Identifier == identifier);
    }

    /// <summary>
    /// Inserts or updates a log event entity from the given poco.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The log event entity, or a null reference if the poco is null.</returns>
    public LogEventDb Upsert(IBdoLogEvent poco)
    {
        if (poco == null) return default;

        var dbItem = GetLogEvent(poco.Identifier);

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
