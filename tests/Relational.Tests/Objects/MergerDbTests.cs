using BindOpen.Data.Objects;
using BindOpen.Data.Tests.Objects;
using DeepEqual.Syntax;
using NUnit.Framework;

namespace BindOpen.Relational.Tests.Objects;

/// <summary>
/// Verifies that <see cref="BdoMerger"/> instances are correctly persisted to the relational database.
/// </summary>
[TestFixture]
public class MergerDbTests
{
    private BdoMergerTests _dataTests;

    /// <summary>
    /// Performs one-time setup before any tests in this fixture are executed.
    /// </summary>
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _dataTests = new BdoMergerTests();
        _dataTests.OneTimeSetUp();
    }

    /// <summary>
    /// Inserts a merger and verifies the stored value matches the original.
    /// </summary>
    [Test]
    public void InsertTest()
    {
        if (_dataTests._merger == null)
        {
            _dataTests.Create1Test();
        }

        var merger = _dataTests._merger;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        dbContext.Upsert(merger);
        dbContext.SaveChanges();

        var mergerDb = dbContext.GetMerger(merger.Identifier).ToPoco();
        Assert.That(merger.IsDeepEqual(mergerDb) == true, "Bad item storage");
    }

    /// <summary>
    /// Updates a merger and verifies the persisted value matches the updated original.
    /// </summary>
    [Test]
    public void Update2Test()
    {
        if (_dataTests._merger == null)
        {
            InsertTest();
        }

        var merger = _dataTests._merger;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        var id = _dataTests._merger?.Identifier;
        _dataTests.Create2Test();
        _dataTests._merger.Identifier = id;

        dbContext.Upsert(merger);
        dbContext.SaveChanges();

        var mergerDb = dbContext.GetMerger(merger.Identifier).ToPoco();
        Assert.That(merger.IsDeepEqual(mergerDb) == true, "Bad item storage");
    }

    /// <summary>
    /// Updates a merger a second time and verifies the persisted value.
    /// </summary>
    [Test]
    public void Update3Test()
    {
        if (_dataTests._merger == null)
        {
            InsertTest();
        }

        var merger = _dataTests._merger;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        var id = _dataTests._merger?.Identifier;
        _dataTests.Create3Test();
        _dataTests._merger.Identifier = id;

        dbContext.Upsert(merger);
        dbContext.SaveChanges();


        var mergerDb = dbContext.GetMerger(merger.Identifier).ToPoco();
        Assert.That(merger.IsDeepEqual(mergerDb) == true, "Bad item storage");
    }

    /// <summary>
    /// Deletes a merger and verifies it is removed from the database.
    /// </summary>
    [Test]
    public void DeleteTest()
    {
        if (_dataTests._merger == null)
        {
            InsertTest();
        }

        var merger = _dataTests._merger;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        var dto = merger.ToDb();
        dbContext.Remove(dto);
        dbContext.SaveChanges();

        var mergerDb = dbContext.GetMerger(merger.Identifier).ToPoco();
        Assert.That(mergerDb == null, "Bad item storage");
    }
}
