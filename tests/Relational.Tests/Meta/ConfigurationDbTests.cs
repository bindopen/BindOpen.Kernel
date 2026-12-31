using BindOpen.Data.Meta;
using BindOpen.Data.Tests.Meta;
using DeepEqual.Syntax;
using NUnit.Framework;

namespace BindOpen.Relational.Tests.Meta;

/// <summary>
/// Verifies that <see cref="IBdoConfiguration"/> instances are correctly persisted to the relational database.
/// </summary>
[TestFixture]
public class ConfigurationDbTests
{
    private BdoConfigurationTests _dataTests;

    /// <summary>
    /// Performs one-time setup before any tests in this fixture are executed.
    /// </summary>
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _dataTests = new BdoConfigurationTests();
        _dataTests.OneTimeSetUp();
    }

    /// <summary>
    /// Inserts a configuration and verifies the stored value matches the original.
    /// </summary>
    [Test]
    public void InsertTest()
    {
        var config = _dataTests._config10;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        dbContext.Upsert(config);
        dbContext.SaveChanges();

        var configDb = dbContext.GetConfiguration(config.Identifier).ToPoco();

        config.WithDeepEqual(configDb)
            //.SkipDefault<IBdoMetaData>()
            .IgnoreProperty<IBdoMetaData>(x => x.Parent)
            .Assert();
    }

    /// <summary>
    /// Updates a configuration and verifies the persisted value matches the updated original.
    /// </summary>
    [Test]
    public void Update2Test()
    {
        if (_dataTests._config10a == null)
        {
            InsertTest();
        }

        var id = _dataTests._config10?.Identifier;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        var config = _dataTests._config10a;
        config.Identifier = id;

        dbContext.Upsert(config);
        dbContext.SaveChanges();

        var configDb = dbContext.GetConfiguration(config.Identifier).ToPoco();
        config.WithDeepEqual(configDb)
            //.SkipDefault<IBdoMetaData>()
            .IgnoreProperty<IBdoMetaData>(x => x.Parent)
            .Assert();
    }

    /// <summary>
    /// Updates a configuration a second time and verifies the persisted value.
    /// </summary>
    [Test]
    public void Update3Test()
    {
        if (_dataTests._config20 == null)
        {
            InsertTest();
        }

        var id = _dataTests._config10?.Identifier;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        var config = _dataTests._config20;
        config.Identifier = id;

        dbContext.Upsert(config);
        dbContext.SaveChanges();

        var configDb = dbContext.GetConfiguration(config.Identifier).ToPoco();
        config.WithDeepEqual(configDb)
            //.SkipDefault<IBdoMetaData>()
            .IgnoreProperty<IBdoMetaData>(x => x.Parent)
            .Assert();
    }

    /// <summary>
    /// Deletes a configuration and verifies it is removed from the database.
    /// </summary>
    [Test]
    public void DeleteTest()
    {
        if (_dataTests._config10 == null)
        {
            InsertTest();
        }

        var config = _dataTests._config10;

        using var dbContext = GlobalRelationalTestData.CreateDbContext();
        dbContext.Delete(config);
        dbContext.SaveChanges();

        var configDb = dbContext.GetConfiguration(config.Identifier).ToPoco();
        Assert.That(configDb == null, "Bad item storage");
    }
}
