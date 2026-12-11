using System;
namespace BindOpen.Data;

/// <summary>
/// This static class provides extension methods to handle indexed data.
/// </summary>
public static class IIndexedExtensions
{
    /// <summary>
    /// Gets the index value of the specified indexed object.
    /// </summary>
    /// <param name="obj">The indexed object to consider.</param>
    /// <returns>The index value or null if the object has no valid index.</returns>
    public static int? GetIndexValue(this IIndexed obj)
    {
        if (obj == null) return -1;

        return obj.Index < 0 ? int.MaxValue : obj.Index;
    }
}
