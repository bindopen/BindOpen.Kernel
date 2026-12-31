using BindOpen.Data;
using Microsoft.EntityFrameworkCore;

namespace BindOpen.Relational.Tests;

/// <summary>
/// Provides a SQLite-backed <see cref="DataDbContext"/> used by the relational database tests.
/// </summary>
public class SqliteDataDbContext : DataDbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SqliteDataDbContext"/> class with the specified options.
    /// </summary>
    /// <param name="options">The context options.</param>
    public SqliteDataDbContext(DbContextOptions<DataDbContext> options) : base(options)
    {
        ChangeTracker.LazyLoadingEnabled = false;
        ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
    }

    private readonly string _connectionString;

    /// <summary>
    /// Initializes a new instance of the <see cref="SqliteDataDbContext"/> class using the specified connection string.
    /// </summary>
    /// <param name="connectionString">The SQLite connection string.</param>
    public SqliteDataDbContext(string connectionString) : base(connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>
    /// Builds the entity model by delegating to the base <see cref="DataDbContext"/> model configuration.
    /// </summary>
    /// <param name="modelBuilder">The builder that describes the model to be configured.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }

    /// <summary>
    /// Configures the context to use the SQLite database for testing.
    /// </summary>
    /// <param name="optionsBuilder">The options builder for the context.</param>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        optionsBuilder.UseSqlite(_connectionString);
    }
}
