using BindOpen.Data.Assemblies;
using BindOpen.Data.Conditions;
using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using BindOpen.Scoping;
using BindOpen.Scoping.Script;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Meta;

/// <summary>
/// Represents a catalog element whose items are metadata entities.
/// </summary>
public class BdoMetaSet : BdoSet<IBdoMetaData>, IBdoMetaSet
{
    /// <summary>
    /// Explicitly converts an array of metadata elements into a new <see cref="BdoMetaSet"/> instance.
    /// </summary>
    /// <param name="elems">The metadata elements to include in the set.</param>
    public static explicit operator BdoMetaSet(IBdoMetaData[] elems)
        => BdoData.NewSet(elems);

    /// <summary>
    /// Explicitly converts a <see cref="BdoMetaSet"/> instance into an array of metadata elements.
    /// </summary>
    /// <param name="metaSet">The metadata set to convert.</param>
    public static explicit operator IBdoMetaData[](BdoMetaSet metaSet)
        => metaSet?.ToArray();

    /// <summary>
    /// Gets or sets the scope associated with this set.
    /// </summary>
    public IBdoScope Scope { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BdoMetaSet"/> class.
    /// </summary>
    public BdoMetaSet() : base()
    {
    }

    /// <summary>
    /// Gets or sets the metadata element with the specified key.
    /// </summary>
    /// <param name="key">The key of the metadata element.</param>
    /// <returns>The matching metadata element, or <see langword="default"/> if not found.</returns>
    public new IBdoMetaData this[string key]
    {
        get => Get(key);
        set => Insert(value?.WithName(key));
    }

    /// <summary>
    /// Gets the key of this instance.
    /// </summary>
    /// <returns>The value of <see cref="Name"/>.</returns>
    public override string Key() => Name;

    /// <summary>
    /// Gets or sets the name of this instance.
    /// </summary>
    [BdoProperty("name")]
    public string Name { get; set; }

    /// <summary>
    /// Returns the raw data value at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index (or <see cref="IIndexed.Index"/>) of the item.</param>
    /// <param name="scope">The scope to use for evaluation.</param>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The data value at the specified index, or <see langword="null"/> if not found.</returns>
    public object GetData(
        int index,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => GetData<object>(index, scope, varSet, log);

    /// <summary>
    /// Returns the typed raw data value at the specified index.
    /// </summary>
    /// <typeparam name="Q">The target type of the returned value.</typeparam>
    /// <param name="index">The zero-based index (or <see cref="IIndexed.Index"/>) of the item.</param>
    /// <param name="scope">The scope to use for evaluation.</param>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The typed data value at the specified index, or <see langword="default"/> if not found.</returns>
    public Q GetData<Q>(
        int index,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        var list = GetDataList(scope, varSet, log);
        var obj = list?.FirstOrDefault(q =>
            q is Q
            && q is IIndexed indexed
            && indexed.Index == index);

        if (obj == null)
        {
            obj = list?.GetAt(index);
            if (obj is not Q)
                obj = default;
        }

        return (Q)obj;
    }

    // Accessors ------------------------------------------

    /// <summary>
    /// Returns the metadata object with the specified key.
    /// </summary>
    /// <param name="key">The key of the metadata object.</param>
    /// <returns>The matching <see cref="IBdoMetaObject"/>, or <see langword="null"/> if not found.</returns>
    public IBdoMetaObject Object(string key = null)
        => Get<IBdoMetaObject>(key);

    /// <summary>
    /// Returns the metadata object at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the metadata object.</param>
    /// <returns>The matching <see cref="IBdoMetaObject"/>, or <see langword="null"/> if not found.</returns>
    public IBdoMetaObject Object(int index)
        => Get<IBdoMetaObject>(index);

    /// <summary>
    /// Returns the metadata scalar with the specified key.
    /// </summary>
    /// <param name="key">The key of the metadata scalar.</param>
    /// <returns>The matching <see cref="IBdoMetaScalar"/>, or <see langword="null"/> if not found.</returns>
    public IBdoMetaScalar Scalar(string key = null)
        => Get<IBdoMetaScalar>(key);

    /// <summary>
    /// Returns the metadata scalar at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the metadata scalar.</param>
    /// <returns>The matching <see cref="IBdoMetaScalar"/>, or <see langword="null"/> if not found.</returns>
    public IBdoMetaScalar Scalar(int index)
        => Get<IBdoMetaScalar>(index);

    /// <summary>
    /// Returns the metadata set with the specified key.
    /// </summary>
    /// <param name="key">The key of the metadata set.</param>
    /// <returns>The matching <see cref="IBdoMetaSet"/>, or <see langword="null"/> if not found.</returns>
    public IBdoMetaSet Composite(string key = null)
        => Get<IBdoMetaSet>(key);

    /// <summary>
    /// Returns the metadata set at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the metadata set.</param>
    /// <returns>The matching <see cref="IBdoMetaSet"/>, or <see langword="null"/> if not found.</returns>
    public IBdoMetaSet Composite(int index)
        => Get<IBdoMetaSet>(index);

    // Data -----------------------------------------------

    /// <summary>
    /// Retrieves a list of raw data values associated with the specified key.
    /// </summary>
    /// <param name="key">The key of the metadata item.</param>
    /// <param name="scope">The scope to use for evaluation.</param>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The list of raw data values, or <see langword="default"/> if not found.</returns>
    public IList<object> GetDataList(
        string key,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => Get(key) switch
        {
            IBdoMetaObject metaObject => metaObject.GetDataList(scope, varSet, log),
            IBdoMetaSet metaComposite => metaComposite.GetDataList(scope, varSet, log),
            IBdoMetaScalar metaScalar => metaScalar.GetDataList(scope, varSet, log),
            _ => default
        };

    /// <summary>
    /// Retrieves a typed list of raw data values associated with the specified key.
    /// </summary>
    /// <typeparam name="Q">The target type of the values.</typeparam>
    /// <param name="key">The key of the metadata item.</param>
    /// <param name="scope">The scope to use for evaluation.</param>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The typed list of raw data values, or <see langword="default"/> if not found.</returns>
    public IList<Q> GetDataList<Q>(
        string key,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => Get(key) switch
        {
            IBdoMetaObject metaObject => metaObject.GetDataList<Q>(scope, varSet, log),
            IBdoMetaSet metaComposite => metaComposite.GetDataList<Q>(scope, varSet, log),
            IBdoMetaScalar metaScalar => metaScalar.GetDataList<Q>(scope, varSet, log),
            _ => default
        };

    /// <summary>
    /// Retrieves the raw data value associated with the specified key.
    /// </summary>
    /// <param name="key">The key of the metadata item.</param>
    /// <param name="scope">The scope to use for evaluation.</param>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The raw data value, or <see langword="default"/> if not found.</returns>
    public object GetData(
        string key,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => Get(key) switch
        {
            IBdoMetaObject metaObject => metaObject.GetData(scope, varSet, log),
            IBdoMetaSet metaSet => metaSet.GetData(scope, varSet, log),
            IBdoMetaScalar metaScalar => metaScalar.GetData(scope, varSet, log),
            _ => default
        };

    /// <summary>
    /// Retrieves the typed raw data value associated with the specified key.
    /// </summary>
    /// <typeparam name="Q">The target type of the value.</typeparam>
    /// <param name="key">The key of the metadata item.</param>
    /// <param name="scope">The scope to use for evaluation.</param>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The typed raw data value, or <see langword="default"/> if not found.</returns>
    public Q GetData<Q>(
        string key,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => Get(key) switch
        {
            IBdoMetaObject metaObject => metaObject.GetData<Q>(scope, varSet, log),
            IBdoMetaSet metaComposite => metaComposite.GetData<Q>(scope, varSet, log),
            IBdoMetaScalar metaScalar => metaScalar.GetData<Q>(scope, varSet, log),
            _ => default
        };

    // Nodes / Members ------------------------------------

    /// <summary>
    /// Gets or sets the index of this instance.
    /// </summary>
    public int? Index { get; set; }

    /// <summary>
    /// Resolves and returns the underlying data object of this instance.
    /// </summary>
    /// <param name="scope">The scope to use for evaluation.</param>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The resolved data object, or a list of resolved item data values.</returns>
    protected virtual object DataObject(
        IBdoScope scope,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (Reference != null)
        {
            if (scope == null)
            {
                log?.AddEvent(BdoEventKinds.Warning, "Application scope missing");
                return default;
            }

            return scope.Interpreter.Evaluate<object>(Reference, varSet, log);
        }

        if (Items == null || Items.Count == 0)
            return new List<object>(0);

        var list = new List<object>(Items.Count);
        for (int i = 0; i < Items.Count; i++)
        {
            list.Add(Items[i]?.GetData(scope, varSet, log));
        }

        return list;
    }

    /// <summary>
    /// Retrieves the schema rule of the specified group using the provided scope.
    /// </summary>
    /// <param name="scope">The scope to use for evaluation.</param>
    /// <param name="groupId">The identifier of the rule group.</param>
    /// <param name="ruleKind">The kind of schema rule to retrieve.</param>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The matching <see cref="IBdoSchemaRule"/>, or <see langword="null"/> if not found.</returns>
    public IBdoSchemaRule GetSchemaRule(
        IBdoScope scope,
        string groupId,
        BdoSchemaRuleKinds ruleKind = BdoSchemaRuleKinds.Requirement,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (Schema != null)
        {
            var localVarSet = CreateScopedVarSet(varSet, BdoData.NewObject(BdoData.__VarName_This, this));
            return Schema.GetRule(groupId, ruleKind, scope, localVarSet, log);
        }

        return null;
    }

    /// <summary>
    /// Retrieves the schema rule of the specified group using the current <see cref="Scope"/>.
    /// </summary>
    /// <param name="groupId">The identifier of the rule group.</param>
    /// <param name="ruleKind">The kind of schema rule to retrieve.</param>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The matching <see cref="IBdoSchemaRule"/>, or <see langword="null"/> if not found.</returns>
    public IBdoSchemaRule GetSchemaRule(
        string groupId,
        BdoSchemaRuleKinds ruleKind = BdoSchemaRuleKinds.Requirement,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => GetSchemaRule(Scope, groupId, ruleKind, varSet, log);

    /// <summary>
    /// Updates this instance with the specified reference metadata item.
    /// </summary>
    /// <param name="refItem">The reference metadata item to update from.</param>
    /// <param name="updateModes">The update modes governing additions, updates, and removals.</param>
    /// <param name="log">Optional log parameter (currently unused).</param>
    public virtual void Update(
        IBdoMetaData refItem,
        UpdateModes[] updateModes = null,
        IBdoLog log = null)
    {
        if (refItem is IBdoSet<IBdoMetaData> set)
        {
            base.Update(set, updateModes);
        }
    }

    // Condition ------------------------------------------

    /// <summary>
    /// Gets or sets the condition of this instance.
    /// </summary>
    public IBdoCondition Condition
    {
        get => Schema?.Condition;
        set => this.GetOrAddSpec().Condition = value;
    }

    /// <summary>
    /// Evaluates the condition of this instance using the specified scope.
    /// </summary>
    /// <param name="scope">The scope to use for evaluation.</param>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns><see langword="true"/> if the condition evaluates to true or is not defined; otherwise, <see langword="false"/>.</returns>
    public bool GetConditionValue(
        IBdoScope scope,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (Condition != null)
        {
            var localVarSet = CreateScopedVarSet(varSet, BdoData.NewObject(BdoData.__VarName_This, this));
            return scope?.Interpreter?.Evaluate(Condition, localVarSet, log) == true;
        }

        return true;
    }

    /// <summary>
    /// Evaluates the condition of this instance using the current <see cref="Scope"/>.
    /// </summary>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns><see langword="true"/> if the condition evaluates to true or is not defined; otherwise, <see langword="false"/>.</returns>
    public bool GetConditionValue(
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => GetConditionValue(Scope, varSet, log);

    private static BdoMetaSet CreateScopedVarSet(IBdoMetaSet baseVarSet, IBdoMetaData thisMeta)
    {
        var localVarSet = BdoData.NewSet();
        if (baseVarSet?.Items != null)
        {
            for (int i = 0; i < baseVarSet.Items.Count; i++)
            {
                localVarSet.Insert(baseVarSet.Items[i]);
            }
        }

        localVarSet.Insert(thisMeta);
        return localVarSet;
    }

    // Items ----------------------------------------------

    /// <summary>
    /// Gets or sets the data mode of the set.
    /// </summary>
    public DataMode DataMode { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the set can be repeated.
    /// </summary>
    public bool IsRepeated { get; set; }

    /// <summary>
    /// Gets or sets the display label of the set.
    /// </summary>
    public string Label { get; set; }

    private readonly BdoMetaDataKind _metaDataKind = BdoMetaDataKind.Set;

    /// <summary>
    /// Gets the kind of the metadata; always <see cref="BdoMetaDataKind.Set"/>.
    /// </summary>
    public BdoMetaDataKind MetaDataKind => _metaDataKind;

    /// <summary>
    /// Gets or sets the parent metadata of the set.
    /// </summary>
    public IBdoMetaData Parent { get; set; }

    /// <summary>
    /// Gets or sets the reference used to resolve the set's value.
    /// </summary>
    public IBdoReference Reference { get; set; }

    /// <summary>
    /// Gets or sets the group identifier of the set.
    /// </summary>
    public string GroupId { get; set; }

    /// <summary>
    /// Gets or sets the data type associated with the set.
    /// </summary>
    public IBdoDataType DataType { get; set; }

    // Specification --------------------------------------

    /// <summary>
    /// Gets or sets the schema that describes the set.
    /// </summary>
    public IBdoSchema Schema { get; set; }

    /// <summary>
    /// Sets the data value of the set if the provided object is an <see cref="IBdoReference"/>.
    /// </summary>
    /// <param name="obj">The object to assign.</param>
    public virtual void SetData(object obj)
    {
        if (obj is IBdoReference reference)
        {
            Reference = reference;
        }
    }

    /// <summary>
    /// Gets the data value of the set using the specified scope.
    /// </summary>
    /// <param name="scope">The scope to use for evaluation.</param>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The resolved data value.</returns>
    public object GetData(
        IBdoScope scope,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => DataObject(scope, varSet, log);

    /// <summary>
    /// Gets the data value of the set using the current <see cref="Scope"/>.
    /// </summary>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The resolved data value.</returns>
    public object GetData(
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => DataObject(Scope, varSet, log);

    /// <summary>
    /// Gets the data value of the set as the specified type using the provided scope.
    /// </summary>
    /// <typeparam name="Q">The target type.</typeparam>
    /// <param name="scope">The scope to use for evaluation.</param>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The resolved data value cast to <typeparamref name="Q"/>.</returns>
    public Q GetData<Q>(
        IBdoScope scope,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => DataObject(scope, varSet, log).As<Q>();

    /// <summary>
    /// Gets the data value of the set as the specified type using the current <see cref="Scope"/>.
    /// </summary>
    /// <typeparam name="Q">The target type.</typeparam>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The resolved data value cast to <typeparamref name="Q"/>.</returns>
    public Q GetData<Q>(
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => DataObject(Scope, varSet, log).As<Q>();

    /// <summary>
    /// Gets the list of data values contained in the set using the specified scope.
    /// </summary>
    /// <param name="scope">The scope to use for evaluation.</param>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The list of data values, or <see langword="default"/> if a reference cannot be evaluated.</returns>
    public IList<object> GetDataList(
        IBdoScope scope,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (Reference != null)
        {
            if (scope == null)
            {
                log?.AddEvent(BdoEventKinds.Warning, "Application scope missing");
                return default;
            }

            var obj = scope.Interpreter.Evaluate<IEnumerable<object>>(Reference, varSet, log);
            return obj?.ToList();
        }

        if (Items == null || Items.Count == 0)
            return [];

        var list = new List<object>(Items.Count);
        for (int i = 0; i < Items.Count; i++)
        {
            var itemList = Items[i]?.GetDataList(scope, varSet, log);
            if (itemList != null)
            {
                list.AddRange(itemList);
            }
        }

        return list;
    }

    /// <summary>
    /// Gets the list of data values contained in the set using the current <see cref="Scope"/>.
    /// </summary>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The list of data values, or <see langword="default"/> if a reference cannot be evaluated.</returns>
    public IList<object> GetDataList(
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => GetDataList(Scope, varSet, log);

    /// <summary>
    /// Gets the list of data values contained in the set as the specified type using the provided scope.
    /// </summary>
    /// <typeparam name="Q">The target type of the values.</typeparam>
    /// <param name="scope">The scope to use for evaluation.</param>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The typed list of data values, or <see langword="default"/> if a reference cannot be evaluated.</returns>
    public IList<Q> GetDataList<Q>(
        IBdoScope scope,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (Reference != null)
        {
            if (scope == null)
            {
                log?.AddEvent(BdoEventKinds.Warning, "Application scope missing");
                return default;
            }

            var obj = scope.Interpreter.Evaluate<IEnumerable<Q>>(Reference, varSet, log);
            return obj?.ToList();
        }

        if (Items == null || Items.Count == 0)
            return [];

        var list = new List<Q>(Items.Count);
        for (int i = 0; i < Items.Count; i++)
        {
            var itemList = Items[i]?.GetDataList<Q>(scope, varSet, log);
            if (itemList != null)
            {
                list.AddRange(itemList);
            }
        }

        return list;
    }

    /// <summary>
    /// Gets the list of data values contained in the set as the specified type using the current <see cref="Scope"/>.
    /// </summary>
    /// <typeparam name="Q">The target type of the values.</typeparam>
    /// <param name="varSet">The variable set to use for evaluation.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The typed list of data values, or <see langword="default"/> if a reference cannot be evaluated.</returns>
    public IList<Q> GetDataList<Q>(
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => GetDataList<Q>(Scope, varSet, log);

    // Accessors ------------------------------------------

    /// <summary>
    /// Returns a string representation of the set; always an empty string.
    /// </summary>
    /// <returns>An empty string.</returns>
    public override string ToString()
        => string.Empty;

    /// <summary>
    /// Creates a copy of this set.
    /// </summary>
    /// <returns>A cloned <see cref="BdoMetaSet"/> instance.</returns>
    public override object Clone()
        => base.Clone().As<BdoMetaSet>();
}