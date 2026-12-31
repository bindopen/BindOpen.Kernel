using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using BindOpen.Scoping;
using BindOpen.Scoping.Script;

namespace BindOpen.Data.Schema;

/// <summary>
/// 
/// </summary>
public class BdoSchemaRule : BdoObject, IBdoSchemaRule
{
    /// <summary>
    /// The mode.
    /// </summary>
    public BdoSchemaRuleKinds Kind { get; set; }

    /// <summary>
    /// The group identifier.
    /// </summary>
    public string GroupId { get; set; }

    /// <summary>
    /// The group identifier.
    /// </summary>
    public IBdoReference Reference { get; set; }

    /// <summary>
    /// The result code.
    /// </summary>
    public string ResultCode { get; set; }

    /// <summary>
    /// The result event level.
    /// </summary>
    public BdoEventKinds ResultEventLevel { get; set; }

    /// <summary>
    /// The result title.
    /// </summary>
    public string ResultTitle { get; set; }

    /// <summary>
    /// The result description.
    /// </summary>
    public string ResultDescription { get; set; }

    /// <summary>
    /// The value.
    /// </summary>
    public object Value { get; set; }

    /// <summary>
    /// Implicitly converts a reference/value/condition tuple to a <see cref="BdoSchemaRule"/>.
    /// </summary>
    /// <param name="item">The tuple containing the reference, value and condition.</param>
    /// <returns>A new schema rule built from the tuple.</returns>
    public static implicit operator BdoSchemaRule((string Reference, object Value, IBdoCondition Condition) item)
    {
        var rule = BdoData.NewRequirement(item.Reference, item.Value, item.Condition);

        return rule;
    }

    /// <summary>
    /// Instantiates a new instance of the BdoSchemaRule class.
    /// </summary>
    public BdoSchemaRule()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public string Key() => Identifier;

    /// <summary>
    /// The index of this instance.
    /// </summary>
    public int? Index { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string Identifier { get; set; }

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
}