using System;
namespace BindOpen.Data;

/// <summary>
/// This static class extends IDefaultable interface.
/// </summary>
public static class IDefaultableExtensions
{
    /// <summary>
    /// Indicates whether the specified defautable object.
    /// </summary>
    /// <param name="source">The source parameter.</param>
    /// <param name="isDefault">Indicates whether the specified object is default.</param>
    /// <returns>Returns the specified defautable object.</returns>
    public static T AsDefault<T>(
        this T source,
        bool isDefault = true)
        where T : IDefaultable
    {
        ArgumentNullException.ThrowIfNull(source);
        source.IsDefault = isDefault;

        return source;
    }
}
