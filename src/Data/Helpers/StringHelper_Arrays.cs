using System;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Helpers;

/// <summary>
/// Provides extension methods for string collections.
/// </summary>
public static partial class StringHelper
{
    /// <summary>
    /// Filters the specified string collection to retain only items present in <paramref name="exceptionItems"/> (case-insensitive),
    /// removing duplicates.
    /// </summary>
    /// <typeparam name="T">The type of the string collection.</typeparam>
    /// <param name="items">The string items to consider.</param>
    /// <param name="exceptionItems">The string items to keep (exceptions to the exclusion).</param>
    /// <returns>A new collection containing the retained string items.</returns>
    public static T Excluding<T>(
        this T items,
        ICollection<string> exceptionItems)
        where T : ICollection<string>, new()
    {
        if (items == null || exceptionItems == null)
            return items;

        var exceptions = new HashSet<string>(exceptionItems, StringComparer.OrdinalIgnoreCase);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new T();

        foreach (var item in items)
        {
            if (exceptions.Contains(item) && seen.Add(item))
            {
                result.Add(item);
            }
        }

        return result;
    }

    /// <summary>
    /// Combines the specified string collections without duplicates (case-insensitive).
    /// </summary>
    /// <typeparam name="T">The type of the string collection.</typeparam>
    /// <param name="items">The initial string items.</param>
    /// <param name="addingItems">The string items to add.</param>
    /// <returns>A new collection containing the combined unique string items.</returns>
    public static T Adding<T>(
        this T items,
        ICollection<string> addingItems)
        where T : ICollection<string>, new()
    {
        if (items == null || addingItems == null)
            return items;

        var result = new T();
        foreach (var item in items.Concat(addingItems).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            result.Add(item);
        }

        return result;
    }
}