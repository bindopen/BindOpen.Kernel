using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using System;

namespace BindOpen.Data.Fluent;

/// <summary>
/// Provides extension methods for IBdoBasicCondition to facilitate fluent construction 
/// of logical comparison units.
/// </summary>
public static class ConditionsFluentExtensions
{
    /// <summary>
    /// Sets the first argument of the condition.
    /// </summary>
    /// <typeparam name="T">The type implementing IBdoBasicCondition.</typeparam>
    /// <param name="obj">The condition instance.</param>
    /// <param name="argument1">The metadata to be used as the first argument.</param>
    /// <returns>Returns the updated condition instance.</returns>
    public static T WithArgument1<T>(
        this T obj,
        IBdoMetaData argument1)
        where T : IBdoBasicCondition
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Argument1 = argument1;

        return obj;
    }

    /// <summary>
    /// Sets the second argument of the condition.
    /// </summary>
    /// <typeparam name="T">The type implementing IBdoBasicCondition.</typeparam>
    /// <param name="obj">The condition instance.</param>
    /// <param name="argument2">The metadata to be used as the second argument.</param>
    /// <returns>Returns the updated condition instance.</returns>
    public static T WithArgument2<T>(
        this T obj,
        IBdoMetaData argument2)
        where T : IBdoBasicCondition
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Argument2 = argument2;

        return obj;
    }

    /// <summary>
    /// Sets the comparison operator for the condition.
    /// </summary>
    /// <typeparam name="T">The type implementing IBdoBasicCondition.</typeparam>
    /// <param name="obj">The condition instance.</param>
    /// <param name="op">The logical operator to apply.</param>
    /// <returns>Returns the updated condition instance.</returns>
    public static T WithOperator<T>(
        this T obj,
        DataOperators op)
        where T : IBdoBasicCondition
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Operator = op;

        return obj;
    }

    /// <summary>
    /// Sets the expression for the specified condition and returns the instance for chaining.
    /// </summary>
    /// <typeparam name="T">The type implementing IBdoExpressionCondition.</typeparam>
    /// <param name="obj">The expression condition instance.</param>
    /// <param name="exp">The dynamic expression to assign.</param>
    /// <returns>Returns the updated condition instance.</returns>
    public static T WithExpression<T>(
        this T obj,
        IBdoExpression exp)
        where T : IBdoExpressionCondition
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Expression = exp;

        return obj;
    }

    /// <summary>
    /// Sets the composition kind (AND, OR, etc.) for the specified composite condition.
    /// </summary>
    /// <typeparam name="T">The type implementing IBdoCompositeCondition.</typeparam>
    /// <param name="obj">The composite condition instance to update.</param>
    /// <param name="kind">The logical composition kind to apply.</param>
    /// <returns>Returns the updated condition instance for fluent chaining.</returns>
    public static T WithCompositionKind<T>(
        this T obj,
        BdoCompositeConditionKind kind)
        where T : IBdoCompositeCondition
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.CompositionKind = kind;

        return obj;
    }
}
