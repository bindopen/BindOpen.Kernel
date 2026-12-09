using BindOpen.Data.Assemblies;
using BindOpen.Data.Conditions;
using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using BindOpen.Logging;
using BindOpen.Scoping;
using System.Collections.Generic;
using System.Linq;
namespace BindOpen.Data.Meta;

/// <summary>
/// This class represents a catalog el that is an el whose els are entities.
/// </summary>
public class BdoMetaSet : TBdoSet<IBdoMetaData>, IBdoMetaSet
{
    /// <summary>
    /// Converts from data element array.
    /// </summary>
    /// <param name="elems">The elems to consider.</param>
    public static explicit operator BdoMetaSet(IBdoMetaData[] elems)
    {
        return BdoData.NewSet(elems);
    }

    /// <summary>
    /// Converts from data element array.
    /// </summary>
    /// <param name="metaSet">The metaSet parameter.</param>
    /// <param name="elems">The elems to consider.</param>
    public static explicit operator IBdoMetaData[](BdoMetaSet metaSet)
    {
        return metaSet?.ToArray();
    }

    /// <summary>
    /// The scope of the service.
    /// </summary>
    public IBdoScope Scope { get; set; }

    /// <summary>
    /// Initializes a new instance of the BdoMetaSet class.
    /// </summary>
    public BdoMetaSet() : base()
    {
    }

    /// <summary>
    /// Returns the element with the specified name.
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
    /// 
    /// </summary>
    public override string Key() => Name;

    /// <summary>
    /// 
    /// </summary>
    [BdoProperty("name")]
    public string Name { get; set; }

    /// <summary>
    /// Returns the item object of this instance.
    /// </summary>
    /// <param name="index">The index parameter.</param>
    /// <param name="log">The log to populate.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <returns>Returns the items of this instance.</returns>
    public object GetData(
        int index,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        var obj = GetData<object>(index, scope, varSet, log); ;
        return obj;
    }

    /// <summary>
    /// Returns the item object of this instance.
    /// </summary>
    /// <param name="index">The index parameter.</param>
    /// <param name="log">The log to populate.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <returns>Returns the items of this instance.</returns>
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
    /// Returns the specified item of this instance.
    /// </summary>
    /// <param name="key">The key to consider.</param>
    /// <returns>Returns the item of this instance.</returns>
    public IBdoMetaObject Object(
        string key = null)
        => Get<IBdoMetaObject>(key);

    /// <summary>
    /// Returns the specified item of this instance.
    /// </summary>
    /// <param name="index">The index to consider.</param>
    /// <returns>Returns the item of this instance.</returns>
    public IBdoMetaObject Object(
        int index)
        => Get<IBdoMetaObject>(index);

    /// <summary>
    /// Returns the specified item of this instance.
    /// </summary>
    /// <param name="key">The key to consider.</param>
    /// <returns>Returns the item of this instance.</returns>
    public IBdoMetaScalar Scalar(
        string key = null)
        => Get<IBdoMetaScalar>(key);

    /// <summary>
    /// Returns the specified item of this instance.
    /// </summary>
    /// <param name="index">The index to consider.</param>
    /// <returns>Returns the item of this instance.</returns>
    public IBdoMetaScalar Scalar(
        int index)
        => Get<IBdoMetaScalar>(index);

    /// <summary>
    /// Returns the specified item of this instance.
    /// </summary>
    /// <param name="key">The key to consider.</param>
    /// <returns>Returns the item of this instance.</returns>
    public IBdoMetaSet Composite(
        string key = null)
        => Get<IBdoMetaSet>(key);

    /// <summary>
    /// Returns the specified item of this instance.
    /// </summary>
    /// <param name="index">The index to consider.</param>
    /// <returns>Returns the item of this instance.</returns>
    public IBdoMetaSet Composite(
        int index)
        => Get<IBdoMetaSet>(index);

    // Data

    /// <summary>
    /// 
    /// </summary>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="key">The key parameter.</param>
    /// <param name="elementSet"></param>
    /// <param name="scope"></param>
    /// <param name="metaSet"></param>
    /// <param name="log">The BindOpen log used for tracking.</param>
    /// <returns></returns>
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
    /// 
    /// </summary>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="key">The key parameter.</param>
    /// <typeparam name="Q"></typeparam>
    /// <param name="elementSet"></param>
    /// <param name="scope"></param>
    /// <param name="metaSet"></param>
    /// <param name="log">The BindOpen log used for tracking.</param>
    /// <returns></returns>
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
    /// 
    /// </summary>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="key">The key parameter.</param>
    /// <param name="element"></param>
    /// <param name="scope"></param>
    /// <param name="metaSet"></param>
    /// <param name="log">The BindOpen log used for tracking.</param>
    /// <returns></returns>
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
    /// 
    /// </summary>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="key">The key parameter.</param>
    /// <param name="elementSet"></param>
    /// <param name="scope"></param>
    /// <param name="metaSet"></param>
    /// <param name="log">The BindOpen log used for tracking.</param>
    /// <returns></returns>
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

    // Nodes / Members ----------------------------------

    /// <summary>
    /// 
    /// </summary>
    public int? Index { get; set; }

    /// <summary>
    /// Returns the item object of this instance.
    /// </summary>
    /// <param name="log">The log to populate.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <returns>Returns the items of this instance.</returns>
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
            }
            else
            {
                var obj = scope.Interpreter.Evaluate<object>(Reference, varSet, log);
                return obj;
            }
        }
        else
        {
            var list = new List<object>();
            foreach (var item in Items ?? new List<IBdoMetaData>())
            {
                list.Add(item?.GetData(scope, varSet, log));
            }
            return list;
        }

        return default;
    }

    /// <summary>
    /// The item requirement level of this instance.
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
            localVarSet.Add(BdoData.__VarName_This, this);

            var rule = Schema?.GetRule(groupId, ruleKind, scope, localVarSet, log);

            return rule;
        }

        return null;
    }

    /// <summary>
    /// Returns the schema rule of the specified group.
    /// </summary>
    /// <param name="groupId">The identifier of the group to consider.</param>
    /// <param name="ruleKind">The kind of the rule to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>Returns the schema rule of the specified group.</returns>
    public IBdoSchemaRule GetSchemaRule(
        string groupId,
        BdoSchemaRuleKinds ruleKind = BdoSchemaRuleKinds.Requirement,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => GetSchemaRule(Scope, groupId, ruleKind, varSet, log);

    /// <summary>
    /// Adds the specified item.
    /// </summary>
    /// <param name="item">The item of the item to add.</param>
    /// <returns>Returns the new item that has been added.
    /// Returns null if the new item is null or else its name is null.</returns>
    /// <remarks>The new item must have a name.</remarks>
    public override IBdoMetaData Insert(IBdoMetaData item)
    {
        base.Insert(item);

        return item;
    }

    /// <summary>
    /// Updates this instance with the specified reference item.
    /// </summary>
    /// <param name="refItem">The reference item to update with.</param>
    /// <param name="areas">The areas to consider.</param>
    /// <param name="updateModes">The update modes to consider.</param>
    /// <param name="log">The log to populate.</param>
    public virtual void Update(
        IBdoMetaData refItem,
        string[] areas = null,
        UpdateModes[] updateModes = null,
        IBdoLog log = null)
    {
        if (refItem is IBdoSet<IBdoMetaData> set)
        {
            TBdoSetExtensions.Update(this, set, updateModes, areas, log);
        }
    }

    // Condition ----------------------------------------

    /// <summary>
    /// The condition of this instance.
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
    /// The item requirement level of this instance.
    /// </summary>
    public bool GetConditionValue(
        IBdoScope scope,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (Condition != null)
        {
            var localVarSet = BdoData.NewSet(varSet?.ToArray());
            localVarSet.Add(BdoData.__VarName_This, this);

            var b = scope?.Interpreter?.Evaluate(Condition, localVarSet, log) == true;

            return b;
        }

        return true;
    }

    /// <summary>
    /// Returns the condition value of this instance.
    /// </summary>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>Returns true if the condition of this instance is met, otherwise false.</returns>
    public bool GetConditionValue(
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => GetConditionValue(Scope, varSet, log);

    // Items --------------------------------------------

    /// <summary>
    /// The label of this instance.
    /// </summary>
    public DataMode DataMode { get; set; }

    /// <summary>
    /// Indicates whether this instance is repeated in a set.
    /// </summary>
    public bool IsRepeated { get; set; }

    /// <summary>
    /// The label of this instance.
    /// </summary>
    public string Label { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public BdoMetaDataKind MetaDataKind
    {
        get => BdoMetaDataKind.Set;
    }

    /// <summary>
    /// 
    /// </summary>
    public IBdoMetaData Parent { get; set; }

    /// <summary>
    /// The script of this instance.
    /// </summary>
    public IBdoReference Reference { get; set; }

    /// <summary>
    /// The identifier of the group of this instance.
    /// </summary>
    public string GroupId { get; set; }

    /// <summary>
    /// The script of this instance.
    /// </summary>
    public IBdoDataType DataType { get; set; }

    // Specification -------------------------------

    /// <summary>
    /// Specification of this instance.
    /// </summary>
    public IBdoSchema Schema { get; set; }

    /// <summary>
    /// Sets the data of this instance.
    /// </summary>
    /// <param name="obj">The data to set.</param>
    public virtual void SetData(object obj)
    {
        if (obj is IBdoReference reference)
        {
            Reference = reference;
        }
    }

    /// <summary>
    /// Returns the item object of this instance.
    /// </summary>
    /// <param name="log">The log to populate.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <returns>Returns the items of this instance.</returns>
    public object GetData(
        IBdoScope scope,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => DataObject(scope, varSet, log);

    /// <summary>
    /// Returns the item object of this instance.
    /// </summary>
    /// <param name="log">The log to populate.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <returns>Returns the items of this instance.</returns>
    public object GetData(
        IBdoMetaSet varSet,
        IBdoLog log = null)
        => DataObject(Scope, varSet, log);

    /// <summary>
    /// Returns the item object of this instance.
    /// </summary>
    /// <typeparam name="Q">The type of the data to return.</typeparam>
    /// <param name="log">The log to populate.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <returns>Returns the items of this instance.</returns>
    public Q GetData<Q>(
        IBdoScope scope,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => (Q)DataObject(scope, varSet, log);

    /// <summary>
    /// Returns the item object of this instance.
    /// </summary>
    /// <typeparam name="Q">The type of the data to return.</typeparam>
    /// <param name="log">The log to populate.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <returns>Returns the items of this instance.</returns>
    public Q GetData<Q>(
        IBdoMetaSet varSet,
        IBdoLog log = null)
        => (Q)DataObject(Scope, varSet, log);

    /// <summary>
    /// Returns the item object of this instance.
    /// </summary>
    /// <param name="log">The log to populate.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <returns>Returns the items of this instance.</returns>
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
            }
            else
            {
                var obj = scope.Interpreter.Evaluate<IEnumerable<object>>(Reference, varSet, log);
                return obj?.ToList();
            }
        }
        else
        {
            var list = new List<object>();
            foreach (var item in Items ?? new List<IBdoMetaData>())
            {
                list.AddRange(item?.GetDataList(scope, varSet, log));
            }
            return list;
        }

        return default;
    }

    /// <summary>
    /// Returns the item object of this instance.
    /// </summary>
    /// <param name="log">The log to populate.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <returns>Returns the items of this instance.</returns>
    public IList<object> GetDataList(
        IBdoMetaSet varSet,
        IBdoLog log = null)
    {
        if (Reference != null)
        {
            if (Scope == null)
            {
                log?.AddEvent(BdoEventKinds.Warning, "Application scope missing");
            }
            else
            {
                var obj = Scope.Interpreter.Evaluate<IEnumerable<object>>(Reference, varSet, log);
                return obj?.ToList();
            }
        }
        else
        {
            var list = new List<object>();
            foreach (var item in Items ?? new List<IBdoMetaData>())
            {
                list.AddRange(item?.GetDataList(varSet, log));
            }
            return list;
        }

        return default;
    }

    /// <summary>
    /// Returns the item object of this instance.
    /// </summary>
    /// <param name="log">The log to populate.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <returns>Returns the items of this instance.</returns>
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
            }
            else
            {
                var obj = scope.Interpreter.Evaluate<IEnumerable<Q>>(Reference, varSet, log);
                return obj?.ToList();
            }
        }
        else
        {
            var list = new List<Q>();
            foreach (var item in Items ?? new List<IBdoMetaData>())
            {
                list.AddRange(item?.GetDataList<Q>(scope, varSet, log));
            }
            return list;
        }

        return default;
    }

    /// <summary>
    /// Returns the item object of this instance.
    /// </summary>
    /// <param name="log">The log to populate.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <returns>Returns the items of this instance.</returns>
    public IList<Q> GetDataList<Q>(
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (Reference != null)
        {
            if (Scope == null)
            {
                log?.AddEvent(BdoEventKinds.Warning, "Application scope missing");
            }
            else
            {
                var obj = Scope.Interpreter.Evaluate<IEnumerable<Q>>(Reference, varSet, log);
                return obj?.ToList();
            }
        }
        else
        {
            var list = new List<Q>();
            foreach (var item in Items ?? new List<IBdoMetaData>())
            {
                list.AddRange(item?.GetDataList<Q>(varSet, log));
            }
            return list;
        }

        return default;
    }

    // Accessors --------------------------

    /// <summary>
    /// Returns a text node representing this instance.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        return string.Empty;
    }

    /// <summary>
    /// Clones this instance.
    /// </summary>
    /// <returns>Returns a cloned instance.</returns>
    public override object Clone()
    {
        var el = base.Clone().As<BdoMetaSet>();
        return el;
    }
}
