using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Data.Tests;
using BindOpen.Data.Tests.Fakes;
using BindOpen.Scoping.Tests;
using NUnit.Framework;
using System.IO;

namespace BindOpen.Dtos.Tests.Data.Meta;

/// <summary>
/// Contains unit tests for JSON serialization and deserialization of <see cref="MetaBinderFake"/>
/// instances via <see cref="ConfigurationDto"/> conversion and scope-based hydration.
/// </summary>
[TestFixture]
public class MetaBinderJsonTests
{
    private readonly string _filePath_json = DataTestData.WorkingFolder + "MetaBinder.json";

    private MetaBinderFake _binder;

    /// <summary>
    /// Cleans up any leftover JSON output file before any tests in this fixture are executed.
    /// </summary>
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        File.Delete(_filePath_json);
    }

    /// <summary>
    /// Validates that the specified <see cref="MetaBinderFake"/> instance is non-null and
    /// preserves its expected enumeration and nested entity property values.
    /// </summary>
    /// <param name="binder">The metadata binder instance to validate.</param>
    private static void Test(MetaBinderFake binder)
    {
        Assert.That(binder, Is.Not.Null, "The metadata binder instance cannot be null.");

        Assert.Multiple(() =>
        {
            Assert.That(binder.SubEnumValue, Is.EqualTo(AccessibilityLevels.Public), "Binder SubEnumValue mismatch.");
            Assert.That(binder.EntityFake?.StringValue, Is.EqualTo("_string"), "Nested EntityFake StringValue mismatch.");
        });
    }

    /// <summary>
    /// Verifies that a <see cref="MetaBinderFake"/> instance initializes properly with a populated
    /// <see cref="BinderClassFake"/> nested entity.
    /// </summary>
    [Test]
    public void CreateTest()
    {
        _binder = new MetaBinderFake()
        {
            EntityFake = new BinderClassFake()
            {
                EnumValue = AccessibilityLevels.Public,
                StringValue = "_string"
            }
        };

        Test(_binder);
    }

    /// <summary>
    /// Verifies that calling <c>UpdateDetail()</c> on <see cref="MetaBinderFake"/> produces a
    /// detail configuration that converts to a <see cref="ConfigurationDto"/> and saves cleanly to JSON.
    /// </summary>
    [Test]
    public void SaveJsonTest()
    {
        if (_binder == null)
        {
            CreateTest();
        }

        _binder.UpdateDetail();
        var isSaved = _binder.Detail.ToDto().SaveJson(_filePath_json);
        Assert.That(isSaved, Is.True, "Meta binder detail saving failed.");
    }

    /// <summary>
    /// Verifies that the saved JSON file loads back into a <see cref="ConfigurationDto"/>, converts to a
    /// configuration POCO, and hydrates a matching <see cref="MetaBinderFake"/>.
    /// </summary>
    [Test]
    public void LoadJsonTest()
    {
        if (_binder == null || !File.Exists(_filePath_json))
        {
            SaveJsonTest();
        }

        var config = JsonHelper.LoadJson<ConfigurationDto>(_filePath_json).ToPoco();
        var binder = ScopingTestData.Scope.NewMetaBinder<MetaBinderFake>(config);
        Test(binder);
    }
}