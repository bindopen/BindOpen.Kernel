using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using System;

namespace BindOpen.Data;

/// <summary>
/// This interface defines an described data item.
/// </summary>
public static class IBdoTitledExtensions
{
    /// <summary>
    /// Assigns the given title dictionary to the titled object.
    /// </summary>
    /// <typeparam name="T">The type of the titled object.</typeparam>
    /// <param name="obj">The titled object.</param>
    /// <param name="dictionary">The title dictionary to assign.</param>
    /// <returns>Returns the object with the title assigned.</returns>
    public static T WithTitle<T>(
        this T obj,
        ITBdoDictionary<string> dictionary)
        where T : IBdoTitled
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Title = dictionary;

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
    public static string GetTitleText<T>(
        this T obj,
        string key = StringHelper.__Star,
        string defaultKey = StringHelper.__Star)
        where T : IBdoTitled
    {
        return obj?.Title?[key, defaultKey];
    }
}
