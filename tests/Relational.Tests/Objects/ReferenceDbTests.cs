using BindOpen.Data.Objects;
using BindOpen.Data.Tests.Objects;
using BindOpen.Scoping.Tests.Objects;
using DeepEqual.Syntax;
using NUnit.Framework;

namespace BindOpen.Relational.Tests.Objects;

/// <summary>
/// Verifies that <see cref="IBdoReference"/> instances are correctly persisted to the relational database.
/// </summary>
[TestFixture]
public class ReferenceDbTests
{
    private BdoReferenceTests _dataTests;
    private BdoScopingReferenceTests _scopingTests;

    /// <summary>
    /// Performs one-time setup before any tests in this fixture are executed.
    /// </summary>
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _dataTests = new BdoReferenceTests();
        _dataTests.OneTimeSetUp();

        _scopingTests = new BdoScopingReferenceTests();
        _scopingTests.OneTimeSetUp();
    }

    /// <summary>
    /// Inserts a reference and verifies the stored value matches the original.
    /// </summary>
    [Test]
    public void InsertTest()
    {
        if (_dataTests._reference == null)
        {
            _dataTests.Create1Test();
        }

        var reference = _dataTests._reference;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        dbContext.Upsert(reference);
        dbContext.SaveChanges();

        var referenceDb = dbContext.GetReference(reference.Identifier).ToPoco();
        Assert.That(reference.IsDeepEqual(referenceDb) == true, "Bad item storage");
    }

    /// <summary>
    /// Updates a reference and verifies the persisted value matches the updated original.
    /// </summary>
    [Test]
    public void Update2Test()
    {
        if (_dataTests._reference == null)
        {
            InsertTest();
        }

        var reference = _dataTests._reference;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        var id = _dataTests._reference?.Identifier;
        _dataTests.Create2Test();
        _dataTests._reference.Identifier = id;

        dbContext.Upsert(reference);
        dbContext.SaveChanges();

        var referenceDb = dbContext.GetReference(reference.Identifier).ToPoco();
        Assert.That(reference.IsDeepEqual(referenceDb) == true, "Bad item storage");
    }

    /// <summary>
    /// Updates a reference a second time and verifies the persisted value.
    /// </summary>
    [Test]
    public void Update3Test()
    {
        if (_dataTests._reference == null)
        {
            InsertTest();
        }

        var reference = _dataTests._reference;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        var id = _dataTests._reference?.Identifier;
        _scopingTests.Create3Test();
        _dataTests._reference.Identifier = id;

        dbContext.Upsert(reference);
        dbContext.SaveChanges();


        var referenceDb = dbContext.GetReference(reference.Identifier).ToPoco();
        Assert.That(reference.IsDeepEqual(referenceDb) == true, "Bad item storage");
    }

    /// <summary>
    /// Deletes a reference and verifies it is removed from the database.
    /// </summary>
    [Test]
    public void DeleteTest()
    {
        if (_dataTests._reference == null)
        {
            InsertTest();
        }

        var reference = _dataTests._reference;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        dbContext.Delete(reference);
        dbContext.SaveChanges();

        var referenceDb = dbContext.GetReference(reference.Identifier).ToPoco();
        Assert.That(referenceDb == null, "Bad item storage");
    }
}
