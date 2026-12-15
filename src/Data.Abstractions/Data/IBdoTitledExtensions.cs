namespace BindOpen.Data;

/// <summary>
/// This static class provides extension methods to handle titled data items.
/// </summary>
public static class IBdoTitledExtensions
{
    /// <summary>
    /// Gets the title text of the specified titled data item.
    /// </summary>
    /// <typeparam name="T">The type of the object to consider.</typeparam>
    /// <param name="obj">The titled data item to consider.</param>
    /// <param name="key">The locale or language key to consider.</param>
    /// <param name="defaultKey">The default key to consider.</param>
    /// <returns>The title text or null if not found.</returns>
    public static string GetTitleText<T>(
        this T obj,
        string key = StringTokens.__Star,
        string defaultKey = StringTokens.__Star)
        where T : IBdoTitled
    {
        return obj?.Title?[key, defaultKey];
    }
}
