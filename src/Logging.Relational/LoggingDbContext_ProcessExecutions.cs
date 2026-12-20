using BindOpen.Data;
using BindOpen.Logging.Execution;
using BindOpen.Logging.Process;
using BindOpen.Logging.Relational.Logs;
using System.Linq;

namespace BindOpen.Logging;

public partial class LoggingDbContext : DataDbContext
{
    /// <summary>
    /// Gets the process execution with the specified identifier.
    /// </summary>
    /// <param name="identifier">The identifier of the process execution to consider.</param>
    /// <returns>The process execution, or a null reference if no such process execution is found.</returns>
    public ProcessExecutionDb GetProcessExecution(string identifier)
    {
        return ProcessExecutions
            .FirstOrDefault(q => q.Identifier == identifier);
    }

    /// <summary>
    /// Inserts or updates a process execution entity from the given poco.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The process execution entity, or a null reference if the poco is null.</returns>
    public ProcessExecutionDb Upsert(IBdoProcessExecution poco)
    {
        if (poco == null) return default;

        var dbItem = GetProcessExecution(poco.Identifier);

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
