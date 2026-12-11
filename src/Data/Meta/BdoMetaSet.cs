using BindOpen.Data.Assemblies;
using BindOpen.Data.Conditions;
using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using BindOpen.Logging;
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
    /// <param name="elems">The elements to consider.</param>
    public static explicit operator BdoMetaSet(IBdoMetaData[] elems)
    {
        return BdoData.NewSet(elems);
    }

    /// <summary>
    /// Converts to data element array.
    /// </summary>
    /// <param name="metaSet">The metaSet parameter.</param>
    public static explicit operator IBdoMetaData[](BdoMetaSet metaSet)
    {
        return metaSet?.ToArray();
    }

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
        set
        {
            Insert(value.WithName(key));
        }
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
    /// <param name="index">The index parameter.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>Returns the item at the specified index.</returns>
    public object GetData(
        int index,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        return GetData<object>(index, scope, varSet, log);
    }

    /// <summary>
    /// Returns the typed item at the specified index.
    /// </summary>
    /// <typeparam name="Q">The type of the item to return.</typeparam>
    /// <param name="index">The index parameter.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>Returns the item at the specified index.</returns>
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
        var meta = this[key];
        if (meta is IBdoMetaObject metaObject)
            return metaObject.GetDataList(scope, varSet, log);
        else if (meta is IBdoMetaSet metaComposite)
            return metaComposite.GetDataList(scope, varSet, log);
        else if (meta is IBdoMetaScalar metaScalar)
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
        var meta = this[key];
        if (meta is IBdoMetaObject metaObject)
            return metaObject.GetDataList<Q>(scope, varSet, log);
        else if (meta is IBdoMetaSet metaComposite)
            return metaComposite.GetDataList<Q>(scope, varSet, log);
        else if (meta is IBdoMetaScalar metaScalar)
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
        var meta = this[key];
        if (meta is IBdoMetaObject metaObject)
            return metaObject.GetData(scope, varSet, log);
        else if (meta is IBdoMetaSet metaSet)
            return metaSet.GetData(scope, varSet, log);
        else if (meta is IBdoMetaScalar metaScalar)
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
        var meta = this[key];
        if (meta is IBdoMetaObject metaObject)
            return metaObject.GetData<Q>(scope, varSet, log);
        else if (meta is IBdoMetaSet metaComposite)
            return metaComposite.GetData<Q>(scope, varSet, log);
        else if (meta is IBdoMetaScalar metaScalar)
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

        var list = new List<object>();
        foreach (var item in Items ?? [])
        {
            list.Add(item?.GetData(scope, varSet, log));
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
            var localVarSet = BdoData.NewSet(varSet?.ToArray());
            localVarSet.AddItems(BdoData.NewObject(BdoData.__VarName_This, this));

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
    /// Inserts the specified metadata item into this set.
    /// </summary>
    public override IBdoMetaData Insert(IBdoMetaData item)
    {
        base.Insert(item);

        return item;
    }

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
            BdoSetExtensions.Update(this, set, updateModes, areas, log);
        }
    }

    // Condition ------------------------------------------

    /// <summary>
    /// Gets or sets the condition of this instance.
    /// </summary>
    public IBdoCondition Condition
    {
        get => Schema?.Condition;
        set
        {
            this.GetOrAddSpec().Condition = value;
        }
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
            var localVarSet = BdoData.NewSet(varSet?.ToArray());
            localVarSet.AddItems(BdoData.__VarName_This, this);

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

    // Items ----------------------------------------------

    /// <summary>
    /// Gets or sets the data mode of this instance.
    /// </summary>
    public DataMode DataMode { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this instance is repeated in a set.
    /// </summary>
    public bool IsRepeated { get; set; }

    /// <summary>
    /// Gets or sets the label of this instance.
    /// </summary>
    public string Label { get; set; }

    /// <summary>
    /// Gets the metadata kind of this instance.
    /// </summary>
    public BdoMetaDataKind MetaDataKind => BdoMetaDataKind.Set;

    /// <summary>
    /// Gets or sets the parent metadata of this instance.
    /// </summary>
    public IBdoMetaData Parent { get; set; }

    /// <summary>
    /// Gets or sets the reference of this instance.
    /// </summary>
    public IBdoReference Reference { get; set; }

    /// <summary>
    /// Gets or sets the group identifier of this instance.
    /// </summary>
    public string GroupId { get; set; }

    /// <summary>
    /// Gets or sets the data type of this instance.
    /// </summary>
    public IBdoDataType DataType { get; set; }

    // Specification --------------------------------------

    /// <summary>
    /// Gets or sets the schema of this instance.
    /// </summary>
    public IBdoSchema Schema { get; set; }

    /// <summary>
    /// Sets the data of this instance.
    /// </summary>
    public virtual void SetData(object obj)
    {
        if (obj is IBdoReference reference)
        {
            Reference = reference;
        }
    }

    /// <summary>
    /// Returns the resolved data object of this instance using the specified scope.
    /// </summary>
    public object GetData(
        IBdoScope scope,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => DataObject(scope, varSet, log);

    /// <summary>
    /// Returns the resolved data object of this instance.
    /// </summary>
    public object GetData(
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => DataObject(Scope, varSet, log);

    /// <summary>
    /// Returns the typed data object of this instance using the specified scope.
    /// </summary>
    public Q GetData<Q>(
        IBdoScope scope,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => DataObject(scope, varSet, log).As<Q>();

    /// <summary>
    /// Returns the typed data object of this instance.
    /// </summary>
    public Q GetData<Q>(
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => DataObject(Scope, varSet, log).As<Q>();

    /// <summary>
    /// Returns the list of data values using the specified scope.
    /// </summary>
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

        var list = new List<object>();
        foreach (var item in Items ?? [])
        {
            var itemList = item?.GetDataList(scope, varSet, log);
            if (itemList != null)
            {
                list.AddRange(itemList);
            }
        }
        return list;
    }

    /// <summary>
    /// Returns the list of data values.
    /// </summary>
    public IList<object> GetDataList(
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => GetDataList(Scope, varSet, log);

    /// <summary>
    /// Returns the typed list of data values using the specified scope.
    /// </summary>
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

        var list = new List<Q>();
        foreach (var item in Items ?? [])
        {
            var itemList = item?.GetDataList<Q>(scope, varSet, log);
            if (itemList != null)
            {
                list.AddRange(itemList);
            }
        }
        return list;
    }

    /// <summary>
    /// Returns the typed list of data values.
    /// </summary>
    public IList<Q> GetDataList<Q>(
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => GetDataList<Q>(Scope, varSet, log);

    // Accessors ------------------------------------------

    /// <summary>
    /// Returns a text representation of this instance.
    /// </summary>
    public override string ToString()
    {
        return string.Empty;
    }

    /// <summary>
    /// Creates a clone of this instance.
    /// </summary>
    public override object Clone()
    {
        var el = base.Clone().As<BdoMetaSet>();
        return el;
    }
}