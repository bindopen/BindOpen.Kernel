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
/// This class represents a catalog element whose elements are metadata entities.
/// </summary>
public class BdoMetaSet : BdoSet<IBdoMetaData>, IBdoMetaSet
{
    /// <summary>
    /// Converts from data element array.
    /// </summary>
    public static explicit operator BdoMetaSet(IBdoMetaData[] elems)
        => BdoData.NewSet(elems);

    /// <summary>
    /// Converts to data element array.
    /// </summary>
    public static explicit operator IBdoMetaData[](BdoMetaSet metaSet)
        => metaSet?.ToArray();

    /// <summary>
    /// The scope of the service.
    /// </summary>
    public IBdoScope Scope { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="BdoMetaSet"/> class.
    /// </summary>
    public BdoMetaSet() : base()
    {
    }

    /// <summary>
    /// Gets or sets the element with the specified name.
    /// </summary>
    public new IBdoMetaData this[string key]
    {
        get => Get(key);
        set => Insert(value.WithName(key));
    }

    /// <summary>
    /// Gets the key of this instance.
    /// </summary>
    public override string Key() => Name;

    /// <summary>
    /// Gets or sets the name of this instance.
    /// </summary>
    [BdoProperty("name")]
    public string Name { get; set; }

    /// <summary>
    /// Returns the item object at the specified index.
    /// </summary>
    public object GetData(
        int index,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => GetData<object>(index, scope, varSet, log);

    /// <summary>
    /// Returns the typed item at the specified index.
    /// </summary>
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
    public IBdoMetaObject Object(string key = null)
        => Get<IBdoMetaObject>(key);

    /// <summary>
    /// Returns the metadata object at the specified index.
    /// </summary>
    public IBdoMetaObject Object(int index)
        => Get<IBdoMetaObject>(index);

    /// <summary>
    /// Returns the metadata scalar with the specified key.
    /// </summary>
    public IBdoMetaScalar Scalar(string key = null)
        => Get<IBdoMetaScalar>(key);

    /// <summary>
    /// Returns the metadata scalar at the specified index.
    /// </summary>
    public IBdoMetaScalar Scalar(int index)
        => Get<IBdoMetaScalar>(index);

    /// <summary>
    /// Returns the metadata set with the specified key.
    /// </summary>
    public IBdoMetaSet Composite(string key = null)
        => Get<IBdoMetaSet>(key);

    /// <summary>
    /// Returns the metadata set at the specified index.
    /// </summary>
    public IBdoMetaSet Composite(int index)
        => Get<IBdoMetaSet>(index);

    // Data -----------------------------------------------

    /// <summary>
    /// Retrieves a list of raw data values associated with the specified key.
    /// </summary>
    public IList<object> GetDataList(
        string key,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        var meta = Get(key);
        if (meta is IBdoMetaObject metaObject)
            return metaObject.GetDataList(scope, varSet, log);
        if (meta is IBdoMetaSet metaComposite)
            return metaComposite.GetDataList(scope, varSet, log);
        if (meta is IBdoMetaScalar metaScalar)
            return metaScalar.GetDataList(scope, varSet, log);

        return default;
    }

    /// <summary>
    /// Retrieves a typed list of raw data values associated with the specified key.
    /// </summary>
    public IList<Q> GetDataList<Q>(
        string key,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        var meta = Get(key);
        if (meta is IBdoMetaObject metaObject)
            return metaObject.GetDataList<Q>(scope, varSet, log);
        if (meta is IBdoMetaSet metaComposite)
            return metaComposite.GetDataList<Q>(scope, varSet, log);
        if (meta is IBdoMetaScalar metaScalar)
            return metaScalar.GetDataList<Q>(scope, varSet, log);

        return default;
    }

    /// <summary>
    /// Retrieves the raw data value associated with the specified key.
    /// </summary>
    public object GetData(
        string key,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        var meta = Get(key);
        if (meta is IBdoMetaObject metaObject)
            return metaObject.GetData(scope, varSet, log);
        if (meta is IBdoMetaSet metaSet)
            return metaSet.GetData(scope, varSet, log);
        if (meta is IBdoMetaScalar metaScalar)
            return metaScalar.GetData(scope, varSet, log);

        return default;
    }

    /// <summary>
    /// Retrieves the typed raw data value associated with the specified key.
    /// </summary>
    public Q GetData<Q>(
        string key,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        var meta = Get(key);
        if (meta is IBdoMetaObject metaObject)
            return metaObject.GetData<Q>(scope, varSet, log);
        if (meta is IBdoMetaSet metaComposite)
            return metaComposite.GetData<Q>(scope, varSet, log);
        if (meta is IBdoMetaScalar metaScalar)
            return metaScalar.GetData<Q>(scope, varSet, log);

        return default;
    }

    // Nodes / Members ------------------------------------

    /// <summary>
    /// Gets or sets the index of this instance.
    /// </summary>
    public int? Index { get; set; }

    /// <summary>
    /// Resolves and returns the underlying data object of this instance.
    /// </summary>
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
            return Schema?.GetRule(groupId, ruleKind, scope, localVarSet, log);
        }

        return null;
    }

    /// <summary>
    /// Retrieves the schema rule of the specified group.
    /// </summary>
    public IBdoSchemaRule GetSchemaRule(
        string groupId,
        BdoSchemaRuleKinds ruleKind = BdoSchemaRuleKinds.Requirement,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => GetSchemaRule(Scope, groupId, ruleKind, varSet, log);

    /// <summary>
    /// Updates this instance with the specified reference item.
    /// </summary>
    public virtual void Update(
        IBdoMetaData refItem,
        string[] areas = null,
        UpdateModes[] updateModes = null,
        IBdoLog log = null)
    {
        if (refItem is IBdoSet<IBdoMetaData> set)
        {
            base.Update(set, areas, updateModes, log);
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
    /// Evaluates the condition of this instance.
    /// </summary>
    public bool GetConditionValue(
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => GetConditionValue(Scope, varSet, log);

    private static IBdoMetaSet CreateScopedVarSet(IBdoMetaSet baseVarSet, IBdoMetaData thisMeta)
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
    /// <value>The data mode.</value>
    public DataMode DataMode { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the set can be repeated.
    /// </summary>
    /// <value><c>true</c> if the set can be repeated; otherwise, <c>false</c>.</value>
    public bool IsRepeated { get; set; }

    /// <summary>
    /// Gets or sets the display label of the set.
    /// </summary>
    /// <value>The label.</value>
    public string Label { get; set; }

    /// <summary>
    /// Gets the kind of the meta data; always <see cref="BdoMetaDataKind.Set"/>.
    /// </summary>
    /// <value>The kind of the meta data.</value>
    public BdoMetaDataKind MetaDataKind => BdoMetaDataKind.Set;

    /// <summary>
    /// Gets or sets the parent meta data of the set.
    /// </summary>
    /// <value>The parent meta data.</value>
    public IBdoMetaData Parent { get; set; }

    /// <summary>
    /// Gets or sets the reference for resolving the set's value.
    /// </summary>
    /// <value>The reference.</value>
    public IBdoReference Reference { get; set; }

    /// <summary>
    /// Gets or sets the group identifier of the set.
    /// </summary>
    /// <value>The group identifier.</value>
    public string GroupId { get; set; }

    /// <summary>
    /// Gets or sets the data type associated with the set.
    /// </summary>
    /// <value>The data type.</value>
    public IBdoDataType DataType { get; set; }

    // Specification --------------------------------------

    /// <summary>
    /// Gets or sets the schema that describes the set.
    /// </summary>
    /// <value>The schema.</value>
    public IBdoSchema Schema { get; set; }

    /// <summary>
    /// Sets the initial data value of the set.
    /// </summary>
    /// <param name="obj">The object to set.</param>
    public virtual void SetData(object obj)
    {
        if (obj is IBdoReference reference)
        {
            Reference = reference;
        }
    }

    /// <summary>
    /// Gets the data value of the set.
    /// </summary>
    /// <param name="scope">The scope to use.</param>
    /// <param name="varSet">The variable set to use.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The data value.</returns>
    public object GetData(
        IBdoScope scope,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => DataObject(scope, varSet, log);

    /// <summary>
    /// Gets the data value of the set using the current scope.
    /// </summary>
    /// <param name="varSet">The variable set to use.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The data value.</returns>
    public object GetData(
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => DataObject(Scope, varSet, log);

    /// <summary>
    /// Gets the data value of the set as the specified type.
    /// </summary>
    /// <typeparam name="Q">The target type.</typeparam>
    /// <param name="scope">The scope to use.</param>
    /// <param name="varSet">The variable set to use.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The data value.</returns>
    public Q GetData<Q>(
        IBdoScope scope,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => DataObject(scope, varSet, log).As<Q>();

    /// <summary>
    /// Gets the data value of the set as the specified type, using the current scope.
    /// </summary>
    /// <typeparam name="Q">The target type.</typeparam>
    /// <param name="varSet">The variable set to use.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The data value.</returns>
    public Q GetData<Q>(
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => DataObject(Scope, varSet, log).As<Q>();

    /// <summary>
    /// Gets the list of data values contained in the set.
    /// </summary>
    /// <param name="scope">The scope to use.</param>
    /// <param name="varSet">The variable set to use.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The list of data values.</returns>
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
            return new List<object>(0);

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
    /// Gets the list of data values contained in the set, using the current scope.
    /// </summary>
    /// <param name="varSet">The variable set to use.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The list of data values.</returns>
    public IList<object> GetDataList(
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => GetDataList(Scope, varSet, log);

    /// <summary>
    /// Gets the list of data values contained in the set as the specified type.
    /// </summary>
    /// <typeparam name="Q">The target type of the values.</typeparam>
    /// <param name="scope">The scope to use.</param>
    /// <param name="varSet">The variable set to use.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The list of data values.</returns>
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
            return new List<Q>(0);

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
    /// Gets the list of data values contained in the set as the specified type, using the current scope.
    /// </summary>
    /// <typeparam name="Q">The target type of the values.</typeparam>
    /// <param name="varSet">The variable set to use.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The list of data values.</returns>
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
    /// Creates a shallow copy of the set.
    /// </summary>
    /// <returns>A clone of this set.</returns>
    public override object Clone()
        => base.Clone().As<BdoMetaSet>();
}