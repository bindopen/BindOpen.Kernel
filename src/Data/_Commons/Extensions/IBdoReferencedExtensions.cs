using BindOpen.Data.Helpers;

namespace BindOpen.Data;

/// <summary>
/// This interface defines a storable data item.
/// </summary>
public static class IBdoReferencedExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="reference">The reference parameter.</param>
    /// <param name="date"></param>
    /// <returns></returns>
    public static T WithReference<T>(
        this T obj,
        IBdoReference reference = null)
        where T : IBdoReferenced
    {
        obj?.Reference = reference;

        return obj;
    }

    public static bool OfReference<T>(
        this T obj,
        string reference)
        where T : IBdoReferenced
    {
        return
            obj != null &&
            (reference == obj.Reference?.Identifier
                    || reference == StringHelper.__Star
                    || reference.BdoKeyEquals(obj.Reference?.Identifier));
    }
}
