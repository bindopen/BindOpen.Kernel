using System;
namespace BindOpen.Data;

/// <summary>
/// This interface defines a indexed data.
/// </summary>
public static class IIndexedExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="obj">The obj parameter.</param>
    public static int? GetIndexValue(this IIndexed obj)
    {
        if (obj == null) return -1;

        return obj.Index < 0 ? int.MaxValue : obj.Index;
    }
}
