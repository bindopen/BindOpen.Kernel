using BindOpen.Data.Objects;
using System.Collections.Generic;

namespace BindOpen.Data;

/// <summary>
/// This class represents a data item factory.
/// </summary>
/// <example>Titles, Descriptions.</example>
public static partial class BdoData
{
    /// <summary>
    /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
    /// </summary>
    public static BdoDictionary<T> NewDictionary<T>()
    {
        var dico = new BdoDictionary<T>();
        return dico;
    }

    /// <summary>
    /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
    /// </summary>
    /// <typeparam name="T">The value type of the dictionary.</typeparam>
    /// <param name="pairs">The key/value pairs to consider.</param>
    public static BdoDictionary<T> NewDictionary<T>(params KeyValuePair<string, T>[] pairs)
    {
        var dico = new BdoDictionary<T>();
        dico.With(pairs);

        return dico;
    }

    /// <summary>
    /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
    /// </summary>
    /// <typeparam name="T">The value type of the dictionary.</typeparam>
    /// <param name="pairs">The key/value pairs to consider.</param>
    public static BdoDictionary<T> NewDictionary<T>(params (string Key, T Value)[] pairs)
    {
        var dico = new BdoDictionary<T>();
        foreach (var (Key, Value) in pairs)
        {
            dico.Add(Key, Value);
        }

        return dico;
    }

    /// <summary>
    /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
    /// </summary>
    /// <typeparam name="T">The value type of the dictionary.</typeparam>
    /// <param name="item">The item to consider.</param>
    public static BdoDictionary<T> NewDictionary<T>(T item)
    {
        var dico = new BdoDictionary<T>();
        dico.With(item);

        return dico;
    }

    /// <summary>
    /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
    /// </summary>
    /// <typeparam name="T">The value type of the pair.</typeparam>
    /// <param name="name">The key name.</param>
    /// <param name="item">The value of the pair.</param>
    public static KeyValuePair<string, T> NewKeyPair<T>(string name, T item)
    {
        var pair = new KeyValuePair<string, T>(name, item);

        return pair;
    }
}
