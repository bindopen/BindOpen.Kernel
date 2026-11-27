using DeepEqual.Syntax;
using NUnit.Framework;

namespace BindOpen.Data.Assemblies;

/// <summary>
/// Verifies that <see cref="IBdoClassReference"/> instances are correctly persisted to the relational database.
/// </summary>
[TestFixture, Order(304)]
public class ClassReferenceDbTests
{
    private BdoClassReferenceTests _dataTests;

    /// <summary>
    /// Performs one-time setup before any tests in this fixture are executed.
    /// </summary>
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _dataTests = new BdoClassReferenceTests();
        _dataTests.OneTimeSetUp();
    }

    /// <summary>
    /// Inserts a class reference and verifies the stored value matches the original.
    /// </summary>
    [Test, Order(1)]
    public void InsertTest()
    {
        _dataTests.Create1Test();
        var reference = _dataTests._classRef1;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        dbContext.Upsert(reference);
        dbContext.SaveChanges();

        var referenceDb = dbContext.GetClassReference(reference.Identifier).ToPoco();

        var deepEq = reference.WithDeepEqual(referenceDb);
        deepEq.Assert();
    }

    /// <summary>
    /// Updates an existing class reference and verifies the persisted value.
    /// </summary>
    [Test, Order(2)]
    public void UpdateTest()
    {
        if (_dataTests._classRef1 == null)
        {
            InsertTest();
        }

        _dataTests.Create2Test();
        var reference = _dataTests._classRef2;
        var id = _dataTests._classRef1?.Identifier;
        _dataTests._classRef2.Identifier = id;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        dbContext.Upsert(reference);
        dbContext.SaveChanges();

        var referenceDb = dbContext.GetClassReference(reference.Identifier).ToPoco();

        var deepEq = reference.WithDeepEqual(referenceDb);
        deepEq.Assert();
    }

    /// <summary>
    /// Deletes a class reference and verifies it is removed from the database.
    /// </summary>
    [Test, Order(4)]
    public void DeleteTest()
    {
        if (_dataTests._classRef1 == null)
        {
            InsertTest();
        }

        var reference = _dataTests._classRef1;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        var dto = reference.ToDb();
        dbContext.Remove(dto);
        dbContext.SaveChanges();

        var referenceDb = dbContext.GetClassReference(reference.Identifier).ToPoco();
        Assert.That(referenceDb == null, "Bad item storage");
    }
}
