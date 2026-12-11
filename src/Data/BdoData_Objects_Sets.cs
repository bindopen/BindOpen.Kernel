using BindOpen.Data.Objects;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data;

/// <summary>
/// This class represents a data item factory.
/// </summary>
/// <example>Titles, Descriptions.</example>
public static partial class BdoData
{
    /// <summary>
    /// Instantiates a new instance of a data item set.
    /// </summary>
    /// <typeparam name="TSet">The type of the set to create.</typeparam>
    /// <typeparam name="TItem">The type of the items to consider.</typeparam>
    /// <param name="items">The items to add to the set.</param>
    public static TSet NewItemSet<TSet, TItem>(params TItem[] items)
        where TSet : IBdoSet<TItem>, new()
        where TItem : IReferenced
    {
        var q = new TSet();
        BdoSetExtensions.AddItems(q, items);
        return q;
    }

    /// <summary>
    /// Instantiates a new instance of a data item set.
    /// </summary>
    /// <typeparam name="TItem">The type of the items to consider.</typeparam>
    /// <param name="items">The items to add to the set.</param>
    public static BdoSet<TItem> NewItemSet<TItem>(params TItem[] items)
        where TItem : IReferenced
    {
        return NewItemSet<BdoSet<TItem>, TItem>(items);
    }

    /// <summary>
    /// Converts the current enumerable to a data item set.
    /// </summary>
    /// <typeparam name="TSet">The type of the set to create.</typeparam>
    /// <typeparam name="TItem">The type of the items to consider.</typeparam>
    /// <param name="enumerable">The items to add to the set.</param>
    public static TSet ToBdoItemSet<TSet, TItem>(
        this IEnumerable<TItem> enumerable)
        where TSet : class, IBdoSet<TItem>, new()
        where TItem : IReferenced
    {
        var set = NewItemSet<TSet, TItem>(enumerable?.ToArray());
        return set;
    }

    /// <summary>
    /// Converts the current enumerable to a data item set.
    /// </summary>
    /// <typeparam name="TItem">The type of the items to consider.</typeparam>
    /// <param name="enumerable">The items to add to the set.</param>
    public static BdoSet<TItem> ToBdoItemSet<TItem>(
        this IEnumerable<TItem> enumerable)
        where TItem : IReferenced
    {
        var set = NewItemSet(enumerable?.ToArray());
        return set;
    }
}
