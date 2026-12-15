using BindOpen.Data.Meta;

namespace BindOpen.Data;

/// <summary>
/// This interface defines an described data item.
/// </summary>
public static class IBdoDetailedExtensions
{
    // Flag

    /// <summary>
    /// 
    /// </summary>
    /// <param name="flagName">The flag name to read.</param>
    /// <param name="detailed">The detailed object.</param>
    /// <returns>The flag value.</returns>
    public static bool GetFlagValue(
        this IBdoDetailed detailed,
        string flagName)
    {
        return detailed?.Detail?.GetData<bool?>(flagName) ?? false;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="obj">The detailed object.</param>
    public static IBdoMetaSet GetOrNewDetail(this IBdoDetailed obj)
    {
        return obj.Detail ??= BdoData.NewSet();
    }
}
