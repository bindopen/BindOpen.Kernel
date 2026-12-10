using System;
namespace BindOpen.Data;

/// <summary>
/// This static class extends IActivable interface.
/// </summary>
public static class ISingleChildParentExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="item">The item parameter.</param>
    /// <param name="child">The child parameter.</param>
    public static Q WithChild<Q, T>(this Q item, T child)
        where Q : ISingleChildParent<T>
        where T : IReferenced
    {
        ArgumentNullException.ThrowIfNull(item);
        item.Child = child;

        return item;
    }
}
