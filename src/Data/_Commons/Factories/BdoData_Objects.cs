using BindOpen.Data.Objects;
using System;
using System.Collections.Generic;

namespace BindOpen.Data;

/// <summary>
/// This class represents a data item factory.
/// </summary>
/// <example>Titles, Descriptions.</example>
public static partial class BdoData
{
    /// <summary>
    /// Creates a new data object of the specified type.
    /// </summary>
    /// <typeparam name="T">The type of the object to create.</typeparam>
    /// <param name="updater">The updater action to apply to the new object, if any.</param>
    /// <returns>Returns the created object.</returns>
    public static T New<T>(Action<T> updater = null) where T : IBdoObject, new()
    {
        T obj = new();

        updater?.Invoke(obj);

        return obj;
    }

    /// <summary>
    /// Get the key values from the specified string.
    /// </summary>
    /// <param name="st">The string to consider.</param>
    /// <returns>Returns the added string items.</returns>
    public static IEnumerable<KeyValuePair<string, string>> ToKeyValues(this string st)
    {
        var pairs = new List<KeyValuePair<string, string>>();
        foreach (var subSt in st.Split('|'))
        {
            if (subSt.Contains('='))
            {
                int i = subSt.IndexOf('=');
                pairs.Add(
                    new KeyValuePair<string, string>(subSt[..i].Trim(), subSt[(i + 1)..].Trim()));
            }
        }

        return pairs;
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="name"></param>
    /// <param name="namePreffix"></param>
    /// <param name="asClone"></param>
    /// <returns></returns>
    public static string NewName(
        string name,
        string namePreffix = null,
        bool asClone = false)
    {
        return string.IsNullOrEmpty(name) ?
            (namePreffix ?? string.Empty) + DateTime.UtcNow.Ticks.ToString() :
            (asClone ? "copy_" : "") + name;
    }

}
