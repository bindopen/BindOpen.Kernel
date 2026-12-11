using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using System;

namespace BindOpen.Data.Fluent;

/// <summary>
/// This static class provides methods to handle conditions.
/// </summary>
public static class ConditionsFluentExtensions
{
    /// <summary>
    /// Sets the children of a composite condition.
    /// </summary>
    /// <typeparam name="T">The type of the composite condition.</typeparam>
    /// <param name="obj">The composite condition to consider.</param>
    /// <param name="conditions">The children of the composite condition.</param>
    /// <returns>Returns the updated composite condition.</returns>
    public static T WithChildren<T>(
        this T obj,
        params IBdoCondition[] conditions)
        where T : IBdoCompositeCondition
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj._Children = new BdoSet<IBdoCondition>(conditions);

        return obj;
    }

    /// <summary>
    /// Creates the exp.
    /// </summary>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="conditions">The conditions parameter.</param>
    /// <param name="kind">The kind of exp to consider.</param>
    /// <returns>Returns the created exp.</returns>
    public static T WithCondition<T>(
        this T obj,
        BdoCompositeConditionKind kind,
        params IBdoCondition[] conditions)
        where T : IBdoConditional
        => obj.WithCondition(new BdoCompositeCondition(kind, conditions));

    /// <summary>
    /// Creates a basic condition from the given data arguments and applies it to the object.
    /// </summary>
    /// <typeparam name="T">The type of the conditional object.</typeparam>
    /// <param name="obj">The conditional object.</param>
    /// <param name="arg1">The first data argument.</param>
    /// <param name="ope">The operator to apply.</param>
    /// <param name="arg2">The optional second data argument.</param>
    /// <returns>Returns the object with the condition applied.</returns>
    public static T WithCondition<T>(
        this T obj,
        IBdoMetaData arg1,
        DataOperators ope,
        IBdoMetaData arg2 = null)
        where T : IBdoConditional
        => obj.WithCondition(new BdoBasicCondition(arg1, ope, arg2));

    /// <summary>
    /// Creates a condition from the given expression and applies it to the object.
    /// </summary>
    /// <typeparam name="T">The type of the conditional object.</typeparam>
    /// <param name="obj">The conditional object.</param>
    /// <param name="exp">The expression to wrap in the condition.</param>
    /// <returns>Returns the object with the condition applied.</returns>
    public static T WithCondition<T>(
        this T obj,
        IBdoExpression exp)
         where T : IBdoConditional
        => obj.WithCondition(new BdoExpressionCondition(exp));
}
