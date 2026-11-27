using BindOpen.Data.Conditions;
using System;

namespace BindOpen.Data.Schema;

/// <summary>
/// This class represents a data element set.
/// </summary>
public static class IBdoSchematizedExtensions
{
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
        if (obj != null)
        {
            obj.Schema = BdoData.NewSchema()
                .WithRules(rules);
        }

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
    /// Sets the schema of the specified object.
    /// </summary>
    /// <typeparam name="T">The IBdoSchematized type to consider.</typeparam>
    /// <param name="obj">The object to consider.</param>
    /// <param name="schema">The schema to set.</param>
    /// <returns>Returns the object.</returns>
    public static T WithSchema<T>(
        this T obj,
        IBdoSchema schema)
        where T : IBdoSchematized
    {
        if (obj != null)
        {
            obj.Schema = schema;
        }

        return obj;
    }
}
