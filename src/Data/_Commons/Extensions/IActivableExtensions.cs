using System;
namespace BindOpen.Data;

/// <summary>
/// This interface defines a storable data item.
/// </summary>
public static class IActivableExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="active">The active parameter.</param>
    /// <param name="date"></param>
    /// <returns></returns>
    public static T AsActive<T>(
        this T obj,
        bool active = true)
        where T : IActivable
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.IsActive = active;

        return obj;
    }
}
