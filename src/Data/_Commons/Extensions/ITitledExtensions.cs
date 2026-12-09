using System;
namespace BindOpen.Data;

/// <summary>
/// This interface defines an described data item.
/// </summary>
public static class ITitledExtensions
{
    /// <summary>
    /// Assigns the given title text to the titled object.
    /// </summary>
    /// <typeparam name="T">The type of the titled object.</typeparam>
    /// <param name="obj">The titled object.</param>
    /// <param name="text">The title text to assign.</param>
    /// <returns>Returns the object with the title assigned.</returns>
    public static T WithTitle<T>(
        this T obj,
        string text)
        where T : ITitled
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Title = text;

        return obj;
    }
}
