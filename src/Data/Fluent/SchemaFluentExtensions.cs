using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Fluent;

/// <summary>
/// 
/// </summary>
public static partial class SchemaFluentExtensions
{
    public static T WithChildren<T>(this T parent, params IBdoDefinition[] children)
        where T : IBdoDefinition
    {
        return parent.WithChildren<T, IBdoDefinition>(children);
    }

    public static T AddChildren<T>(this T parent, params IBdoDefinition[] children) where T : IBdoDefinition
    {
        return parent.AddChildren<T, IBdoDefinition>(children);
    }

    public static T WithChildren<T>(this T parent, params IBdoSchema[] children)
where T : IBdoSchema
    {
        return parent.WithChildren<T, IBdoSchema>(children);
    }

    public static T AddChildren<T>(this T parent, params IBdoSchema[] children) where T : IBdoSchema
    {
        return parent.AddChildren<T, IBdoSchema>(children);
    }

    public static T WithSchema<T, TSchema>(
    this T obj,
    Action<IBdoSchema> action)
    where T : IBdoSchematized
    where TSchema : IBdoSchema, new()
    {
        if (obj != null)
        {
            obj.Schema ??= BdoData.NewSchema<TSchema>();
            action?.Invoke(obj.Schema);
        }

        return obj;
    }

    public static T WithSchema<T>(
        this T obj,
        Action<IBdoSchema> action)
        where T : IBdoSchematized
        => obj.WithSchema<T, BdoSchema>(action);

    public static T WithSchemaRules<T>(
        this T obj,
        params IBdoSchemaRule[] rules)
        where T : IBdoSchematized
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Schema = BdoData.NewSchema().WithRules(rules);

        return obj;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="rules">The rules parameter.</param>
    /// <param name="level"></param>
    public static T WithSchemaRuleRequirements<T>(
        this T obj,
        params (string Reference, object Value, IBdoCondition Condition)[] rules)
        where T : IBdoSchematized
    {
        if (obj != null)
        {
            obj.Schema = BdoData.NewSchema();

            foreach (var (Reference, Value, Condition) in rules)
            {
                obj.AddSchemaRuleRequirement(Reference, Value, Condition);
            }
        }

        return obj;
    }

    public static T AddSchemaRule<T>(
        this T obj,
        IBdoSchemaRule rule)
        where T : IBdoSchematized
    {
        if (obj != null)
        {
            obj.Schema ??= BdoData.NewSchema();
            obj.Schema.GetOrNewRuleSet().AddItems(rule);
        }

        return obj;
    }

    public static T AddSchemaRuleRequirement<T>(
        this T obj,
        string groupId,
        object value,
        IBdoCondition condition = null)
        where T : IBdoSchematized
    {
        return obj.AddSchemaRule((BdoSchemaRule)(groupId, value, condition));
    }


    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="pairs">The pairs parameter.</param>
    /// <param name="set">The set parameter.</param>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T With<T>(
        this T set,
        params (string Name, DataValueTypes ValueType)[] pairs)
        where T : IBdoSchemaSet
    {
        if (set != null)
        {
            foreach (var (Name, ValueType) in pairs)
            {
                set.AddItems(BdoData.NewSchema(Name, ValueType));
            }
        }

        return set;
    }

    /// <summary>
    /// Adds the specified item.
    /// </summary>
    /// <param name="valueType">The valueType parameter.</param>
    /// <param name="key">The key parameter.</param>
    /// <param name="set">The set parameter.</param>
    /// <param name="items">The items of the item to add.</param>
    /// <returns>Returns the new item that has been added.
    /// Returns null if the new item is null or else its name is null.</returns>
    /// <remarks>The new item must have a name.</remarks>
    public static T With<T>(
       this T set,
       string key,
       DataValueTypes valueType)
       where T : IBdoSchemaSet
    {
        set.With((key, valueType));

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance.
    /// </summary>
    /// <param name="set">The set parameter.</param>
    /// <param name="pairs">The value to add.</param>
    public static T With<T>(
        this T set,
        params KeyValuePair<string, DataValueTypes>[] pairs)
        where T : IBdoSchemaSet
    {
        set.With(pairs.Select(q => (q.Key, q.Value)).ToArray());

        return set;
    }

    /// <summary>
    /// Adds the specified rules to the schema rule set, or removes all the rules when the rules are null.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <param name="rules">The rules to add, or null to remove all the rules.</param>
    /// <returns>The schema.</returns>
    public static T WithRules<T>(this T schema, params IBdoSchemaRule[] rules) where T : IBdoSchema
    {
        if (rules == null)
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