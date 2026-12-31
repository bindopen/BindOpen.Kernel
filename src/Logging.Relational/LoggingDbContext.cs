using BindOpen.Data;
using BindOpen.Logging.Events;
using BindOpen.Logging.Execution;
using BindOpen.Logging.Logs;
using Microsoft.EntityFrameworkCore;

namespace BindOpen.Logging;

/// <summary>
/// Represents the logging data context.
/// </summary>
public partial class LoggingDbContext : DataDbContext
{
    /// <summary>
    /// The set of logs.
    /// </summary>
    public DbSet<LogDb> Logs { get; set; }

    /// <summary>
    /// The set of log events.
    /// </summary>
    public DbSet<LogEventDb> LogEvents { get; set; }

    /// <summary>
    /// The set of process executions.
    /// </summary>
    public DbSet<ProcessExecutionDb> ProcessExecutions { get; set; }

    /// <summary>
    /// Initializes a new instance with the given options.
    /// </summary>
    /// <param name="options">The data context options to consider.</param>
    public LoggingDbContext(DbContextOptions<DataDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Initializes a new instance with the given connection string.
    /// </summary>
    /// <param name="connectionString">The connection string to consider.</param>
    public LoggingDbContext(string connectionString) : base(connectionString)
    {
    }

    /// <summary>
    /// Configures the logging model.
    /// </summary>
    /// <param name="modelBuilder">The model builder to consider.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // delete cascade

        modelBuilder
            .Entity<LogDb>()
            .HasMany(e => e.Events)
            .WithOne(e => e.Log)
            .OnDelete(DeleteBehavior.ClientCascade);
    }
}
