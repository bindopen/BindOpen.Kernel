using System;
namespace BindOpen.Data;

/// <summary>
/// This interface defines an named data item.
/// </summary>
public static class INamedExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="name"></param>
    public static T WithName<T>(
        this T obj,
        string name)
        where T : INamed
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Name = name;

        return obj;
    }
}
