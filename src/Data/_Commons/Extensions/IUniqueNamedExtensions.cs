using System;
namespace BindOpen.Data;

/// <summary>
/// This interface defines an named data item.
/// </summary>
public static class IUniqueNamedExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="name"></param>
    public static T WithUniqueName<T>(
        this T obj,
        string name)
        where T : IUniqueNamed
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.UniqueName = name;

        return obj;
    }
}
