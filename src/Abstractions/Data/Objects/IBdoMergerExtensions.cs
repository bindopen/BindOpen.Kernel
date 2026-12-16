using BindOpen.Data.Fluent;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Objects;

/// <summary>
/// Provides extension methods for the IBdoMerger interface to facilitate collection merging.
/// </summary>
public static class IBdoMergerExtensions
{
    /// <summary>
    /// Determines whether a value is present in the collection after the merge operation is applied.
    /// </summary>
    /// <param name="values">The base list of values.</param>
    /// <param name="value">The value to locate.</param>
    /// <param name="merger">The merger defining the delta.</param>
    /// <returns>True if the value exists in the resulting merged set; otherwise, false.</returns>
    public static bool Contains(
        this IList<string> values,
        string value,
        IBdoMerger merger)
    {
        // We evaluate the full merge to check for existence
        return values?.Merge(merger).Contains(value) ?? false;
    }
}