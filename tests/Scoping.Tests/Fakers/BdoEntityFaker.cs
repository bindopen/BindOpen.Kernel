using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Data.Tests;
using Bogus;
using System.Dynamic;

namespace BindOpen.Scoping.Tests.Fakers;

/// <summary>
/// This class provides factory methods to generate randomized data and meta-objects
/// for testing BdoEntities.
/// </summary>
public static class BdoEntityFaker
{
    /// <summary>
    /// The file path of the XML test data file used for BdoEntity tests.
    /// </summary>
    public static readonly string XmlFilePath = DataTestData.WorkingFolder + "Entity.xml";

    /// <summary>
    /// The file path of the JSON test data file used for BdoEntity tests.
    /// </summary>
    public static readonly string JsonFilePath = DataTestData.WorkingFolder + "Entity.json";

    /// <summary>
    /// Generates a randomized set of entity data using the Bogus library.
    /// </summary>
    /// <returns>A dynamic ExpandoObject containing entity properties.</returns>
    public static dynamic NewData()
    {
        var f = new Faker();
        dynamic b = new ExpandoObject();

        b.boolValue = f.Random.Bool();
        b.intValue = f.Random.Int(1, 800);
        b.enumValue = AccessibilityLevels.Private;
        b.stringValue = f.Lorem.Word();

        return b;
    }

    /// <summary>
    /// Creates a new configuration.
    /// </summary>
    /// <param name="data">The dynamic data source. If null, fresh data is generated.</param>
    /// <returns>An IBdoMetaObject configured for a test entity.</returns>
    public static IBdoConfiguration NewConfig(dynamic data = null)
    {
        data ??= NewData();

        // We define the meta-object as an Entity extension
        var meta = BdoData.NewConfig(
                BdoData.NewScalar("boolValue", data.boolValue as bool?),
                BdoData.NewScalar("enumValue", data.enumValue as AccessibilityLevels?),
                BdoData.NewScalar("intValue", data.intValue as int?),
                BdoData.NewScalar("stringValue", data.stringValue as string),

                // Demonstration of a nested MetaSet for grouped properties
                BdoData.NewSet("inputs",
                BdoData.NewScalar("bool1", data.boolValue as bool?),
                BdoData.NewScalar("int1", (int)data.intValue))
            )
            .WithDataType(BdoExtensionKinds.Entity, "scoping.tests$testEntity");

        return meta;
    }
}