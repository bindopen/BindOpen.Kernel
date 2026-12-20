using BindOpen.Data.Meta;
using BindOpen.Logging;
using BindOpen.Logging.Logs;

namespace BindOpen.Data.Objects;

/// <summary>
/// Provides extension methods for manipulating and synchronizing <see cref="IBdoSet{T}"/> collections.
/// </summary>
public static class BdoSetExtensions
{
    /// <summary>
    /// Inserts the specified items into the set.
    /// </summary>
    /// <typeparam name="T">The type of referenced items in the set.</typeparam>
    /// <param name="set">The target set.</param>
    /// <param name="items">The items to insert.</param>
    /// <returns>The updated set for fluent chaining.</returns>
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
    /// <param name="set">The target set.</param>
    /// <param name="list">The source set containing the items to insert.</param>
    /// <returns>The updated set for fluent chaining.</returns>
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
    /// Synchronizes the target set with the specified reference set according to the provided update modes.
    /// </summary>
    /// <typeparam name="T">The type of referenced items in the set.</typeparam>
    /// <param name="set">The target set to update.</param>
    /// <param name="refSet">The source reference set.</param>
    /// <param name="updateModes">The update modes governing additions, updates, and removals.</param>
    /// <param name="areas">The areas to consider during item updates.</param>
    /// <param name="log">Optional log used for tracking.</param>
    /// <returns>The updated set for fluent chaining.</returns>
    public static IBdoSet<T> Update<T>(
        this IBdoSet<T> set,
        IBdoSet<T> refSet = default,
        UpdateModes[] updateModes = null,
        string[] areas = null,
        IBdoLog log = null)
        where T : IReferenced
    {
        if (set == null) return null;

        areas ??= [nameof(DataAreaKind.Any)];
        updateModes ??= [UpdateModes.Incremental_AddMissingInTarget, UpdateModes.Incremental_UpdateCommon];

        if (updateModes.Has(UpdateModes.Full))
        {
            set.Clear();
            if (refSet != null)
            {
                foreach (var refSetItem in refSet)
                {
                    set.Insert(CloneOrSelf(refSetItem));
                }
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
                var setItem = refSet == null ? default : refSet[item?.Key()];

                if (setItem == null)
                {
                    if (updateModes.Has(UpdateModes.Incremental_RemoveMissingInSource))
                    {
                        set.Items?.RemoveAt(i);
                        i--;
                    }
                }
                else if (updateModes.Has(UpdateModes.Incremental_UpdateCommon))
                {
                    if (item is IUpdatable updatable)
                    {
                        updatable.Update(setItem, areas, updateModes, log);
                    }
                }

                i++;
            }
        }

        if (updateModes.Has(UpdateModes.Incremental_AddMissingInTarget) && refSet != null)
        {
            foreach (var refSetItem in refSet)
            {
                var key = refSetItem?.Key();
                if (set[key] == null)
                {
                    set.AddItems(CloneOrSelf(refSetItem));
                }
            }
        }

        return set;
    }

    /// <summary>
    /// Synchronizes the target set with a single reference item according to the provided update modes.
    /// </summary>
    /// <typeparam name="T">The type of referenced items in the set.</typeparam>
    /// <param name="set">The target set to update.</param>
    /// <param name="item">The source reference item.</param>
    /// <param name="updateModes">The update modes governing additions, updates, and removals.</param>
    /// <param name="areas">The areas to consider during item updates.</param>
    /// <param name="log">Optional log used for tracking.</param>
    /// <returns>The updated set for fluent chaining.</returns>
    public static IBdoSet<T> Update<T>(
        this IBdoSet<T> set,
        T item = default,
        UpdateModes[] updateModes = null,
        string[] areas = null,
        IBdoLog log = null)
        where T : IReferenced
    {
        if (set == null) return null;

        areas ??= [nameof(DataAreaKind.Any)];
        updateModes ??= [UpdateModes.Incremental_AddMissingInTarget, UpdateModes.Incremental_UpdateCommon];

        if (updateModes.Has(UpdateModes.Full))
        {
            set.Clear();
            if (item != null)
            {
                set.AddItems(CloneOrSelf(item));
            }

            return set;
        }

        if (item == null) return set;

        var setItem = set[item.Key()];

        if (setItem != null)
        {
            if (updateModes.Has(UpdateModes.Incremental_UpdateCommon) && setItem is IUpdatable updatable)
            {
                updatable.Update(item, areas, updateModes, log);
            }
        }
        else if (updateModes.Has(UpdateModes.Incremental_AddMissingInTarget))
        {
            set.AddItems(CloneOrSelf(item));
        }

        return set;
    }

    private static T CloneOrSelf<T>(T item)
        => item is IClonable clonable ? clonable.Clone().As<T>() : item;
}