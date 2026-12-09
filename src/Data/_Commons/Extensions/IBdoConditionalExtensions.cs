using BindOpen.Data.Conditions;
using System;

namespace BindOpen.Data;

/// <summary>
/// This static class provides methods to handle conditions.
/// </summary>
public static class IBdoConditionalExtensions
{
    /// <summary>
    /// Assigns the given condition to the conditional object.
    /// </summary>
    /// <typeparam name="T">The type of the conditional object.</typeparam>
    /// <param name="obj">The conditional object.</param>
    /// <param name="condition">The condition to assign.</param>
    /// <returns>Returns the object with the condition assigned.</returns>
    public static T WithCondition<T>(
        this T obj,
        IBdoCondition condition)
        where T : IBdoConditional
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Condition = condition;

        return obj;
    }
}
