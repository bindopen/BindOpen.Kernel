using BindOpen.Data.Helpers;

namespace BindOpen.Data;

/// <summary>
/// This interface defines an described data item.
/// </summary>
public static class IBdoTitledExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="obj"></param>
    /// <param name="key"></param>
    /// <param name="defaultKey"></param>
    /// <returns></returns>
    public static string GetTitleText<T>(
        this T obj,
        string key = StringHelper.__Star,
        string defaultKey = StringHelper.__Star)
        where T : IBdoTitled
    {
        return obj?.Title?[key, defaultKey];
    }
}
