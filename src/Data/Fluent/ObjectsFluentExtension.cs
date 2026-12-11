using BindOpen.Data.Objects;
using System.Collections.Generic;
namespace BindOpen.Data.Fluent;

/// <summary>
/// This class represents a data exp that can contain a literal and script texts.
/// </summary>
public static class ObjectsFluentExtension
{
    /// <summary>
    /// Adds the specified strings.
    /// </summary>
    /// <param name="merger">The filter parameter.</param>
    /// <param name="values">The string values to consider.</param>
    /// <returns>Returns the script exp.</returns>
    public static T Adding<T>(
        this T merger,
        params string[] values)
        where T : IBdoMerger
    {
        if (merger != null)
        {
            merger.AddedValues ??= [];
            foreach (var value in values)
            {
                merger.AddedValues.Add(value);
            }
        }

        return merger;
    }

    /// <summary>
    /// Adds the specified strings.
    /// </summary>
    /// <param name="merger">The filter parameter.</param>
    /// <param name="values">The string values to consider.</param>
    /// <returns>Returns the script exp.</returns>
    public static T Removing<T>(
        this T merger,
        params string[] values)
        where T : IBdoMerger
    {
        if (merger != null)
        {
            merger.RemovedValues ??= [];
            foreach (var value in values)
            {
                merger.RemovedValues.Add(value);
            }
        }

        return merger;
    }
}
