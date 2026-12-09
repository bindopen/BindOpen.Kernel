using BindOpen.Data.Helpers;
using System;

namespace BindOpen.Data;

/// <summary>
/// This class extends the IGrouped interface.
/// </summary>
public static class IGroupedExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="groupId"></param>
    public static T WithGroupId<T>(
        this T obj,
        string groupId)
        where T : IGrouped
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.GroupId = groupId;

        return obj;
    }

    /// <summary>
    /// Determines whether the grouped object belongs to the given group.
    /// </summary>
    /// <typeparam name="T">The type of the grouped object.</typeparam>
    /// <param name="obj">The grouped object.</param>
    /// <param name="groupId">The group identifier to compare against.</param>
    /// <returns>Returns true if the object belongs to the given group.</returns>
    public static bool OfGroup<T>(
        this T obj,
        string groupId)
        where T : IGrouped
    {
        return
            obj != null &&
            (groupId == obj.GroupId
                || groupId == StringHelper.__Star
                || groupId.BdoKeyEquals(obj?.GroupId));
    }
}
