using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Objects;

/// <summary>
/// Represents an ordered collection of referenced data items with optional key-based indexing.
/// </summary>
/// <typeparam name="T">The type of referenced items stored in the set.</typeparam>
public partial class BdoSet<T> : BdoObject, IBdoSet<T>
    where T : IReferenced
{
    private const int IndexThreshold = 6;

    /// <summary>
    /// Implicitly converts an array of items into a new <see cref="BdoSet{T}"/> instance.
    /// </summary>
    /// <param name="items">The items to include in the set.</param>
    public static implicit operator BdoSet<T>(T[] items)
    {
        return BdoData.NewItemSet(items);
    }

    /// <summary>
    /// Initializes a new empty instance of the <see cref="BdoSet{T}"/> class.
    /// </summary>
    public BdoSet() : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BdoSet{T}"/> class containing the specified items.
    /// </summary>
    /// <param name="items">The initial items to add to the set.</param>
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
    /// Gets the number of items in this set.
    /// </summary>
    public int Count => _items?.Count ?? 0;

    /// <summary>
    /// Gets the item at the specified zero-based index.
    /// </summary>
    /// <param name="index">The zero-based index of the item to retrieve.</param>
    /// <returns>The item at the specified index, or <see langword="default"/> if out of range.</returns>
    public T this[int index] => Get(index);

    /// <summary>
    /// Gets the item at the specified zero-based index.
    /// </summary>
    /// <param name="index">The zero-based index of the item to retrieve.</param>
    /// <returns>The item at the specified index, or <see langword="null"/> if out of range.</returns>
    IReferenced IBdoSet.this[int index] => Get(index);

    /// <summary>
    /// Gets the item with the specified key, falling back to an alternate key if not found.
    /// </summary>
    /// <param name="name">The primary key of the item to retrieve.</param>
    /// <param name="alternateName">The alternate key to try if the primary key is not found.</param>
    /// <returns>The matching item, or <see langword="default"/> if not found.</returns>
    public T this[string name, string alternateName] => Get(name, alternateName);

    /// <summary>
    /// Gets the item with the specified key.
    /// </summary>
    /// <param name="name">The key of the item to retrieve.</param>
    /// <returns>The matching item, or <see langword="default"/> if not found.</returns>
    public T this[string name] => Get(name);

    /// <summary>
    /// Gets the item with the specified key.
    /// </summary>
    /// <param name="name">The key of the item to retrieve.</param>
    /// <returns>The matching item, or <see langword="null"/> if not found.</returns>
    IReferenced IBdoSet.this[string name] => Get(name);

    /// <summary>
    /// Removes all items from this set and resets the internal key index.
    /// </summary>
    public virtual void Clear()
    {
        _items = null;
        _keyIndex = null;
        _indexedCount = -1;
    }

    /// <summary>
    /// Inserts the specified item into the set, replacing any existing item with the same key.
    /// </summary>
    /// <param name="item">The item to insert. If <see langword="null"/>, nothing is inserted.</param>
    /// <returns>The inserted item, or <see langword="default"/> if <paramref name="item"/> is <see langword="null"/>.</returns>
    public virtual T Insert(T item)
    {
        if (item == null)
            return default;

        _items ??= [with(4)];

        var key = item.Key();
        if (!string.IsNullOrEmpty(key) && Has(key))
        {
            Remove(key);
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
    /// Removes all items matching any of the specified keys.
    /// </summary>
    /// <param name="keys">The keys of the items to remove.</param>
    /// <returns>The number of items removed from the set.</returns>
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

    /// <summary>
    /// Removes all items matching the specified predicate filter.
    /// </summary>
    /// <param name="filter">The predicate defining the conditions of the items to remove.</param>
    /// <returns>The number of items removed from the set.</returns>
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
    /// Determines whether this set contains an item with the specified key, or any item if <paramref name="key"/> is <see langword="null"/>.
    /// </summary>
    /// <param name="key">The key to search for, or <see langword="null"/> to check whether the set is non-empty.</param>
    /// <returns><see langword="true"/> if a matching item exists (or the set is non-empty when <paramref name="key"/> is <see langword="null"/>); otherwise, <see langword="false"/>.</returns>
    public bool Has(string key = null)
    {
        if (key == null) return _items?.Count > 0;
        if (_items == null || _items.Count == 0) return false;

        return !EqualityComparer<T>.Default.Equals(Get(key), default);
    }

    /// <summary>
    /// Gets the item with the specified key.
    /// </summary>
    /// <param name="key">The key of the item to retrieve.</param>
    /// <returns>The matching item, or <see langword="default"/> if not found.</returns>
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
    /// Gets the item with the specified key, falling back to <paramref name="alternateName"/> if not found.
    /// </summary>
    /// <param name="key">The primary key of the item to retrieve.</param>
    /// <param name="alternateName">The alternate key to try if the primary key is not found.</param>
    /// <returns>The matching item, or <see langword="default"/> if not found.</returns>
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
    /// Gets the item at the specified zero-based index in O(1) time without intermediate allocations.
    /// </summary>
    /// <param name="index">The zero-based index of the item to retrieve.</param>
    /// <returns>The item at the specified index, or <see langword="default"/> if out of range.</returns>
    public virtual T Get(int index = 0)
    {
        if (_items != null && index >= 0 && index < _items.Count)
        {
            return _items[index];
        }

        return default;
    }

    /// <summary>
    /// Gets the item with the specified key cast to <typeparamref name="Q"/>.
    /// </summary>
    /// <typeparam name="Q">The target item type.</typeparam>
    /// <param name="key">The key of the item to retrieve.</param>
    /// <returns>The matching item as <typeparamref name="Q"/>, or <see langword="default"/> if not found or incompatible.</returns>
    public virtual Q Get<Q>(string key)
        where Q : T
    {
        return Get(key).As<Q>();
    }

    /// <summary>
    /// Gets the item with the specified key (or alternate key) cast to <typeparamref name="Q"/>.
    /// </summary>
    /// <typeparam name="Q">The target item type.</typeparam>
    /// <param name="key">The primary key of the item to retrieve.</param>
    /// <param name="alternateName">The alternate key to try if the primary key is not found.</param>
    /// <returns>The matching item as <typeparamref name="Q"/>, or <see langword="default"/> if not found or incompatible.</returns>
    public Q Get<Q>(string key, string alternateName = null)
        where Q : T
    {
        return Get(key, alternateName).As<Q>();
    }

    /// <summary>
    /// Gets the item at the specified zero-based index cast to <typeparamref name="Q"/>.
    /// </summary>
    /// <typeparam name="Q">The target item type.</typeparam>
    /// <param name="index">The zero-based index of the item to retrieve.</param>
    /// <returns>The item as <typeparamref name="Q"/>, or <see langword="default"/> if out of range or not of type <typeparamref name="Q"/>.</returns>
    public virtual Q Get<Q>(int index = 0) where Q : T
    {
        var obj = Get(index);
        if (obj is Q objQ)
            return objQ;

        return default;
    }

    /// <summary>
    /// Copies the items of this set to a new array.
    /// </summary>
    /// <returns>A new array containing the items, or <see langword="null"/> if the set has not been initialized.</returns>
    public T[] ToArray()
    {
        return _items?.ToArray();
    }

    /// <summary>
    /// Copies the items of this set to a new list.
    /// </summary>
    /// <returns>A new list containing the items, or <see langword="null"/> if the set has not been initialized.</returns>
    public IList<T> ToList()
    {
        return _items?.ToList();
    }

    /// <summary>
    /// Traverses the hierarchy along the specified path tokens without intermediate array allocations.
    /// </summary>
    /// <typeparam name="TChild">The expected type of the descendant item.</typeparam>
    /// <param name="tokens">The sequence of string keys or integer indices representing the path.</param>
    /// <returns>The descendant item as <typeparamref name="TChild"/>, or <see langword="default"/> if not found.</returns>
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
    /// Returns an enumerator that iterates through the items in this set.
    /// </summary>
    /// <returns>An enumerator for the set items.</returns>
    public IEnumerator<T> GetEnumerator()
        => _items?.GetEnumerator() ?? Enumerable.Empty<T>().GetEnumerator();

    /// <summary>
    /// Returns a non-generic enumerator that iterates through the items in this set.
    /// </summary>
    /// <returns>An enumerator for the set items.</returns>
    IEnumerator IEnumerable.GetEnumerator()
        => GetEnumerator();

    /// <summary>
    /// Gets or sets the unique identifier of this set.
    /// </summary>
    public string Identifier { get; set; }

    /// <summary>
    /// Gets the key of this instance.
    /// </summary>
    /// <returns>The value of <see cref="Identifier"/>.</returns>
    public virtual string Key() => Identifier;

    /// <summary>
    /// Creates a deep copy of this set and its cloneable items, assigning a new <see cref="Identifier"/> if one is set.
    /// </summary>
    /// <returns>A new <see cref="BdoSet{T}"/> instance containing cloned items.</returns>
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

    /// <summary>
    /// Synchronizes this set with the specified source set or single item according to the provided update modes.
    /// </summary>
    /// <param name="item">The source <see cref="IBdoSet{T}"/> or single item of type <typeparamref name="T"/> to update from.</param>
    /// <param name="updateModes">The update modes governing additions, updates, and removals.</param>
    public virtual void Update(
        object item,
        UpdateModes[] updateModes = null)
    {
        if (item is IBdoSet<T> set)
        {
            BdoSetExtensions.Update(this, set, updateModes);
        }
        else if (item is T setItem)
        {
            BdoSetExtensions.Update(this, [setItem], updateModes);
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