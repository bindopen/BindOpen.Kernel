using System;
using System.Linq;

namespace BindOpen.Data.Meta;

/// <summary>
/// This class represents a schema level extension.
/// </summary>
public static class SpecificationLevelExtensions
{
    /// <summary>
    /// Indicates whether the specified schema level list contains the specified schema level.
    /// </summary>
    /// <param name="schemaLevels">The specified schema level list to consider.</param>
    /// <param name="schemaLevel">The specified schema level to consider.</param>
    /// <returns>True if the level list contains the specified schema level.</returns>
    public static bool Has(
        this SpecificationLevels[] schemaLevels,
        SpecificationLevels schemaLevel)
    {
        return (schemaLevels.Aggregate((current, value) => current | value) & schemaLevel) == schemaLevel;
    }

    /// <summary>
    /// Indicates whether the specified schema level list contains the specified schema level.
    /// </summary>
    /// <param name="schemaLevels">The specified schema level list to consider.</param>
    /// <param name="referenceSpecificationLevels">The specified reference schema levels to consider.</param>
    /// <returns>True if the level list contains any of the specified reference schema levels.</returns>
    public static bool Has(
        this SpecificationLevels[] schemaLevels,
        SpecificationLevels[] referenceSpecificationLevels)
    {
        return referenceSpecificationLevels.Any(p => schemaLevels.Has(p));
    }

    /// <summary>
    /// Gets the specified list excluding the second specified list.
    /// </summary>
    /// <param name="schemaLevels">The schema levels to consider.</param>
    /// <param name="excludingSpecificationLevels">The excluding schema levels to consider.</param>
    /// <returns>The updated levels.</returns>
    public static SpecificationLevels[] Excluding(
        this SpecificationLevels[] schemaLevels,
        params SpecificationLevels[] excludingSpecificationLevels)
    {
        SpecificationLevels schemaLevel = schemaLevels.Aggregate((current, value) => current | value) & ~excludingSpecificationLevels.Aggregate((current, value) => current | value);

        return [.. Enum.GetValues<SpecificationLevels>().Cast<SpecificationLevels>().Where(p => (p & schemaLevel) == p)];
    }

    /// <summary>
    /// Gets the specified list excluding the second specified list.
    /// </summary>
    /// <param name="schemaLevel">The schema level to consider.</param>
    /// <param name="excludingSpecificationLevels">The excluding schema levels to consider.</param>
    /// <returns>The updated levels.</returns>
    public static SpecificationLevels[] Excluding(
        this SpecificationLevels schemaLevel,
        params SpecificationLevels[] excludingSpecificationLevels)
    {
        return (new[] { schemaLevel }).Excluding(excludingSpecificationLevels);
    }
}
