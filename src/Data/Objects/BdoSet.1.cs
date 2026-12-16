using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Logging.Logs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Objects;

/// <summary>
/// This class represents a data item set.
/// </summary>
/// <typeparam name="T">The class of the named data items.</typeparam>
public partial class BdoSet<T> : BdoObject, IBdoSet<T>
    where T : IReferenced
{
    private const int IndexThreshold = 6;

    /// <summary>
    /// Converts from string.
    /// </summary>
    /// <param name="items">The items parameter.</param>
    public static implicit operator BdoSet<T>(T[] items)
    {
        return BdoData.NewItemSet(items);
    }

    /// <summary>
    /// Instantiates a new instance of the DataList class.
    /// </summary>
    public BdoSet() : base()
    {
    }

    /// <summary>
    /// Instantiates a new instance of the DataList class.
    /// </summary>
    /// <param name="items">The items to consider.</param>
    public BdoSet(IEnumerable<T> items) : base()
    {
        _items = items?.ToList();
    }

    private List<T> _items;
    private Dictionary<string, T> _keyIndex;
    private int _indexedCount = -1;

    /// <summary>
    /// Gets the underlying list of items.
    /// </summary>
    public List<T> Items => _items;

    /// <summary>
    /// Returns the number of items.
    /// </summary>
    public int Count => _items?.Count ?? 0;

    /// <summary>
    /// Returns the element with the specified index.
    /// </summary>
    public T this[int index] => Get(index);

    /// <summary>
    /// Returns the element with the specified index.
    /// </summary>
    IReferenced IBdoSet.this[int index] => Get(index);

    /// <summary>
    /// Returns the item of the specified name.
    /// </summary>
    public T this[string name, string alternateName] => Get(name, alternateName);

    /// <summary>
    /// Returns the element with the specified name.
    /// </summary>
    public T this[string name] => Get(name);

    /// <summary>
    /// Returns the element with the specified name.
    /// </summary>
    IReferenced IBdoSet.this[string name] => Get(name);

    /// <summary>
    /// Clears the items of this instance.
    /// </summary>
    public virtual void Clear()
    {
        _items = null;
        _keyIndex = null;
        _indexedCount = -1;
    }

    /// <summary>
    /// Adds the specified item, replacing any existing item with the same key.
    /// </summary>
    public virtual T Insert(T item)
    {
        if (item == null)
            return default;

        _items ??= new List<T>(4);

        var key = item.Key();
        if (!string.IsNullOrEmpty(key))
        {
            if (Has(key))
            {
                Remove(key);
            }
        }

        _items.Add(item);

        if (_keyIndex != null && !string.IsNullOrEmpty(key))
        {
            _keyIndex[key] = item;
            _indexedCount = _items.Count;
        }
        else if (_items.Count > IndexThreshold && _keyIndex == null)
        {
            _indexedCount = -1;
        }

        return item;
    }

    /// <summary>
    /// Removes the item with the specified name.
    /// </summary>
    /// <param name="keys">The keys of the item to remove.</param>
    public int Remove(params string[] keys)
    {
        if (_items == null || _items.Count == 0 || keys == null || keys.Length == 0)
            return 0;

        int removed;
        if (keys.Length == 1)
        {
            var singleKey = keys[0];
            removed = _items.RemoveAll(p => p.BdoKeyEquals(singleKey));
        }
        else
        {
            removed = _items.RemoveAll(p =>
            {
                for (int i = 0; i < keys.Length; i++)
                {
                    if (p.BdoKeyEquals(keys[i])) return true;
                }
                return false;
            });
        }

        if (removed > 0 && _keyIndex != null)
        {
            for (int i = 0; i < keys.Length; i++)
            {
                if (!string.IsNullOrEmpty(keys[i]))
                {
                    _keyIndex.Remove(keys[i]);
                }
            }
            _indexedCount = _items.Count;
        }

        return removed;
    }

    public int Remove(Predicate<T> filter)
    {
        if (_items == null || _items.Count == 0 || filter == null)
            return 0;

        int removed = _items.RemoveAll(filter);
        if (removed > 0 && _keyIndex != null)
        {
            _indexedCount = -1;
        }

        return removed;
    }

    /// <summary>
    /// Checks if this instance has an item with the specified name.
    /// </summary>
    public bool Has(string key = null)
    {
        if (key == null) return _items?.Count > 0;
        if (_items == null || _items.Count == 0) return false;

        return !EqualityComparer<T>.Default.Equals(Get(key), default);
    }

    /// <summary>
    /// Returns the specified item of this instance.
    /// </summary>
    public virtual T Get(string key)
    {
        if (_items == null || _items.Count == 0 || key == null)
            return default;

        int count = _items.Count;
        if (count <= IndexThreshold && _keyIndex == null)
        {
            for (int i = 0; i < count; i++)
            {
                var item = _items[i];
                if (item != null && item.BdoKeyEquals(key))
                    return item;
            }
            return default;
        }

        if (_keyIndex == null || _indexedCount != count)
        {
            RebuildKeyIndex();
        }

        if (_keyIndex!.TryGetValue(key, out var found) && found != null && found.BdoKeyEquals(key))
        {
            return found;
        }

        // Fallback in case an item's Key/Name was mutated externally after insertion
        RebuildKeyIndex();
        return _keyIndex.TryGetValue(key, out found) ? found : default;
    }

    /// <summary>
    /// Returns the specified item of this instance, falling back to <paramref name="alternateName"/>.
    /// </summary>
    public T Get(string key, string alternateName = null)
    {
        if (_items == null || _items.Count == 0)
            return default;

        var primary = Get(key);
        if (!EqualityComparer<T>.Default.Equals(primary, default))
            return primary;

        return alternateName != null ? Get(alternateName) : default;
    }

    /// <summary>
    /// Returns the specified item at <paramref name="index"/> in O(1) without intermediate list allocation.
    /// </summary>
    public virtual T Get(int index = 0)
    {
        if (_items != null && index >= 0 && index < _items.Count)
        {
            return _items[index];
        }

        return default;
    }

    /// <summary>
    /// Returns the specified typed item of this instance.
    /// </summary>
    public virtual Q Get<Q>(string key)
        where Q : T
    {
        return Get(key).As<Q>();
    }

    /// <summary>
    /// Returns the specified typed item of this instance.
    /// </summary>
    public Q Get<Q>(string key, string alternateName = null)
        where Q : T
    {
        return Get(key, alternateName).As<Q>();
    }

    /// <summary>
    /// Returns the specified typed item at <paramref name="index"/>.
    /// </summary>
    public virtual Q Get<Q>(int index = 0) where Q : T
    {
        var obj = Get(index);
        if (obj is Q objQ)
            return objQ;

        return default;
    }

    /// <summary>
    /// Copies the items to a new array.
    /// </summary>
    public T[] ToArray()
    {
        return _items?.ToArray();
    }

    /// <summary>
    /// Copies the items to a new list.
    /// </summary>
    public IList<T> ToList()
    {
        return _items?.ToList();
    }

    /// <summary>
    /// Traverses the hierarchy along the specified path tokens without intermediate array allocations.
    /// </summary>
    public virtual TChild Descendant<TChild>(
        params object[] tokens)
        where TChild : IReferenced
    {
        if (tokens == null || tokens.Length == 0) return default;
        return DescendantCore<TChild>(tokens, 0);
    }

    private TChild DescendantCore<TChild>(object[] tokens, int offset)
        where TChild : IReferenced
    {
        var token = tokens[offset];
        object child = default;

        if (token is string key)
        {
            child = this[key];
        }
        else if (token is int index)
        {
            child = this[index];
        }

        if (offset == tokens.Length - 1)
            return child.As<TChild>();

        int nextOffset = offset + 1;
        if (child is BdoSet<IBdoMetaData> typedChildSet)
        {
            return typedChildSet.DescendantCore<TChild>(tokens, nextOffset);
        }
        else if (child is IBdoSet childSet)
        {
            var remaining = new object[tokens.Length - nextOffset];
            Array.Copy(tokens, nextOffset, remaining, 0, remaining.Length);
            return childSet.Descendant<TChild>(remaining);
        }
        else if (child is IBdoDetailed detailed && detailed.Detail != null)
        {
            if (detailed.Detail is BdoSet<IBdoMetaData> typedDetail)
            {
                return typedDetail.DescendantCore<TChild>(tokens, nextOffset);
            }

            var remaining = new object[tokens.Length - nextOffset];
            Array.Copy(tokens, nextOffset, remaining, 0, remaining.Length);
            return detailed.Detail.Descendant<TChild>(remaining);
        }

        return default;
    }

    /// <summary>
    /// Indicates the enumerator of this instance.
    /// </summary>
    public IEnumerator<T> GetEnumerator()
        => _items?.GetEnumerator() ?? ((IEnumerable<T>)Array.Empty<T>()).GetEnumerator();

    /// <summary>
    /// Indicates the enumerator of this instance.
    /// </summary>
    IEnumerator IEnumerable.GetEnumerator()
        => GetEnumerator();

    /// <summary>
    /// Gets or sets the unique identifier of this set.
    /// </summary>
    public string Identifier { get; set; }

    /// <summary>
    /// Gets the key of this instance.
    /// </summary>
    public virtual string Key() => Identifier;

    /// <summary>
    /// Clones this instance.
    /// </summary>
    public override object Clone()
    {
        var obj = base.Clone().As<BdoSet<T>>();

        if (!string.IsNullOrEmpty(Identifier))
        {
            obj.Identifier = GlobalHelpers.NewGuid();
        }

        obj._keyIndex = null;
        obj._indexedCount = -1;

        if (_items != null)
        {
            var clonedItems = new List<T>(_items.Count);
            for (int i = 0; i < _items.Count; i++)
            {
                var p = _items[i];
                clonedItems.Add(p is IClonable dataItem ? (T)dataItem.Clone() : p);
            }
            obj._items = clonedItems;
        }

        return obj;
    }

    public virtual void Update(
        object item,
        string[] areas = null,
        UpdateModes[] updateModes = null,
        IBdoLog log = null)
    {
        if (item is IBdoSet<T> set)
        {
            BdoSetExtensions.Update(this, set, updateModes, areas, log);
        }
        else if (item is T setItem)
        {
            BdoSetExtensions.Update(this, setItem, updateModes, areas, log);
        }
        _indexedCount = -1;
    }

    private void RebuildKeyIndex()
    {
        int count = _items?.Count ?? 0;
        if (_keyIndex == null)
        {
            _keyIndex = new Dictionary<string, T>(count, StringComparer.OrdinalIgnoreCase);
        }
        else
        {
            _keyIndex.Clear();
        }

        if (_items != null)
        {
            for (int i = 0; i < count; i++)
            {
                var item = _items[i];
                var itemKey = item?.Key();
                if (!string.IsNullOrEmpty(itemKey))
                {
                    _keyIndex.TryAdd(itemKey, item);
                }
            }
        }

        _indexedCount = count;
    }
}