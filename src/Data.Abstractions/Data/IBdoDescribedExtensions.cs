namespace BindOpen.Data;

/// <summary>
/// This static class provides extension methods to handle described data items.
/// </summary>
public static class IBdoDescribedExtensions
{
    /// <summary>
    /// Gets the description text of the specified described data item.
    /// </summary>
    /// <typeparam name="T">The type of the object to consider.</typeparam>
    /// <param name="obj">The described data item to consider.</param>
    /// <param name="key">The locale or language key to consider.</param>
    /// <param name="defaultKey">The default key to consider.</param>
    /// <returns>The description text or null if not found.</returns>
    public static string GetDescriptionText<T>(
        this T obj,
        string key = StringTokens.__Star,
        string defaultKey = StringTokens.__Star)
        where T : IBdoDescribed
    {
        return obj?.Description?[key, defaultKey];
    }
}
