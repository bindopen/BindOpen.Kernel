using System;
namespace BindOpen.Data;

/// <summary>
/// 
/// </summary>
public static class IBdoUsingExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="usedItemIds">The usedItemIds parameter.</param>
    /// <param name="detail"></param>
    public static T Using<T>(
        this T obj,
        params string[] usedItemIds)
        where T : IBdoUsing
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.UsedItemIds = usedItemIds;
        return obj;
    }
}
