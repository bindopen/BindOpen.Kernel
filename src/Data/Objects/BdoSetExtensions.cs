using BindOpen.Data.Meta;
using BindOpen.Logging.Logs;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Objects;

/// <summary>
/// Provides extension methods for manipulating and synchronizing <see cref="IBdoSet{T}"/> collections.
/// </summary>
public static class BdoSetExtensions
{
    /// <summary>
    /// Inserts the specified items into the target set.
    /// </summary>
    /// <typeparam name="T">The type of referenced items in the set.</typeparam>
    /// <param name="set">The target set. If <see langword="null"/>, no operation is performed.</param>
    /// <param name="items">The items to insert. If <see langword="null"/>, no operation is performed.</param>
    /// <returns>The updated set for fluent chaining, or <see langword="null"/> if <paramref name="set"/> is <see langword="null"/>.</returns>
    public static IBdoSet<T> AddItems<T>(
        this IBdoSet<T> set,
        params T[] items)
        where T : IReferenced
    {
        if (set != null && items != null)
        {
            foreach (var item in items)
            {
                set.Insert(item);
            }
        }

        return set;
    }

    /// <summary>
    /// Inserts all items from another set into the target set.
    /// </summary>
    /// <typeparam name="T">The type of referenced items in the set.</typeparam>
    /// <param name="set">The target set. If <see langword="null"/>, no operation is performed.</param>
    /// <param name="list">The source set containing the items to insert. If <see langword="null"/>, no operation is performed.</param>
    /// <returns>The updated set for fluent chaining, or <see langword="null"/> if <paramref name="set"/> is <see langword="null"/>.</returns>
    public static IBdoSet<T> AddItems<T>(
        this IBdoSet<T> set,
        IBdoSet<T> list)
        where T : IReferenced
    {
        set?.AddItems(list?.Items?.ToArray());

        return set;
    }

    // --- Update -----------------------------------------

    /// <summary>
    /// Synchronizes the target set with the specified reference items according to the provided update modes.
    /// </summary>
    public static IBdoSet<T> Update<T>(
        this IBdoSet<T> set,
        IEnumerable<T> refItems = null,
        UpdateModes[] updateModes = null)
        where T : IReferenced
    {
        if (set == null) return null;

        updateModes ??= [UpdateModes.Incremental_AddMissingInTarget, UpdateModes.Incremental_UpdateCommon];

        // On matérialise une fois (ou on utilise un Dictionary si gros volume)
        var refList = refItems?.ToList() ?? [];

        if (updateModes.Has(UpdateModes.Full))
        {
            set.Clear();
            foreach (var refItem in refList)
            {
                set.Insert(CloneOrSelf(refItem));
            }

            return set;
        }

        if (updateModes.Has(
                UpdateModes.Incremental_RemoveMissingInSource,
                UpdateModes.Incremental_UpdateCommon))
        {
            int i = 0;
            while (i < set.Count)
            {
                var item = set[i];
                var key = item?.Key();
                var refItem = refList.FirstOrDefault(r => r?.Key() == key);

                if (refItem == null)
                {
                    if (updateModes.Has(UpdateModes.Incremental_RemoveMissingInSource))
                    {
                        set.Items?.RemoveAt(i);
                        i--;
                    }
                }
                else if (updateModes.Has(UpdateModes.Incremental_UpdateCommon) && item is IUpdatable updatable)
                {
                    updatable.Update(refItem, updateModes);
                }

                i++;
            }
        }

        if (updateModes.Has(UpdateModes.Incremental_AddMissingInTarget))
        {
            foreach (var refItem in refList)
            {
                var key = refItem?.Key();
                if (set[key] == null)
                {
                    set.AddItems(CloneOrSelf(refItem));
                }
            }
        }

        return set;
    }

    private static T CloneOrSelf<T>(T item)
        => item is IClonable clonable ? clonable.Clone().As<T>() : item;
}