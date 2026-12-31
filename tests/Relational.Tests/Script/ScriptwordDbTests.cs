using BindOpen.Data.Meta;
using BindOpen.Scoping.Script;
using BindOpen.Scoping.Tests.Script;
using DeepEqual.Syntax;
using NUnit.Framework;

namespace BindOpen.Relational.Tests.Script;

/// <summary>
/// Verifies that <see cref="BdoScriptword"/> instances are correctly persisted to the relational database.
/// </summary>
[TestFixture]
public class ScriptwordFromDbTests
{
    private BdoScriptwordTests _dataTests;

    /// <summary>
    /// Performs one-time setup before any tests in this fixture are executed.
    /// </summary>
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _dataTests = new BdoScriptwordTests();
        _dataTests.OneTimeSetUp();
    }

    /// <summary>
    /// Inserts a scriptword and verifies the stored value matches the original.
    /// </summary>
    [Test]
    public void InsertTest()
    {
        var word = _dataTests._scriptwordA;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        dbContext.Upsert(word);
        dbContext.SaveChanges();

        var wordFromDb = dbContext.GetScriptword(word.Identifier).ToPoco();
        wordFromDb.WithDeepEqual(word)
            .IgnoreProperty<IBdoMetaData>(x => x.Parent)
            .Assert();
    }

    /// <summary>
    /// Updates a scriptword and verifies the persisted value matches the updated original.
    /// </summary>
    [Test]
    public void Update2Test()
    {
        if (_dataTests._scriptwordA == null)
        {
            InsertTest();
        }

        var id = _dataTests._scriptwordA?.Identifier;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        var word = _dataTests._scriptwordA;
        word.Identifier = id;

        dbContext.Upsert(word);
        dbContext.SaveChanges();

        var wordFromDb = dbContext.GetMetaData(word.Identifier).ToPoco();
        wordFromDb.WithDeepEqual(word)
            .IgnoreProperty<IBdoMetaData>(x => x.Parent)
            .Assert();
    }

    /// <summary>
    /// Updates a scriptword a second time and verifies the persisted value.
    /// </summary>
    [Test]
    public void Update3Test()
    {
        if (_dataTests._scriptwordA == null)
        {
            InsertTest();
        }

        var id = _dataTests._scriptwordA?.Identifier;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        var word = _dataTests._scriptwordA;
        word.Identifier = id;

        dbContext.Upsert(word);
        dbContext.SaveChanges();

        var wordFromDb = dbContext.GetMetaData(word.Identifier).ToPoco();
        wordFromDb.WithDeepEqual(word)
            .IgnoreProperty<IBdoMetaData>(x => x.Parent)
            .Assert();
    }

    /// <summary>
    /// Deletes a scriptword and verifies it is removed from the database.
    /// </summary>
    [Test, DependsOnTest(nameof(InsertTest))]
    public void DeleteTest()
    {
        if (_dataTests._scriptwordA == null)
        {
            InsertTest();
        }

        var word = _dataTests._scriptwordA;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        var dbItem = word.ToDb(dbContext);
        dbContext.Remove(dbItem);
        dbContext.SaveChanges();

        var wordFromDb = dbContext.GetScriptword(word.Identifier).ToPoco();
        Assert.That(wordFromDb == null, "Bad item storage");
    }
}
