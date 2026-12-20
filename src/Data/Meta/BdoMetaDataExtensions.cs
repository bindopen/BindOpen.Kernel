using BindOpen.Data.Assemblies;
using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using BindOpen.Logging.Logs;
using BindOpen.Scoping;
using BindOpen.Scoping.Script;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Meta;

/// <summary>
/// Provides extension methods for manipulating, querying, and evaluating <see cref="IBdoMetaData"/> elements.
/// </summary>
public static partial class BdoMetaDataExtensions
{
    /// <summary>
    /// Updates the specified metadata element from a reference item.
    /// </summary>
    /// <typeparam name="T">The type of metadata element.</typeparam>
    /// <param name="meta">The metadata element to update.</param>
    /// <param name="refItem">The source metadata element to update from.</param>
    /// <param name="areas">The areas to consider during the update.</param>
    /// <param name="updateModes">The update modes governing the synchronization.</param>
    /// <param name="log">Optional log used for tracking.</param>
    public static void Update<T>(
        this T meta,
        IBdoMetaData refItem,
        string[] areas = null,
        UpdateModes[] updateModes = null,
        IBdoLog log = null)
        where T : IBdoMetaData
    {
        if (meta != null && refItem != null)
        {
            updateModes ??= [UpdateModes.Incremental_AddMissingInTarget, UpdateModes.Incremental_UpdateCommon];

            if (updateModes.Has(UpdateModes.Incremental_UpdateCommon))
            {
                meta.WithDataType(refItem.DataType?.Clone<BdoDataType>());
                meta.WithReference(refItem.Reference?.Clone<BdoReference>());
                meta.WithData(refItem.GetData());
            }
        }
    }

    /// <summary>
    /// Assigns the specified group identifier to the metadata element's schema.
    /// </summary>
    /// <typeparam name="T">The type of metadata element.</typeparam>
    /// <param name="meta">The metadata element to update.</param>
    /// <param name="groupId">The group identifier to assign.</param>
    /// <returns>The updated metadata element for fluent chaining.</returns>
    public static T WithGroupId<T>(
        this T meta,
        string groupId)
        where T : IBdoMetaData
    {
        meta?.GetOrAddSpec()
            .WithGroupId(groupId);

        return meta;
    }

    /// <summary>
    /// Returns the schema of the specified metadata element, creating a new one if none exists.
    /// </summary>
    /// <param name="meta">The metadata element to inspect.</param>
    /// <returns>The existing or newly created <see cref="IBdoSchema"/>, or <see langword="null"/> if <paramref name="meta"/> is <see langword="null"/>.</returns>
    public static IBdoSchema GetOrAddSpec(this IBdoMetaData meta)
    {
        if (meta != null)
        {
            var schema = meta.Schema ??= BdoData.NewSchema();
            return schema;
        }

        return null;
    }

    /// <summary>
    /// Assigns a display label template or text to the metadata element's schema.
    /// </summary>
    /// <typeparam name="T">The type of metadata element.</typeparam>
    /// <param name="meta">The metadata element to update.</param>
    /// <param name="label">The label string or script expression to assign.</param>
    /// <returns>The updated metadata element for fluent chaining.</returns>
    public static T WithLabel<T>(
        this T meta,
        string label)
        where T : IBdoMetaData
    {
        meta?.GetOrAddSpec().Label = label;

        return meta;
    }

    /// <summary>
    /// Evaluates and returns the formatted display label of the specified metadata element.
    /// </summary>
    /// <param name="meta">The metadata element whose label is evaluated.</param>
    /// <param name="scope">The scope used for script evaluation.</param>
    /// <param name="varSet">Optional set of variables available during evaluation.</param>
    /// <param name="log">Optional log used for tracking.</param>
    /// <returns>The evaluated label string, or <see langword="null"/> if unavailable.</returns>
    public static string GetLabel(
        this IBdoMetaData meta,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (meta != null)
        {
            var localVarSet = BdoData.NewSet(varSet?.ToArray());
            localVarSet.Insert(BdoData.NewObject(BdoData.__VarName_This, meta));

            var exp = meta.GetOrAddSpec().Label.ToExpression();
            var label = scope?.Interpreter?.Evaluate<string>(exp, localVarSet, log);
            return label;
        }

        return null;
    }

    /// <summary>
    /// Casts the specified metadata element to <see cref="IBdoMetaSet"/> if applicable.
    /// </summary>
    /// <param name="meta">The metadata element to cast.</param>
    /// <returns>The metadata element as <see cref="IBdoMetaSet"/>, or <see langword="null"/>.</returns>
    public static IBdoMetaSet AsMetaSet(
        this IBdoMetaData meta)
        => meta as IBdoMetaSet;

    /// <summary>
    /// Returns the child metadata elements as an array when <paramref name="meta"/> is an <see cref="IBdoMetaSet"/>.
    /// </summary>
    /// <param name="meta">The metadata element to convert.</param>
    /// <returns>An array of child metadata elements, or <see langword="null"/> if not a set.</returns>
    public static IBdoMetaData[] ToArray(
        this IBdoMetaData meta)
        => meta.ToList()?.ToArray();

    /// <summary>
    /// Returns the child metadata elements as a list when <paramref name="meta"/> is an <see cref="IBdoMetaSet"/>.
    /// </summary>
    /// <param name="meta">The metadata element to convert.</param>
    /// <returns>A list of child metadata elements, or <see langword="null"/> if not a set.</returns>
    public static IList<IBdoMetaData> ToList(
        this IBdoMetaData meta)
    {
        if (meta is IBdoMetaSet metaSet)
        {
            return [.. metaSet];
        }

        return null;
    }

    /// <summary>
    /// Finds the first child schema of the specified parent whose condition is satisfied by the given metadata element.
    /// </summary>
    /// <param name="meta">The metadata element used as <c>$this</c> during condition evaluation.</param>
    /// <param name="parent">The parent schema containing candidate child schemas.</param>
    /// <param name="scope">The scope used for condition evaluation.</param>
    /// <param name="varSet">Optional variable set used for evaluation.</param>
    /// <param name="log">Optional log used for tracking.</param>
    /// <returns>The first matching child schema, the default unconditional child schema if any, or <see langword="null"/>.</returns>
    public static IBdoSchema FindChildSpec(
        this IBdoMetaData meta,
        IBdoSchema parent,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (parent?._Children != null)
        {
            var localVarSet = BdoData.NewSet(varSet?.ToArray());
            localVarSet.Insert(BdoData.NewObject(BdoData.__VarName_This, meta));

            foreach (var child in parent._Children)
            {
                if (child?.Condition != null && child.GetConditionValue(scope, localVarSet, log))
                {
                    return child;
                }
            }

            return parent._Children.FirstOrDefault(q => q.Condition == null);
        }

        return null;
    }

    /// <summary>
    /// Finds the first child schema of the specified parent whose condition is satisfied by the given metadata element, cast to <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The expected type of the child schema.</typeparam>
    /// <param name="meta">The metadata element used as <c>$this</c> during condition evaluation.</param>
    /// <param name="parent">The parent schema containing candidate child schemas.</param>
    /// <param name="scope">The scope used for condition evaluation.</param>
    /// <param name="varSet">Optional variable set used for evaluation.</param>
    /// <param name="log">Optional log used for tracking.</param>
    /// <returns>The matching child schema cast to <typeparamref name="T"/>, or <see langword="default"/>.</returns>
    public static T FindChildSpec<T>(
        this IBdoMetaData meta,
        IBdoSchema parent,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (meta != null)
        {
            return meta.FindChildSpec(parent, scope, varSet, log).As<T>();
        }

        return default;
    }

    /// <summary>
    /// Converts the elements of the specified metadata set into a typed <see cref="IBdoDictionary{TItem}"/>.
    /// </summary>
    /// <typeparam name="TItem">The type of values stored in the resulting dictionary.</typeparam>
    /// <param name="set">The metadata set to convert.</param>
    /// <param name="scope">The scope used for data resolution.</param>
    /// <param name="varSet">Optional variable set used for resolution.</param>
    /// <param name="log">Optional log used for tracking.</param>
    /// <returns>A dictionary mapping element names to their resolved values, or <see langword="null"/> if <paramref name="set"/> is <see langword="null"/>.</returns>
    public static IBdoDictionary<TItem> ToDictionary<TItem>(
        this IBdoMetaSet set,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (set == null) return null;

        var dictionary = BdoData.NewDictionary<TItem>();

        foreach (var meta in set)
        {
            var data = meta.GetData<TItem>(scope, varSet, log);
            dictionary.Add(meta.Name, data);
        }

        return dictionary;
    }

    /// <summary>
    /// Adds the specified child configurations to the parent configuration.
    /// </summary>
    /// <typeparam name="T">The type of the parent configuration.</typeparam>
    /// <param name="parent">The parent configuration to update.</param>
    /// <param name="children">The child configurations to add.</param>
    /// <returns>The updated parent configuration for fluent chaining.</returns>
    public static T AddChildren<T>(this T parent, params IBdoConfiguration[] children) where T : IBdoConfiguration
    {
        return parent.AddChildren<T, IBdoConfiguration>(children);
    }

    // --- Add & Insert -----------------------------------

    /// <summary>
    /// Adds the specified property items to the metadata object's <see cref="IBdoDetailed.Detail"/> set.
    /// </summary>
    /// <typeparam name="T">The type of the metadata object.</typeparam>
    /// <param name="metaObject">The target metadata object.</param>
    /// <param name="items">The items to convert and add.</param>
    /// <returns>The updated metadata object for fluent chaining.</returns>
    public static T Add<T>(this T metaObject, params object[] items)
        where T : class, IBdoMetaObject
    {
        ArgumentNullException.ThrowIfNull(metaObject);
        if (items == null || items.Length == 0) return metaObject;

        metaObject.Detail ??= BdoData.NewSet();
        metaObject.Detail.AddItems(items);

        foreach (var prop in metaObject.Detail)
        {
            if (prop != null && prop.Parent == null)
            {
                prop.Parent = metaObject;
            }
        }

        return metaObject;
    }

    /// <summary>
    /// Adds a property item with the specified key and value to the metadata object.
    /// </summary>
    /// <typeparam name="T">The type of the metadata object.</typeparam>
    /// <param name="metaObject">The target metadata object.</param>
    /// <param name="key">The key of the property item.</param>
    /// <param name="value">The value of the property item.</param>
    /// <returns>The updated metadata object for fluent chaining.</returns>
    public static T Add<T>(this T metaObject, string key, object value)
        where T : class, IBdoMetaObject
    {
        ArgumentNullException.ThrowIfNull(metaObject);
        metaObject.Detail ??= BdoData.NewSet();
        metaObject.Detail.AddItems(key, value);

        var added = metaObject.Detail[key];
        if (added != null)
        {
            added.Parent = metaObject;
        }

        return metaObject;
    }

    /// <summary>
    /// Adds the specified key-value pairs to the metadata object's <see cref="IBdoDetailed.Detail"/> set.
    /// </summary>
    /// <typeparam name="T">The type of the metadata object.</typeparam>
    /// <param name="metaObject">The target metadata object.</param>
    /// <param name="pairs">The key-value pairs to add.</param>
    /// <returns>The updated metadata object for fluent chaining.</returns>
    public static T Add<T>(this T metaObject, params KeyValuePair<string, object>[] pairs)
        where T : class, IBdoMetaObject
    {
        ArgumentNullException.ThrowIfNull(metaObject);
        if (pairs != null)
        {
            foreach (var pair in pairs)
            {
                metaObject.Add(pair.Key, pair.Value);
            }
        }

        return metaObject;
    }

    /// <summary>
    /// Adds the specified name-value tuples to the metadata object's <see cref="IBdoDetailed.Detail"/> set.
    /// </summary>
    /// <typeparam name="T">The type of the metadata object.</typeparam>
    /// <param name="metaObject">The target metadata object.</param>
    /// <param name="pairs">The name-value tuples to add.</param>
    /// <returns>The updated metadata object for fluent chaining.</returns>
    public static T Add<T>(this T metaObject, params (string Name, object Value)[] pairs)
        where T : class, IBdoMetaObject
    {
        ArgumentNullException.ThrowIfNull(metaObject);
        if (pairs != null)
        {
            foreach (var (name, value) in pairs)
            {
                metaObject.Add(name, value);
            }
        }

        return metaObject;
    }

    /// <summary>
    /// Adds the specified typed tuples to the metadata object's <see cref="IBdoDetailed.Detail"/> set.
    /// </summary>
    /// <typeparam name="T">The type of the metadata object.</typeparam>
    /// <param name="metaObject">The target metadata object.</param>
    /// <param name="pairs">The typed name-value triplets to add.</param>
    /// <returns>The updated metadata object for fluent chaining.</returns>
    public static T Add<T>(this T metaObject, params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : class, IBdoMetaObject
    {
        ArgumentNullException.ThrowIfNull(metaObject);
        if (pairs == null || pairs.Length == 0) return metaObject;

        metaObject.Detail ??= BdoData.NewSet();
        metaObject.Detail.AddItems(pairs);

        foreach (var (name, _, _) in pairs)
        {
            var added = metaObject.Detail[name];
            if (added != null)
            {
                added.Parent = metaObject;
            }
        }

        return metaObject;
    }

    /// <summary>
    /// Adds the specified metadata items to the metadata object's <see cref="IBdoDetailed.Detail"/> set.
    /// </summary>
    /// <typeparam name="T">The type of the metadata object.</typeparam>
    /// <param name="metaObject">The target metadata object.</param>
    /// <param name="items">The metadata items to add.</param>
    /// <returns>The updated metadata object for fluent chaining.</returns>
    public static T AddItems<T>(this T metaObject, params IBdoMetaData[] items)
        where T : class, IBdoMetaObject
    {
        ArgumentNullException.ThrowIfNull(metaObject);
        if (items == null || items.Length == 0) return metaObject;

        metaObject.Detail ??= BdoData.NewSet();

        foreach (var item in items)
        {
            if (item != null)
            {
                item.Parent = metaObject;
            }
        }

        BdoSetExtensions.AddItems(metaObject.Detail, items);

        return metaObject;
    }

    /// <summary>
    /// Converts the specified value into metadata if needed and adds it to the target metadata container.
    /// </summary>
    /// <typeparam name="T">The type of the target metadata container (<see cref="IBdoMetaSet"/> or <see cref="IBdoMetaObject"/>).</typeparam>
    /// <param name="target">The target metadata set or metadata object.</param>
    /// <param name="obj">The value or metadata item to insert.</param>
    /// <returns>The updated target instance for fluent chaining.</returns>
    public static T InsertData<T>(
        this T target,
        object obj)
        where T : class, IBdoMetaData
    {
        ArgumentNullException.ThrowIfNull(target);

        var meta = obj as IBdoMetaData ?? BdoData.NewMeta(obj);
        if (meta == null) return target;

        if (target is IBdoMetaSet metaSet)
        {
            BdoSetExtensions.AddItems(metaSet, meta);
        }
        else if (target is IBdoMetaObject metaObject)
        {
            if (target is not IBdoScriptword)
            {
                meta.Parent = target;
            }

            metaObject.Detail ??= BdoData.NewSet();
            BdoSetExtensions.AddItems(metaObject.Detail, meta);
        }

        return target;
    }
}