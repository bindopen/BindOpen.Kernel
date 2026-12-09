using BindOpen.Data.Helpers;
using System;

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
        ArgumentNullException.ThrowIfNull(obj);
        obj.Reference = reference;

        return obj;
    }

    /// <summary>
    /// Determines whether the referenced object matches the given reference identifier.
    /// </summary>
    /// <typeparam name="T">The type of the referenced object.</typeparam>
    /// <param name="obj">The referenced object.</param>
    /// <param name="reference">The reference identifier to compare against.</param>
    /// <returns>Returns true if the object matches the given reference.</returns>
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
