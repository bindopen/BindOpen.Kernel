using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Meta.Reflection;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Fluent;

/// <summary>
/// 
/// </summary>
public static partial class MetaFluentExtensions
{
    /// <summary>
    /// Sets the children of the specified parent configuration.
    /// </summary>
    /// <param name="parent">The parent configuration to configure.</param>
    /// <param name="children">The children to set.</param>
    /// <typeparam name="T">The type of the parent configuration.</typeparam>
    /// <returns>Returns the specified parent configuration.</returns>
    public static T WithChildren<T>(this T parent, params IBdoConfiguration[] children) where T : IBdoConfiguration
    {
        return parent.WithChildren<T, IBdoConfiguration>(children);
    }

    /// <summary>
    /// 
    /// </summary>
    public static T WithLabel<T>(
        this T meta,
        LabelFormats label)
        where T : IBdoMetaData
    {
        meta?.GetOrAddSpec().Label = label.GetScript();

        return meta;
    }

    // Add

    /// <summary>
    /// Adds a new set with the specified name and children to this instance.
    /// </summary>
    /// <param name="set">The set to add to.</param>
    /// <param name="name">The name of the new set.</param>
    /// <param name="children">The children to add to the new set.</param>
    /// <returns>Returns the set that has been modified.</returns>
    public static T AddSet<T>(this T set, string name, params object[] children)
        where T : class, IBdoMetaSet
    {
        var node = BdoData.NewSet(name).AddItems(children);
        set.AddItems(node);

        return set;
    }

    // --- Remove & Query ---------------------------------

    /// <summary>
    /// Removes the property items with the specified keys from the metadata object's <see cref="IBdoDetailed.Detail"/> set.
    /// </summary>
    public static int Remove<T>(this T metaObject, params string[] keys)
        where T : IBdoMetaObject
        => metaObject?.Detail?.Remove(keys) ?? 0;

    /// <summary>
    /// Removes the property items matching the specified filter from the metadata object's <see cref="IBdoDetailed.Detail"/> set.
    /// </summary>
    public static int Remove<T>(this T metaObject, Predicate<IBdoMetaData> filter)
        where T : IBdoMetaObject
        => metaObject?.Detail?.Remove(filter) ?? 0;
}
