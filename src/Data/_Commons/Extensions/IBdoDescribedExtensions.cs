using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using System;

namespace BindOpen.Data;

/// <summary>
/// This interface defines an described data item.
/// </summary>
public static class IBdoDescribedExtensions
{
    /// <summary>
    /// Assigns the given description dictionary to the described object.
    /// </summary>
    /// <typeparam name="T">The type of the described object.</typeparam>
    /// <param name="obj">The described object.</param>
    /// <param name="dictionary">The description dictionary to assign.</param>
    /// <returns>Returns the object with the description assigned.</returns>
    public static T WithDescription<T>(
        this T obj,
        ITBdoDictionary<string> dictionary)
        where T : IBdoDescribed
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Description = dictionary;

        return obj;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="obj"></param>
    /// <param name="key"></param>
    /// <param name="defaultKey"></param>
    /// <returns></returns>
    public static string GetDescriptionText<T>(
        this T obj,
        string key = StringHelper.__Star,
        string defaultKey = StringHelper.__Star)
        where T : IBdoDescribed
    {
        return obj?.Description?[key, defaultKey];
    }
}
