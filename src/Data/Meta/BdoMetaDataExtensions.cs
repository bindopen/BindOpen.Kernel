using BindOpen.Data.Assemblies;
using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using BindOpen.Logging;
using BindOpen.Scoping;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Meta;

/// <summary>
/// This class represents a meta data.
/// </summary>
public static partial class BdoMetaDataExtensions
{
    /// <summary>
    /// Updates the specified meta data from the specified reference item.
    /// </summary>
    /// <param name="meta">The meta data to update.</param>
    /// <param name="refItem">The reference item to update from.</param>
    /// <param name="areas">The areas to consider.</param>
    /// <param name="updateModes">The update modes to consider.</param>
    /// <param name="log">The log to populate.</param>
    public static void Update<T>(
        this T meta,
        IBdoMetaData refItem,
        string[] areas = null,
        UpdateModes[] updateModes = null,
        IBdoLog log = null)
        where T : IBdoMetaData
    {
        if (meta != null)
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
    /// 
    /// </summary>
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
    /// Returns or adds the schema of the specified meta data.
    /// </summary>
    /// <param name="meta">The meta data to consider.</param>
    /// <returns>Returns the schema of the specified meta data.</returns>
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
    /// 
    /// </summary>
    public static T WithLabel<T>(
        this T meta,
        string label)
        where T : IBdoMetaData
    {
        meta?.GetOrAddSpec().Label = label;

        return meta;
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

    /// <summary>
    /// 
    /// </summary>
    public static string GetLabel(
        this IBdoMetaData meta,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (meta != null)
        {
            varSet ??= BdoData.NewSet();
            varSet.Add((BdoData.__VarName_This, meta));

            var exp = meta.GetOrAddSpec().Label.ToExpression();
            var label = scope?.Interpreter?.Evaluate<string>(exp, varSet, log);
            return label;
        }

        return null;
    }

    /// <summary>
    /// Creates a meta data of the specified object.
    /// </summary>
    /// <param name="meta">The meta data.</param>
    /// <param name="name">The name to consider.</param>
    /// <param name="items">The items to consider.</param>
    public static IBdoMetaSet AsMetaSet(
        this IBdoMetaData meta)
        => meta as IBdoMetaSet;

    /// <summary>
    /// Creates a data element list from a dynamic object.
    /// </summary>
    /// <param name="meta">The meta data.</param>
    /// <param name="obj">The objet to consider.</param>
    public static IBdoMetaData[] ToArray(
        this IBdoMetaData meta)
        => meta.ToList()?.ToArray();

    /// <summary>
    /// Creates a data element list from a dynamic object.
    /// </summary>
    /// <param name="meta">The meta data.</param>
    /// <param name="obj">The objet to consider.</param>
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
    /// Finds the first child schema of the specified parent whose condition is met by the specified meta data.
    /// </summary>
    /// <param name="meta">The meta data to consider.</param>
    /// <param name="parent">The parent schema to search.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>Returns the matching child schema, or the default child if no condition matches.</returns>
    public static IBdoSchema FindChildSpec(
        this IBdoMetaData meta,
        IBdoSchema parent,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        {
            if (parent?._Children != null)
            {
                var localVarSet = BdoData.NewSet(varSet?.ToArray());
                localVarSet.Add(BdoData.__VarName_This, meta);

                foreach (var child in parent._Children)
                {
                    if (child?.Condition != null && child.GetConditionValue(scope, localVarSet, log))
                    {
                        return child;
                    }
                }

                // otherwise we return the default child

                return parent._Children.FirstOrDefault(q => q.Condition == null);
            }

            return null;
        }
    }

    /// <summary>
    /// Finds the first child schema of the specified parent whose condition is met by the specified meta data.
    /// </summary>
    /// <param name="meta">The meta data to consider.</param>
    /// <param name="parent">The parent schema to search.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to populate.</param>
    /// <typeparam name="T">The expected type of the child schema.</typeparam>
    /// <returns>Returns the matching child schema, or the default child if no condition matches.</returns>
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
    /// Creates a dictionary of the items of the specified set.
    /// </summary>
    /// <param name="set">The set of items to consider.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to populate.</param>
    /// <typeparam name="TItem">The item type of the resulting dictionary.</typeparam>
    /// <returns>Returns a dictionary of the items of the specified set.</returns>
    public static ITBdoDictionary<TItem> ToDictionary<TItem>(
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
}
