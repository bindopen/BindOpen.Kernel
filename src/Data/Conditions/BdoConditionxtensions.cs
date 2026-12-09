using BindOpen.Data.Conditions;
using System;

namespace BindOpen.Data;

/// <summary>
/// This static class provides methods to handle conditions.
/// </summary>
public static class BdoConditionxtensions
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
        obj._Children = new TBdoSet<IBdoCondition>(conditions);

        return obj;
    }

}
