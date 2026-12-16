using BindOpen.Data.Helpers;
using BindOpen.Data.Schema;
using BindOpen.Logging.Logs;
using BindOpen.Scoping;
using BindOpen.Scoping.Functions;

namespace BindOpen.Data.Meta;

/// <summary>
/// This class represents a data element set.
/// </summary>
public static partial class IBdoMetaDataExtensions
{
    /// <summary>
    /// The item requirement level of this instance.
    /// </summary>
    public static object GetSchemaValue(
        this IBdoMetaData meta,
        IBdoScope scope,
        string groupId,
        BdoSchemaRuleKinds ruleKind = BdoSchemaRuleKinds.Requirement,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        return meta?.GetSchemaRule(scope, groupId, ruleKind, varSet, log)?.Value;
    }

    /// <summary>
    /// The item requirement level of this instance.
    /// </summary>
    /// <param name="meta">The meta data to consider.</param>
    /// <param name="groupId">The group identifier to consider.</param>
    /// <param name="ruleKind">The rule kind to consider.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>Returns the schema value of the specified meta data.</returns>
    public static object GetSchemaValue(
        this IBdoMetaData meta,
        string groupId,
        BdoSchemaRuleKinds ruleKind = BdoSchemaRuleKinds.Requirement,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => meta.GetSchemaValue(meta?.Scope, groupId, ruleKind, varSet, log);

    /// <summary>
    /// The item requirement level of this instance.
    /// </summary>
    public static T GetSchemaValue<T>(
        this IBdoMetaData meta,
        IBdoScope scope,
        string groupId,
        BdoSchemaRuleKinds ruleKind = BdoSchemaRuleKinds.Requirement,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (meta != null)
        {
            return meta.GetSchemaValue(scope, groupId, ruleKind, varSet, log).As<T>();
        }

        return default;
    }

    /// <summary>
    /// The item requirement level of this instance.
    /// </summary>
    /// <param name="meta">The meta data to consider.</param>
    /// <param name="groupId">The group identifier to consider.</param>
    /// <param name="ruleKind">The rule kind to consider.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to populate.</param>
    /// <typeparam name="T">The expected type of the schema value.</typeparam>
    /// <returns>Returns the schema value of the specified meta data.</returns>
    public static T GetSchemaValue<T>(
        this IBdoMetaData meta,
        string groupId,
        BdoSchemaRuleKinds ruleKind = BdoSchemaRuleKinds.Requirement,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        => meta.GetSchemaValue<T>(meta?.Scope, groupId, ruleKind, varSet, log);

    /// <summary>
    /// The requirement level of this instance.
    /// </summary>
    [BdoFunction("requirementLevel")]
    public static RequirementLevels GetRequirementLevel(
        this IBdoMetaData meta,
        [BdoFunctionParameter] IBdoScope scope,
        [BdoFunctionParameter] IBdoMetaSet varSet = null,
        [BdoFunctionParameter] IBdoLog log = null)
    {
        var level = meta.GetSchemaValue<RequirementLevels?>(
            scope, BdoMetaDataProperties.RequirementLevel, BdoSchemaRuleKinds.Requirement, varSet, log) ?? RequirementLevels.None;

        return level;
    }

    /// <summary>
    /// The requirement level of this instance.
    /// </summary>
    /// <param name="meta">The meta data to consider.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>Returns the requirement level of the specified meta data.</returns>
    public static RequirementLevels GetRequirementLevel(
        this IBdoMetaData meta,
        [BdoFunctionParameter] IBdoMetaSet varSet = null,
        [BdoFunctionParameter] IBdoLog log = null)
        => meta.GetRequirementLevel(meta?.Scope, varSet, log);

    /// <summary>
    /// The item requirement level of this instance.
    /// </summary>
    [BdoFunction("itemRequirementLevel")]
    public static RequirementLevels GetItemRequirementLevel(
        this IBdoMetaData meta,
        [BdoFunctionParameter] IBdoScope scope,
        [BdoFunctionParameter] IBdoMetaSet varSet = null,
        [BdoFunctionParameter] IBdoLog log = null)
    {
        if (meta?.Schema != null)
        {
            var level = meta.GetSchemaValue<RequirementLevels?>(
                scope, BdoMetaDataProperties.ItemRequirementLevel, BdoSchemaRuleKinds.Requirement, varSet, log) ?? RequirementLevels.None;

            if (level == RequirementLevels.None)
            {
                if (meta.Schema.MaxDataItemNumber == 0)
                {
                    return RequirementLevels.Forbidden;
                }
                else if (meta.Schema.MinDataItemNumber > 0)
                {
                    return RequirementLevels.Required;
                }
                else if (meta.Schema.MinDataItemNumber == 0)
                {
                    return RequirementLevels.Optional;
                }
            }

            return level;
        }

        return RequirementLevels.None;
    }

    /// <summary>
    /// The item requirement level of this instance.
    /// </summary>
    /// <param name="meta">The meta data to consider.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to populate.</param>
    /// <returns>Returns the item requirement level of the specified meta data.</returns>
    public static RequirementLevels GetItemRequirementLevel(
        this IBdoMetaData meta,
        [BdoFunctionParameter] IBdoMetaSet varSet = null,
        [BdoFunctionParameter] IBdoLog log = null)
        => meta.GetItemRequirementLevel(meta?.Scope, varSet, log);
}
