using System;
namespace BindOpen.Data;

/// <summary>
/// This static class provides extension methods to handle result items.
/// </summary>
public static class IResultItemExtensions
{
    /// <summary>
    /// Assigns the given key to the result item.
    /// </summary>
    /// <typeparam name="T">The type of the result item.</typeparam>
    /// <param name="obj">The result item.</param>
    /// <param name="key">The key to assign.</param>
    /// <returns>Returns the result item with the key assigned.</returns>
    public static T WithKey<T>(
        this T obj,
        string key)
        where T : IResultItem
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Key = key;

        return obj;
    }

    /// <summary>
    /// Assigns the given status to the result item.
    /// </summary>
    /// <typeparam name="T">The type of the result item.</typeparam>
    /// <param name="obj">The result item.</param>
    /// <param name="status">The status to assign.</param>
    /// <returns>Returns the result item with the status assigned.</returns>
    public static T WithStatus<T>(
        this T obj,
        ResourceStatus status)
        where T : IResultItem
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Status = status;

        return obj;
    }
}
