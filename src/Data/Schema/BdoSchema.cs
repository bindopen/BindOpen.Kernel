using BindOpen.Data.Assemblies;
using BindOpen.Data.Conditions;
using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging.Logs;
using BindOpen.Scoping;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Schema;

/// <summary>
/// This class represents a data element schema.
/// </summary>
public partial class BdoSchema : BdoObject, IBdoSchema
{
    /// <summary>
    /// Names of the attribute areas of the TBdoSchema class.
    /// </summary>
    public static readonly string[] __AreaNames =
    [
        nameof(DataAreaKind.Design),
        nameof(DataAreaKind.SchemaRules),
        nameof(DataAreaKind.Properties),
        nameof(BdoMetaDataAreaKind.Element),
        nameof(DataAreaKind.Items)
    ];

    /// <summary>
    /// Initializes a new instance of the BdoSchema class.
    /// </summary>
    public BdoSchema() : base()
    {
    }

    protected IBdoSet<IBdoSchema> _children = null;

    /// <summary>
    /// Gets or sets the child schema entries of this schema.
    /// </summary>
    /// <value>The child schema entries.</value>
    public IBdoSet<IBdoSchema> _Children { get => _children; set { _children = value; } }

    /// <summary>
    /// Inserts a new child schema of the specified type and applies the given updater.
    /// </summary>
    /// <typeparam name="Q">The type of the child schema.</typeparam>
    /// <param name="updater">The action used to configure the new child.</param>
    /// <returns>The newly created child schema.</returns>
    public Q InsertChild<Q>(Action<Q> updater) where Q : IBdoSchema, new()
    {
        var child = BdoData.NewSchema<Q>();
        updater?.Invoke(child);

        child.WithParent((IBdoSchema)this);

        return child;
    }

    /// <summary>
    /// Removes child schemas that match the given filter.
    /// </summary>
    /// <param name="filter">The predicate used to match children for removal.</param>
    /// <param name="isRecursive">Whether to also remove children of removed children.</param>
    public void RemoveChildren(Predicate<IBdoSchema> filter = null, bool isRecursive = false)
    {
        _children?.Remove(filter);

        if (isRecursive && _children?.Count > 0)
        {
            foreach (var child in _children)
            {
                child.RemoveChildren(filter, true);
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public IBdoGroupsOf<IBdoSchemaRule> RuleSet { get; set; }

    /// <summary>
    /// The identifier of the group of this instance.
    /// </summary>
    public string GroupId { get; set; }

    /// <summary>
    /// The label of this instance.
    /// </summary>
    public string Label { get; set; }

    /// <summary>
    /// The level of inheritance of this instance.
    /// </summary>
    public InheritanceLevels InheritanceLevel { get; set; } = InheritanceLevels.None;

    /// <summary>
    /// Level of accessibility of this instance.
    /// </summary>
    public AccessibilityLevels AccessibilityLevel { get; set; } = AccessibilityLevels.Public;

    /// <summary>
    /// Gets or sets the parent schema of this schema.
    /// </summary>
    /// <value>The parent schema.</value>
    public IBdoSchema Parent { get; set; }

    /// <summary>
    /// The index of this instance.
    /// </summary>
    public int? Index { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string Identifier { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string Key() => Name;

    /// <summary>
    /// 
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public IBdoDictionary<string> Title { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public IBdoDictionary<string> Description { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public IBdoMetaSet Detail { get; set; }

    /// <summary>
    /// Gets or sets the set of item schemas defined for this schema.
    /// </summary>
    /// <value>The item schema set.</value>
    public IBdoSchemaSet ItemSet { get; set; }

    /// <summary>
    /// The script of this instance.
    /// </summary>
    public IBdoReference Reference { get; set; }

    /// <summary>
    /// The aliases of the entry.
    /// </summary>
    public IList<string> Aliases { get; set; }

    /// <summary>
    /// The available itemization modes of this instance.
    /// </summary>
    public IList<DataMode> AvailableDataModes { get; set; }

    /// <summary>
    /// The script of this instance.
    /// </summary>
    public IBdoDataType DataType { get; set; }

    /// <summary>
    /// The default item of this instance.
    /// </summary>
    public object DefaultData { get; set; }

    /// <summary>
    /// Minimum item number of this instance.
    /// </summary>
    public uint MinDataItemNumber { get; set; } = 0;

    /// <summary>
    /// Maximum item number of this instance.
    /// </summary>
    public uint? MaxDataItemNumber { get; set; }

    /// <summary>
    /// Indicates whether the value of this instance is a list.
    /// </summary>
    public bool IsValueList => MaxDataItemNumber == null || MaxDataItemNumber > 1;

    /// <summary>
    /// Gets the first schema rule for the given group and kind whose condition is satisfied.
    /// </summary>
    /// <param name="groupId">The group identifier the rule belongs to.</param>
    /// <param name="ruleKind">The kind of the rule to look for.</param>
    /// <param name="scope">The scope used to evaluate rule conditions.</param>
    /// <param name="varSet">The variable set used to evaluate rule conditions.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The matching rule, or <c>null</c> if none is found.</returns>
    public IBdoSchemaRule GetRule(string groupId, BdoSchemaRuleKinds ruleKind, IBdoScope scope = null, IBdoMetaSet varSet = null, IBdoLog log = null)
    {
        var rules = RuleSet?.Where(q => q.OfGroup(groupId) && (ruleKind == BdoSchemaRuleKinds.Any || q.Kind == ruleKind));

        if (rules == null) return null;

        foreach (var rule in rules)
        {
            if (rule?.Condition != null && scope?.Interpreter?.Evaluate(rule.Condition, varSet, log) == true)
            {
                return rule;
            }
        }

        return rules.FirstOrDefault(q => q.Condition == null);
    }

    /// <summary>
    /// Gets the value of the first schema rule for the given group and kind whose condition is satisfied.
    /// </summary>
    /// <param name="groupId">The group identifier the rule belongs to.</param>
    /// <param name="ruleKind">The kind of the rule to look for.</param>
    /// <param name="scope">The scope used to evaluate rule conditions.</param>
    /// <param name="varSet">The variable set used to evaluate rule conditions.</param>
    /// <param name="log">The log to write events to.</param>
    /// <returns>The value of the matching rule, or <c>null</c> if none is found.</returns>
    public object GetRuleValue(string groupId, BdoSchemaRuleKinds ruleKind, IBdoScope scope = null, IBdoMetaSet varSet = null, IBdoLog log = null)
    {
        var rule = GetRule(groupId, ruleKind, scope, varSet, log);

        return rule?.Value;
    }

    /// <summary>
    /// The condition.
    /// </summary>
    public IBdoCondition Condition { get; set; }

    /// <summary>
    /// The item requirement level of this instance.
    /// </summary>
    public bool GetConditionValue(
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        var b = scope?.Interpreter?.Evaluate(Condition, varSet, log) == true;

        return b;
    }

    /// <summary>
    /// Clones this instance.
    /// </summary>
    /// <returns>Returns a cloned instance.</returns>
    public override object Clone()
    {
        var obj = base.Clone().As<BdoSchema>();

        if (!string.IsNullOrEmpty(Identifier))
        {
            obj.Identifier = GlobalHelpers.NewGuid();
        }

        obj._children = _children == null ? null : BdoData.NewItemSet(_children?.Select(q => q.Clone<IBdoSchema>()).ToArray());

        obj.WithAvailableDataModes(AvailableDataModes?.ToArray());
        obj.WithAliases(Aliases?.ToArray());
        obj.Condition = Condition?.Clone<BdoCondition>();
        obj.Reference = Reference?.Clone<BdoReference>();
        obj.DataType = DataType?.Clone<BdoDataType>();
        obj.DefaultData = DefaultData;
        obj.Description = Condition?.Clone<BdoDictionary<string>>();
        obj.Detail = Condition?.Clone<BdoMetaSet>();
        obj.Title = Condition?.Clone<BdoDictionary<string>>();

        return obj;
    }

    private bool _isDisposed = false;

    /// <summary>
    /// Disposes this instance. 
    /// </summary>
    /// <param name="isDisposing">Indicates whether this instance is disposing</param>
    protected override void Dispose(bool isDisposing)
    {
        if (_isDisposed)
        {
            return;
        }

        Condition?.Dispose();
        this.

        _isDisposed = true;

        base.Dispose(isDisposing);
    }

    /// <summary>
    /// Updates this schema with the values from the given source item.
    /// </summary>
    /// <param name="item">The source item to copy values from.</param>
    /// <param name="areas">Optional list of areas to update.</param>
    /// <param name="updateModes">Optional update modes to apply.</param>
    /// <param name="log">The log to write events to.</param>
    public void Update(
        object item,
        string[] areas = null,
        UpdateModes[] updateModes = null,
        IBdoLog log = null)
    {
        if (item is IBdoSchema schema)
        {
            _children = schema?._Children?.Clone<IBdoSet<IBdoSchema>>();
            AccessibilityLevel = schema?.AccessibilityLevel ?? AccessibilityLevels.None;
            Aliases = schema?.Aliases == null ? null : new List<string>(schema?.Aliases);
            AvailableDataModes = schema?.AvailableDataModes == null ? null : new List<DataMode>(schema?.AvailableDataModes);
            Condition = schema?.Condition?.Clone<IBdoCondition>();
            DataType = schema?.DataType ?? new BdoDataType();
            DefaultData = schema?.DefaultData;
            Description = schema?.Description?.Clone<BdoDictionary<string>>();
            Detail = schema?.Detail?.Clone<IBdoMetaSet>();
            GroupId = schema?.GroupId;
            Index = schema?.Index;
            InheritanceLevel = schema?.InheritanceLevel ?? InheritanceLevels.None;
            ItemSet = schema?.ItemSet?.Clone<BdoSchemaSet>();
            Label = schema?.Label;
            MinDataItemNumber = schema?.MinDataItemNumber ?? 0;
            Name = schema?.Name;
            Reference = schema?.Reference?.Clone<IBdoReference>();
            RuleSet = schema?.RuleSet?.Clone<IBdoGroupsOf<IBdoSchemaRule>>();
            Title = schema?.Title?.Clone<BdoDictionary<string>>();
        }
    }
}
