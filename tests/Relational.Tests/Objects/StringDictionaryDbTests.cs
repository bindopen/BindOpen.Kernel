using BindOpen.Data.Objects;
using BindOpen.Data.Tests.Objects;
using DeepEqual.Syntax;
using NUnit.Framework;

namespace BindOpen.Relational.Tests.Objects;

/// <summary>
/// Verifies that string dictionaries are correctly persisted to the relational database.
/// </summary>
[TestFixture]
public class StringDictionaryDbTests
{
    private BdoStringDictionaryTests _dataTests;

    /// <summary>
    /// Performs one-time setup before any tests in this fixture are executed.
    /// </summary>
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _dataTests = new BdoStringDictionaryTests();
        _dataTests.OneTimeSetUp();
    }

    /// <summary>
    /// Inserts a string dictionary into the database.
    /// </summary>
    [Test]
    public void InsertTest()
    {
        if (_dataTests._dico == null)
        {
            _dataTests.Create1Test();
        }

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        dbContext.Upsert(_dataTests._dico);
        dbContext.SaveChanges();
    }

    /// <summary>
    /// Updates a string dictionary and verifies the persisted value matches the original.
    /// </summary>
    [Test]
    public void UpdateTest()
    {
        if (_dataTests._dico == null)
        {
            InsertTest();
        }

        var dico = _dataTests._dico;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        dico["value1"] = "newValue";
        dico.Add("test", "TITI");

        dbContext.Upsert(dico);
        dbContext.SaveChanges();

        var dicoDb = dbContext.GetStringDictionary(dico.Identifier).ToPoco<string>();
        Assert.That(dico.IsDeepEqual(dicoDb) == true, "Bad item storage");
    }

    /// <summary>
    /// Deletes a string dictionary and verifies it is removed from the database.
    /// </summary>
    [Test]
    public void DeleteTest()
    {
        if (_dataTests._dico == null)
        {
            InsertTest();
        }

        var dico = _dataTests._dico;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        dbContext.Delete(dico);
        dbContext.SaveChanges();

        var dicoDb = dbContext.GetExpression(dico.Identifier).ToPoco();
        Assert.That(dicoDb == null, "Bad item storage");
    }
}
