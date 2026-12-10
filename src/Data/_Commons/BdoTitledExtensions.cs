using System.Collections.Generic;
using System;
namespace BindOpen.Data;

/// <summary>
/// This interface defines an described data item.
/// </summary>
public static class BdoTitledExtensions
{
    /// <summary>
    /// Adds a title entry to the titled object.
    /// </summary>
    /// <typeparam name="T">The type of the titled object.</typeparam>
    /// <param name="obj">The titled object.</param>
    /// <param name="item">The title entry to add.</param>
    /// <returns>Returns the object with the title entry added.</returns>
    public static T AddTitle<T>(
        this T obj,
        KeyValuePair<string, string> item)
        where T : IBdoTitled
    {
        if (obj != null)
        {
            obj.Title ??= BdoData.NewDictionary<string>();
            obj.Title.Add(item);
        }

        return obj;
    }

    /// <summary>
    /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
    /// </summary>
    /// <param name="obj">The titled object.</param>
    /// <param name="st">The title text to set.</param>
    public static T WithTitle<T>(
        this T obj,
        string st)
        where T : IBdoTitled
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Title = BdoData.NewDictionary(st);

        return obj;
    }

    /// <summary>
    /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
    /// </summary>
    /// <param name="obj">The titled object.</param>
    /// <param name="pairs">The title entries to set.</param>
    public static T WithTitle<T>(
        this T obj,
        params KeyValuePair<string, string>[] pairs)
        where T : IBdoTitled
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Title = BdoData.NewDictionary(pairs);

        return obj;
    }

    /// <summary>
    /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
    /// </summary>
    /// <param name="obj">The titled object.</param>
    /// <param name="pairs">The title entries to set.</param>
    public static T WithTitle<T>(
        this T obj,
        params (string Key, string Value)[] pairs)
        where T : IBdoTitled
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Title = BdoData.NewDictionary(pairs);

        return obj;
    }
}
