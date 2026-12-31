using BindOpen.Data.Objects;
using BindOpen.Data.Tests.Objects;
using BindOpen.Scoping.Tests.Objects;
using DeepEqual.Syntax;
using NUnit.Framework;

namespace BindOpen.Relational.Tests.Objects;

/// <summary>
/// Verifies that <c>IBdoExpression</c> instances are correctly persisted to the relational database.
/// </summary>
[TestFixture]
public class ExpressionDbTests
{
    private BdoExpressionTests _dataTests;
    private BdoScopingExpressionTests _scopingTests;

    /// <summary>
    /// Performs one-time setup before any tests in this fixture are executed.
    /// </summary>
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _dataTests = new BdoExpressionTests();
        _dataTests.OneTimeSetUp();

        _scopingTests = new BdoScopingExpressionTests();
        _scopingTests.OneTimeSetUp();
    }

    /// <summary>
    /// Inserts an expression and verifies the stored value matches the original.
    /// </summary>
    [Test]
    public void InsertTest()
    {
        if (_dataTests._exp == null)
        {
            _dataTests.Create1Test();
        }

        var exp = _dataTests._exp;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        dbContext.Upsert(exp);
        dbContext.SaveChanges();

        var expDb = dbContext.GetExpression(exp.Identifier).ToPoco();
        Assert.That(exp.IsDeepEqual(expDb) == true, "Bad item storage");
    }

    /// <summary>
    /// Updates an expression and verifies the persisted value matches the updated original.
    /// </summary>
    [Test]
    public void Update2Test()
    {
        if (_dataTests._exp == null)
        {
            InsertTest();
        }

        var id = _dataTests._exp?.Identifier;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        _dataTests.Create2Test();
        var exp = _dataTests._exp;
        exp.Identifier = id;

        dbContext.Upsert(exp);
        dbContext.SaveChanges();

        var expDb = dbContext.GetExpression(exp.Identifier).ToPoco();
        Assert.That(exp.IsDeepEqual(expDb) == true, "Bad item storage");
    }

    /// <summary>
    /// Updates an expression a second time and verifies the persisted value.
    /// </summary>
    [Test]
    public void Update3Test()
    {
        if (_dataTests._exp == null)
        {
            InsertTest();
        }

        var id = _dataTests._exp?.Identifier;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        _scopingTests.Create3Test();
        var exp = _dataTests._exp;
        exp.Identifier = id;

        dbContext.Upsert(exp);
        dbContext.SaveChanges();


        var expDb = dbContext.GetExpression(exp.Identifier).ToPoco();
        Assert.That(exp.IsDeepEqual(expDb) == true, "Bad item storage");
    }

    /// <summary>
    /// Deletes an expression and verifies it is removed from the database.
    /// </summary>
    [Test, DependsOnTest(nameof(InsertTest))]
    public void DeleteTest()
    {
        if (_dataTests._exp == null)
        {
            InsertTest();
        }

        var exp = _dataTests._exp;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        dbContext.Delete(exp);
        dbContext.SaveChanges();

        var expDb = dbContext.GetExpression(exp.Identifier).ToPoco();
        Assert.That(expDb == null, "Bad item storage");
    }
}
