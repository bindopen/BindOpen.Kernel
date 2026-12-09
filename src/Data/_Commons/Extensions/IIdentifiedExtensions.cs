using BindOpen.Data.Helpers;
using System;

namespace BindOpen.Data;

/// <summary>
/// This interface defines an identified data item.
/// </summary>
public static class IIdentifiedExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="id"></param>
    public static T WithId<T>(
        this T obj,
        string id = null)
        where T : IIdentified
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Identifier = id ?? StringHelper.NewGuid();

        return obj;
    }
}
