using BindOpen.Data.Objects;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data;

/// <summary>
/// Provides factory and conversion methods for <see cref="IBdoGroupsOf{T}"/> collections.
/// </summary>
public static partial class BdoData
{
    /// <summary>
    /// Instantiates a new <typeparamref name="TSet"/> populated with the specified grouped items.
    /// </summary>
    /// <typeparam name="TSet">The type of grouped collection to create.</typeparam>
    /// <typeparam name="TItem">The type of grouped and referenced items.</typeparam>
    /// <param name="items">The items to add to the collection.</param>
    /// <returns>The created <typeparamref name="TSet"/> instance.</returns>
    public static TSet NewGroupsOf<TSet, TItem>(params TItem[] items)
        where TSet : IBdoGroupsOf<TItem>, new()
        where TItem : IReferenced, IGrouped
    {
        var q = new TSet();
        BdoSetExtensions.AddItems(q, items);
        return q;
    }

    /// <summary>
    /// Instantiates a new <see cref="BdoGroupsOf{TItem}"/> populated with the specified grouped items.
    /// </summary>
    /// <typeparam name="TItem">The type of grouped and referenced items.</typeparam>
    /// <param name="items">The items to add to the collection.</param>
    /// <returns>The created <see cref="BdoGroupsOf{TItem}"/> instance.</returns>
    public static BdoGroupsOf<TItem> NewGroupsOf<TItem>(params TItem[] items)
        where TItem : IReferenced, IGrouped
    {
        return NewGroupsOf<BdoGroupsOf<TItem>, TItem>(items);
    }

    /// <summary>
    /// Converts the specified sequence into a new <typeparamref name="TSet"/> instance.
    /// </summary>
    /// <typeparam name="TSet">The type of grouped collection to create.</typeparam>
    /// <typeparam name="TItem">The type of grouped and referenced items.</typeparam>
    /// <param name="enumerable">The source sequence of items.</param>
    /// <returns>The created <typeparamref name="TSet"/> instance.</returns>
    public static TSet ToBdoGroupsOf<TSet, TItem>(
        this IEnumerable<TItem> enumerable)
        where TSet : class, IBdoGroupsOf<TItem>, new()
        where TItem : IReferenced, IGrouped
    {
        var set = NewGroupsOf<TSet, TItem>(enumerable?.ToArray());
        return set;
    }

    /// <summary>
    /// Converts the specified sequence into a new <see cref="BdoGroupsOf{TItem}"/> instance.
    /// </summary>
    /// <typeparam name="TItem">The type of grouped and referenced items.</typeparam>
    /// <param name="enumerable">The source sequence of items.</param>
    /// <returns>The created <see cref="BdoGroupsOf{TItem}"/> instance.</returns>
    public static BdoGroupsOf<TItem> ToBdoGroupsOf<TItem>(
        this IEnumerable<TItem> enumerable)
        where TItem : IReferenced, IGrouped
    {
        var set = NewGroupsOf(enumerable?.ToArray());
        return set;
    }
}