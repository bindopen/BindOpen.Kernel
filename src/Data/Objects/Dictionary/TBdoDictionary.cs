using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace BindOpen.Data;

/// <summary>
/// This class represents a dico data item.
/// </summary>
/// <example>Titles, Descriptions.</example>
public class TBdoDictionary<TItem> : Dictionary<string, TItem>, ITBdoDictionary<TItem>
{
    // --------------------------------------------------
    // Converters
    // --------------------------------------------------

    #region Converters

    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    public static implicit operator TBdoDictionary<TItem>((string Key, TItem Value)[] items)
    {
        var dico = BdoData.NewDictionary<TItem>();
        foreach (var (Key, Value) in items)
        {
            dico.Add(Key, Value);
        }

        return dico;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item">The item parameter.</param>
    /// <param name="items"></param>
    public static implicit operator TBdoDictionary<TItem>(TItem item)
    {
        var dico = BdoData.NewDictionary<TItem>();
        dico.With(StringHelper.__Star, item);

        return dico;
    }

    #endregion

    // --------------------------------------------------
    // CONSTRUCTORS
    // --------------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the DictionaryDataItem class. 
    /// </summary>
    public TBdoDictionary()
    {
    }

    #endregion

    // ------------------------------------------
    // IReferenced Implementation
    // ------------------------------------------

    #region IReferenced Implementation

    /// <summary>
    /// 
    /// </summary>
    public string Key() => Identifier;

    #endregion

    // ------------------------------------------
    // IIdentified Implementation
    // ------------------------------------------

    #region IIdentified Implementation

    /// <summary>
    /// 
    /// </summary>
    public string Identifier { get; set; }

    #endregion

    // --------------------------------------------------
    // IBdoDictionary Implementation
    // --------------------------------------------------

    #region IBdoDictionary

    /// <summary>
    /// Text of the specified key.
    /// </summary>
    /// <param name="key">The key to consider.</param>
    /// <returns>Returns the specified text.</returns>
    public new TItem this[string key]
    {
        get { return GetValue(key); }
        set { Add(key, value); }
    }

    /// <summary>
    /// Text of the specified key.
    /// </summary>
    /// <param name="key">The key to consider.</param>
    /// <param name="defaultKey">The default key to consider.</param>
    /// <returns>Returns the specified text.</returns>
    public TItem this[string key, string defaultKey]
    {
        get { return GetValue(key, defaultKey); }
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="item">The item parameter.</param>
    /// <param name="key">The key to consider.</param>
    /// <param name="text">The text to consider.</param>
    /// <param name="availableKeys">The available keys to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public new ITBdoDictionary<TItem> Add(string key, TItem item)
    {
        Remove(key);
        base.Add(key, item);

        return this;
    }

    // Remove -------------------------------

    /// <summary>
    /// Removes the value with the specified key.
    /// </summary>
    /// <param name="keys">The keys parameter.</param>
    /// <param name="key">The key to consider.</param>
    public void Remove(params string[] keys)
    {
        foreach (var key in keys)
        {
            base.Remove(key);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="alternateName"></param>
    /// <returns></returns>
    public TItem Get(string key = StringHelper.__Star, string alternateName = null)
    {
        if (key == null) return default;

        return this[key, alternateName];
    }

    /// <summary>
    /// Indicates whether this intance equals the specified dico.
    /// </summary>
    /// <param name="dico">The dictionar to consider.</param>
    /// <returns>Returns true if this instance equals the specified dico. False otherwise.</returns>
    public bool Equals(ITBdoDictionary<TItem> dico)
    {
        if (dico == null || Values == null || dico.Values == null || Values.Count != dico.Values.Count)
        {
            return false;
        }

        var isEqual = true;
        foreach (var pair in this)
        {
            isEqual &= pair.Value.Equals(dico[pair.Key]);
        }

        return isEqual;
    }

    // Keys -------------------------------

    /// <summary>
    /// Returns the culture information sets.
    /// </summary>
    /// <returns>Returns information about all the UI cultures.</returns>
    public static IEnumerable<CultureInfo> GetCultureInfoItems()
    {
        return CultureInfo.GetCultures(CultureTypes.AllCultures).ToList();
    }

    // Text -------------------------------

    /// <summary>
    /// Returns the content corresponding to the specified key.
    /// </summary>
    /// <param name="key">The key to consider.</param>
    /// <param name="alternateName">The alternate key to used if the key is not found.</param>
    /// <returns>Returns the text corresponding to the specified user interface language ID.
    /// Returns empty if there is none.</returns>
    private TItem GetValue(string key = StringHelper.__Star, string alternateName = null)
    {
        TryGetValue(key, out TItem item);
        if (item != null)
        {
            return item;
        }
        else if (alternateName != null)
        {
            return GetValue(alternateName);
        }

        return default;
    }

    #endregion

    // --------------------------------------------------
    // CLONING
    // --------------------------------------------------

    #region Cloning

    /// <summary>
    /// Clones this instance.
    /// </summary>
    /// <returns>Returns a cloned instance.</returns>
    public virtual object Clone()
    {
        return MemberwiseClone();
    }

    /// <summary>
    /// Clones this instance.
    /// </summary>
    /// <param name="areas">The areas to consider.</param>
    /// <returns>Returns a cloned instance.</returns>
    public T Clone<T>()
    {
        return Clone().As<T>();
    }

    #endregion

    // --------------------------------------------------
    // IDisposable Implementation
    // --------------------------------------------------

    #region IDisposable Implementation

    /// <summary>
    /// Disposes this instance.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private bool _isDisposed = false;

    /// <summary>
    /// Disposes specifying whether this instance is disposing.
    /// </summary>
    /// <param name="isDisposing">Indicates whether this instance is disposing</param>
    protected virtual void Dispose(bool isDisposing)
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
    }

    #endregion
}
