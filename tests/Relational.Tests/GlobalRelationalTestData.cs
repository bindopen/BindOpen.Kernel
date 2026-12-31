using BindOpen.Data.Tests;

namespace BindOpen.Relational.Tests;

/// <summary>
/// Provides shared helpers for creating the SQLite database used by the relational tests.
/// </summary>
public static class GlobalRelationalTestData
{
    /// <summary>
    /// Gets the file path of the test database.
    /// </summary>
    public static string GetDbFilePath()
    {
        return DataTestData.WorkingFolder + "database.db";
    }

    /// <summary>
    /// Creates a new <see cref="SqliteDataDbContext"/> connected to the test database file.
    /// </summary>
    public static SqliteDataDbContext CreateDbContext()
    {
        var dbFilePath = GetDbFilePath();
        var dbContext = new SqliteDataDbContext($"Data Source={dbFilePath};");

        return dbContext;
    }
}
