using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using System;
namespace BindOpen.Data.Fluent;

/// <summary>
/// Provides extension methods for IBdoSchemaRule to facilitate fluent configuration 
/// of validation logic and reporting.
/// </summary>
public static partial class SchemaFiuentExtensions
{
    /// <summary>
    /// Sets the result code of the specified schema rule.
    /// </summary>
    /// <typeparam name="T">The type of schema rule.</typeparam>
    /// <param name="obj">The schema rule to update.</param>
    /// <param name="resultCode">The result code to assign (e.g., from BdoSchemaRuleResultCodes).</param>
    /// <returns>Returns the updated schema rule instance.</returns>
    public static T WithResultCode<T>(
        this T obj,
        string resultCode)
        where T : IBdoSchemaRule
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.ResultCode = resultCode;

        return obj;
    }

    /// <summary>
    /// Sets the evaluation value of the specified schema rule.
    /// </summary>
    /// <typeparam name="T">The type of schema rule.</typeparam>
    /// <param name="obj">The schema rule to update.</param>
    /// <param name="value">The value to use for validation (e.g., a regex, a range, or an expression).</param>
    /// <returns>Returns the updated schema rule instance.</returns>
    public static T WithValue<T>(
        this T obj,
        object value)
        where T : IBdoSchemaRule
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Value = value;

        return obj;
    }

    /// <summary>
    /// Sets the kind of the specified schema rule.
    /// </summary>
    /// <typeparam name="T">The type of schema rule.</typeparam>
    /// <param name="obj">The schema rule to update.</param>
    /// <param name="kind">The rule kind (Requirement or Constraint).</param>
    /// <returns>Returns the updated schema rule instance.</returns>
    public static T WithRuleKind<T>(
        this T obj,
        BdoSchemaRuleKinds kind)
        where T : IBdoSchemaRule
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Kind = kind;

        return obj;
    }

    // Add

    /// <summary>
    /// Sets the available data modes for the schema.
    /// </summary>
    public static T WithAvailableDataModes<T>(
        this T schema,
        params DataMode[] modes)
        where T : IBdoSchema
    {
        ArgumentNullException.ThrowIfNull(schema);
        schema.AvailableDataModes = modes;
        return schema;
    }

    /// <summary>
    /// Adds alternative names (aliases) to the schema for backward compatibility.
    /// </summary>
    public static T WithAliases<T>(
        this T schema,
        params string[] aliases)
        where T : IBdoSchema
    {
        ArgumentNullException.ThrowIfNull(schema);
        schema.Aliases = aliases;
        return schema;
    }

    /// <summary>
    /// Sets the default data. If the item is a reference, it configures it as a dynamic source.
    /// </summary>
    public static T WithDefaultData<T>(
        this T schema,
        object item)
        where T : IBdoSchema
    {
        if (schema != null)
        {
            if (item is IBdoReference reference)
            {
                schema.WithReference(reference);
            }
            else
            {
                schema.DefaultData = item;
            }
        }
        return schema;
    }

    /// <summary>
    /// Sets the maximum number of items allowed for this data element.
    /// </summary>
    public static T WithMaxDataItemNumber<T>(
        this T schema,
        uint? number = null)
        where T : IBdoSchema
    {
        ArgumentNullException.ThrowIfNull(schema);
        schema.MaxDataItemNumber = number;
        return schema;
    }

    /// <summary>
    /// Sets the minimum number of items required for this data element.
    /// </summary>
    public static T WithMinDataItemNumber<T>(
        this T schema,
        uint number)
        where T : IBdoSchema
    {
        ArgumentNullException.ThrowIfNull(schema);
        schema.MinDataItemNumber = number;
        return schema;
    }

    /// <summary>
    /// Sets the accessibility level for the schema (e.g., Private, Public).
    /// </summary>
    public static T WithAccessibilityLevel<T>(
        this T schema,
        AccessibilityLevels level)
        where T : IBdoSchema
    {
        ArgumentNullException.ThrowIfNull(schema);
        schema.AccessibilityLevel = level;
        return schema;
    }

    /// <summary>
    /// Sets the inheritance behavior for the schema.
    /// </summary>
    public static T WithInheritanceLevel<T>(
        this T schema,
        InheritanceLevels level)
        where T : IBdoSchema
    {
        ArgumentNullException.ThrowIfNull(schema);
        schema.InheritanceLevel = level;
        return schema;
    }

    /// <summary>
    /// Sets a custom string label for the schema.
    /// </summary>
    public static T WithLabel<T>(
        this T schema,
        string label)
        where T : IBdoSchema
    {
        ArgumentNullException.ThrowIfNull(schema);
        schema.Label = label;
        return schema;
    }

    /// <summary>
    /// Sets a label using a specific format script.
    /// </summary>
    public static T WithLabel<T>(
        this T schema,
        LabelFormats label)
        where T : IBdoSchema
    {
        ArgumentNullException.ThrowIfNull(schema);
        schema.Label = label.GetScript();
        return schema;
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
        ArgumentNullException.ThrowIfNull(obj);
        obj.Schema = schema;

        return obj;
    }
}
