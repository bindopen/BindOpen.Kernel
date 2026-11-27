using System;

namespace BindOpen.Data;

/// <summary>
/// This interface defines a storable data item.
/// </summary>
public static class IDatedExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="date"></param>
    /// <returns></returns>
    public static T WithCreationDate<T>(
        this T obj,
        DateTime? date)
        where T : IDated
    {
        if (obj != null)
        {
            obj.CreationDate = date;
        }

        return obj;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="date"></param>
    /// <returns></returns>
    public static T WithLastModificationDate<T>(
        this T obj,
        DateTime? date)
        where T : IDated
    {
        if (obj != null)
        {
            obj.LastModificationDate = date;
        }

        return obj;
    }
}
