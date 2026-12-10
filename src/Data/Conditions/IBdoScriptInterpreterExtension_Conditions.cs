using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Logging;
using BindOpen.Scoping;
using BindOpen.Scoping.Script;
using System;

namespace BindOpen.Data;

/// <summary>
/// This static class provides methods to handle conditions.
/// </summary>
public static class IBdoConditionExtensions
{
    /// <summary>
    /// Evaluates this instance.
    /// </summary>
    /// <param name="log">The log to record events.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="interpreter">The interpreter parameter.</param>
    /// <param name="condition">The condition to consider.</param>
    /// <param name="scriptInterpreter">Script interpreter.</param>
    /// <param name="metaSet">The variable element set used to evaluate.</param>
    /// <returns>True if this instance is true.</returns>
    public static bool Evaluate(
        this IBdoScriptInterpreter interpreter,
        IBdoCondition condition,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (condition is IBdoCompositeCondition advancedCondition)
        {
            return interpreter.Evaluate(advancedCondition, varSet, log);
        }
        else if (condition is IBdoBasicCondition basicCondition)
        {
            return Evaluate(basicCondition);
        }
        else if (condition is IBdoExpressionCondition expCondition)
        {
            return interpreter.Evaluate(expCondition, varSet, log);
        }

        return false;
    }

    /// <summary>
    /// Evaluates this instance.
    /// </summary>
    /// <param name="interpreter">The interpreter parameter.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to record events.</param>
    /// <param name="condition">The condition to consider.</param>
    /// <param name="scriptInterpreter">Script interpreter.</param>
    /// <param name="metaSet">The variable element set used to evaluate.</param>
    /// <returns>True if this instance is true.</returns>
    private static bool Evaluate(
            this IBdoScriptInterpreter interpreter,
            IBdoCompositeCondition condition,
            IBdoMetaSet varSet = null,
            IBdoLog log = null)
    {
        if (condition?._Children == null) return false;

        switch (condition.CompositionKind)
        {
            case BdoCompositeConditionKind.And:
                foreach (var subCondition in condition._Children)
                {
                    if (!interpreter.Evaluate(subCondition, varSet, log))
                        return false;
                }
                return true;

            case BdoCompositeConditionKind.Or:
                foreach (var subCondition in condition._Children)
                {
                    if (interpreter.Evaluate(subCondition, varSet, log))
                        return true;
                }
                return false;

            default:
                return false;
        }
    }
    /// <summary>
    /// Evaluates this instance.
    /// </summary>
    /// <param name="condition">The condition to consider.</param>
    /// <param name="scriptInterpreter">Script interpreter.</param>
    /// <param name="metaSet">The variable element set used to evaluate.</param>
    /// <returns>True if this instance is true.</returns>
    private static bool Evaluate(IBdoBasicCondition condition)
    {
        if (condition == null) return false;

        var b = false;
        switch (condition.Operator)
        {
            case DataOperators.DifferentFrom:
                b = condition.Argument1 != condition.Argument2;
                break;
            case DataOperators.EqualsTo:
                b = condition.Argument1 == condition.Argument2;
                break;
            case DataOperators.Exists:
                b = condition.Argument1 != null;
                break;
            case DataOperators.GreaterThan:
                b = CompareGreaterThan(condition.Argument1, condition.Argument2);
                break;
            case DataOperators.GreaterOrEqualThan:
                b = CompareGreaterOrEqualThan(condition.Argument1, condition.Argument2);
                break;
            case DataOperators.LesserThan:
                b = CompareLesserThan(condition.Argument1, condition.Argument2);
                break;
            case DataOperators.LesserOrEqualThan:
                b = CompareLesserOrEqualThan(condition.Argument1, condition.Argument2);
                break;
        }

        return b;
    }

    /// <summary>
    /// Evaluates this instance.
    /// </summary>
    /// <param name="log">The log to record events.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="interpreter">The interpreter parameter.</param>
    /// <param name="condition">The condition to consider.</param>
    /// <param name="scriptInterpreter">Script interpreter.</param>
    /// <param name="metaSet">The variable element set used to evaluate.</param>
    /// <returns>True if the business script value is the true value.</returns>
    private static bool Evaluate(
        this IBdoScriptInterpreter interpreter,
        IBdoExpressionCondition condition,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (condition == null) return false;

        if (condition.Expression == null)
            return false;

        var b = interpreter?.Evaluate<bool?>(condition.Expression, varSet, log);

        return b ?? false;
    }

    /// <summary>
    /// Determines whether the first metadata argument is greater than the second one.
    /// </summary>
    /// <param name="arg1">The first argument to consider.</param>
    /// <param name="arg2">The second argument to consider.</param>
    /// <returns>Returns true if the first argument is greater than the second one, otherwise false.</returns>
    private static bool CompareGreaterThan(
        IBdoMetaData arg1,
        IBdoMetaData arg2)
    {
        var result = TryCompareValues(arg1, arg2);

        return result.HasValue && result.Value > 0;
    }

    /// <summary>
    /// Determines whether the first metadata argument is greater than or equal to the second one.
    /// </summary>
    /// <param name="arg1">The first argument to consider.</param>
    /// <param name="arg2">The second argument to consider.</param>
    /// <returns>Returns true if the first argument is greater than or equal to the second one, otherwise false.</returns>
    private static bool CompareGreaterOrEqualThan(
        IBdoMetaData arg1,
        IBdoMetaData arg2)
    {
        var result = TryCompareValues(arg1, arg2);

        return result.HasValue && result.Value >= 0;
    }

    /// <summary>
    /// Determines whether the first metadata argument is lesser than the second one.
    /// </summary>
    /// <param name="arg1">The first argument to consider.</param>
    /// <param name="arg2">The second argument to consider.</param>
    /// <returns>Returns true if the first argument is lesser than the second one, otherwise false.</returns>
    private static bool CompareLesserThan(
        IBdoMetaData arg1,
        IBdoMetaData arg2)
    {
        var result = TryCompareValues(arg1, arg2);

        return result.HasValue && result.Value < 0;
    }

    /// <summary>
    /// Determines whether the first metadata argument is lesser than or equal to the second one.
    /// </summary>
    /// <param name="arg1">The first argument to consider.</param>
    /// <param name="arg2">The second argument to consider.</param>
    /// <returns>Returns true if the first argument is lesser than or equal to the second one, otherwise false.</returns>
    private static bool CompareLesserOrEqualThan(
        IBdoMetaData arg1,
        IBdoMetaData arg2)
    {
        var result = TryCompareValues(arg1, arg2);

        return result.HasValue && result.Value <= 0;
    }

    /// <summary>
    /// Compares the data values of two metadata arguments.
    /// </summary>
    /// <param name="arg1">The first argument to consider.</param>
    /// <param name="arg2">The second argument to consider.</param>
    /// <returns>Returns the comparison result, or null when the arguments are not comparable.</returns>
    private static int? TryCompareValues(
        IBdoMetaData arg1,
        IBdoMetaData arg2)
    {
        var value1 = GetDataOrNull(arg1);
        var value2 = GetDataOrNull(arg2);

        if (
            value1 is IComparable comparable &&
            value2 is IComparable &&
            comparable.GetType() == value2.GetType())
            return comparable.CompareTo(value2);

        return null;
    }

    /// <summary>
    /// Safely gets the data value of the given metadata.
    /// </summary>
    /// <param name="arg">The metadata to consider.</param>
    /// <returns>Returns the data value, or null when it cannot be resolved.</returns>
    private static object GetDataOrNull(IBdoMetaData arg)
    {
        if (arg == null)
            return null;

        try
        {
            return arg.GetData();
        }
        catch (Exception)
        {
            return null;
        }
    }
}
