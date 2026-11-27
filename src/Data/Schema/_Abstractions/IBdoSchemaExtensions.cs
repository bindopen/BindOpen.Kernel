using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using System;

namespace BindOpen.Data.Schema;

/// <summary>
/// Provides extension methods to manage the rules and items of a data schema.
/// </summary>
public static partial class IBdoSchemaExtensions
{
    /// <summary>
    /// Gets the rule set of the schema, or creates a new one if it does not exist.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <returns>The rule set of the schema.</returns>
    public static ITBdoGroupsOf<IBdoSchemaRule> GetOrNewRuleSet(this IBdoSchema schema)
    {
        return schema.RuleSet ??= BdoData.NewGroupsOf<IBdoSchemaRule>();
    }

    /// <summary>
    /// Adds the specified rules to the schema rule set, or removes all the rules when the rules are null.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <param name="rules">The rules to add, or null to remove all the rules.</param>
    /// <returns>The schema.</returns>
    public static T WithRules<T>(this T schema, params IBdoSchemaRule[] rules) where T : IBdoSchema
    {
        if (rules==null)
        {
            schema.RuleSet = null;
        }
        else
        {
            schema?.GetOrNewRuleSet().AddItems(rules);
        }

        return schema;
    }

    /// <summary>
    /// Gets the item set of the schema, or creates a new one if it does not exist.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <returns>The item set of the schema.</returns>
    public static IBdoSchemaSet GetOrNewItemSet(this IBdoSchema schema)
    {
        return schema.ItemSet ??= BdoData.NewSchemaSet();
    }

    /// <summary>
    /// Adds the specified items to the schema item set, or removes all the items when the items are null.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <param name="items">The items to add, or null to remove all the items.</param>
    /// <returns>The schema.</returns>
    public static T AddItems<T>(this T schema, params IBdoSchema[] items) where T : IBdoSchema
    {
        if (items == null)
        {
            schema.ItemSet = null;
        }
        else
        {
            schema?.GetOrNewItemSet().AddItems<IBdoSchema>(items);
        }

        return schema;
    }

    // Requirement

    /// <summary>
    /// Replaces the requirement rules of the schema with the specified requirement levels and conditions.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <param name="rules">The requirement levels and conditions to apply.</param>
    /// <returns>The schema.</returns>
    public static T WithRequirement<T>(
        this T schema,
        params (RequirementLevels Level, IBdoCondition Condition)[] rules)
        where T : IBdoSchema
    {
        if (schema != null)
        {
            schema.GetOrNewRuleSet().RemoveOfGroup(BdoMetaDataProperties.RequirementLevel);

            foreach (var (Level, Condition) in rules)
            {
                schema.AddRequirement(Level, Condition);
            }
        }

        return schema;
    }

    /// <summary>
    /// Adds a requirement rule with the specified level to the schema rule set.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <param name="level">The requirement level to apply (Optional, Required, Forbidden).</param>
    /// <param name="condition">The condition that activates the requirement. Null for an unconditional requirement.</param>
    /// <returns>The schema.</returns>
    public static T AddRequirement<T>(
        this T schema,
        RequirementLevels level,
        IBdoCondition condition = null)
        where T : IBdoSchema
    {
        if (schema != null)
        {
            BdoSchemaRule rule = (BdoMetaDataProperties.RequirementLevel, level, condition);
            schema.GetOrNewRuleSet().Insert(rule);
        }

        return schema;
    }

    /// <summary>
    /// Marks the schema as optional, with an optional activating condition.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <param name="condition">The condition that activates the requirement. Null for an unconditional requirement.</param>
    /// <returns>The schema.</returns>
    public static T AsOptional<T>(
        this T schema,
        IBdoCondition condition = null)
        where T : IBdoSchema
    {
        schema?.AddRequirement(RequirementLevels.Optional, condition);

        return schema;
    }

    /// <summary>
    /// Marks the schema as required, with an optional activating condition.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <param name="condition">The condition that activates the requirement. Null for an unconditional requirement.</param>
    /// <returns>The schema.</returns>
    public static T AsRequired<T>(
        this T schema,
        IBdoCondition condition = null)
        where T : IBdoSchema
    {
        schema?.AddRequirement(RequirementLevels.Required, condition);

        return schema;
    }

    /// <summary>
    /// Marks the schema as forbidden, with an optional activating condition.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <param name="condition">The condition that activates the requirement. Null for an unconditional requirement.</param>
    /// <returns>The schema.</returns>
    public static T AsForbidden<T>(
        this T schema,
        IBdoCondition condition = null)
        where T : IBdoSchema
    {
        schema?.AddRequirement(RequirementLevels.Forbidden, condition);

        return schema;
    }

    /// <summary>
    /// Replaces the item requirement rules of the schema with the specified requirement levels and conditions.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <param name="rules">The requirement levels and conditions to apply to the items.</param>
    /// <returns>The schema.</returns>
    public static T WithItemRequirement<T>(
        this T schema,
        params (RequirementLevels Level, IBdoCondition Condition)[] rules)
        where T : IBdoSchema
    {
        if (schema != null)
        {
            schema.GetOrNewRuleSet().RemoveOfGroup(BdoMetaDataProperties.ItemRequirementLevel);

            foreach (var (Level, Condition) in rules)
            {
                schema.AddItemRequirement(Level, Condition);
            }
        }

        return schema;
    }

    /// <summary>
    /// Adds an item requirement rule with the specified level to the schema rule set.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <param name="level">The requirement level to apply to the items (Optional, Required, Forbidden).</param>
    /// <param name="condition">The condition that activates the requirement. Null for an unconditional requirement.</param>
    /// <returns>The schema.</returns>
    public static T AddItemRequirement<T>(
        this T schema,
        RequirementLevels level,
        IBdoCondition condition = null)
        where T : IBdoSchema
    {
        if (schema != null)
        {
            BdoSchemaRule rule = (BdoMetaDataProperties.ItemRequirementLevel, level, condition);
            schema.GetOrNewRuleSet().Insert(rule);
        }

        return schema;
    }

    /// <summary>
    /// Marks the items of the schema as optional, with an optional activating condition.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <param name="condition">The condition that activates the requirement. Null for an unconditional requirement.</param>
    /// <returns>The schema.</returns>
    public static T AsItemOptional<T>(
        this T schema,
        IBdoCondition condition = null)
        where T : IBdoSchema
    {
        schema?.AddItemRequirement(RequirementLevels.Optional, condition);

        return schema;
    }

    /// <summary>
    /// Marks the items of the schema as required, with an optional activating condition.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <param name="condition">The condition that activates the requirement. Null for an unconditional requirement.</param>
    /// <returns>The schema.</returns>
    public static T AsItemRequired<T>(
        this T schema,
        IBdoCondition condition = null)
        where T : IBdoSchema
    {
        schema?.AddItemRequirement(RequirementLevels.Required, condition);

        return schema;
    }

    /// <summary>
    /// Marks the items of the schema as forbidden, with an optional activating condition.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <param name="condition">The condition that activates the requirement. Null for an unconditional requirement.</param>
    /// <returns>The schema.</returns>
    public static T AsItemForbidden<T>(
        this T schema,
        IBdoCondition condition = null)
        where T : IBdoSchema
    {
        schema?.AddItemRequirement(RequirementLevels.Forbidden, condition);
        return schema;
    }

    /// <summary>
    /// Adds a constraint rule requiring the value to be an allowed enumerated value of the specified type.
    /// </summary>
    /// <typeparam name="T">The convertible type whose values are allowed.</typeparam>
    /// <param name="schema">The schema to consider.</param>
    /// <returns>The schema.</returns>
    public static IBdoSchema MustBeInList<T>(this IBdoSchema schema)
        where T : struct, IConvertible
    {
        return schema.MustBeInList<IBdoSchema, T>();
    }

    /// <summary>
    /// Adds a constraint rule requiring the value to be an allowed enumerated value of the specified type.
    /// </summary>
    /// <typeparam name="TSchema">The schema type to consider.</typeparam>
    /// <typeparam name="T">The convertible type whose values are allowed.</typeparam>
    /// <param name="schema">The schema to consider.</param>
    /// <returns>The schema.</returns>
    public static TSchema MustBeInList<TSchema, T>(this TSchema schema)
        where TSchema : IBdoSchema
        where T : struct, IConvertible
    {
        var set = schema.GetOrNewRuleSet();
        set.RemoveOfGroup(BdoMetaDataProperties.Value);
        set.AddItems(
            BdoData.NewConstraint(
                BdoMetaDataProperties.Value,
                null,
                BdoData.NewCondition(@"$inEnum($(this).value(), '" + typeof(RequirementLevels).AssemblyQualifiedName + @"'"))
        );

        return schema;
    }
}
