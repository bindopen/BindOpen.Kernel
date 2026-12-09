using System;
namespace BindOpen.Data;

/// <summary>
/// This interface defines an named data item.
/// </summary>
public static class IDisplayNamedExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="displayName">The displayName parameter.</param>
    /// <param name="name"></param>
    public static T WithDisplayName<T>(
        this T obj,
        string displayName)
        where T : IDisplayNamed
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.DisplayName = displayName;

        return obj;
    }
}
