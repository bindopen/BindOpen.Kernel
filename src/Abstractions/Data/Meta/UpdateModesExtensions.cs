using System;
using System.Linq;

namespace BindOpen.Data.Meta;

/// <summary>
/// This class represents an update mode extension.
/// </summary>
public static class UpdateModesExtensions
{
    /// <summary>
    /// Indicates whether the specified update mode list contains the specified update mode.
    /// </summary>
    /// <param name="updateModes">The update modes to consider.</param>
    /// <param name="modes">The specified update modes to consider.</param>
    /// <returns>True if the list contains all the specified update modes.</returns>
    public static bool Has(
        this UpdateModes[] updateModes,
        params UpdateModes[] modes)
    {
        var b = false;
        foreach (var mode in modes)
        {
            b |= (updateModes.Aggregate((current, value) => current | value) & mode) == mode;
        }
        return b;
    }

    /// <summary>
    /// Gets the specified list excluding the second specified list.
    /// </summary>
    /// <param name="updateModes">The update modes to consider.</param>
    /// <param name="excludingUpdateModes">The excluding update modes to consider.</param>
    /// <returns>The updated modes.</returns>
    public static UpdateModes[] Excluding(
        this UpdateModes[] updateModes,
        params UpdateModes[] excludingUpdateModes)
    {
        UpdateModes updateMode = updateModes.Aggregate((current, value) => current | value) & ~excludingUpdateModes.Aggregate((current, value) => current | value);

        return [.. Enum.GetValues<UpdateModes>().Cast<UpdateModes>().Where(p => (p & updateMode) == p)];
    }

    /// <summary>
    /// Gets the specified list excluding the second specified list.
    /// </summary>
    /// <param name="updateMode">The update mode to consider.</param>
    /// <param name="excludingUpdateModes">The excluding update modes to consider.</param>
    /// <returns>The updated modes.</returns>
    public static UpdateModes[] Excluding(
        this UpdateModes updateMode,
        params UpdateModes[] excludingUpdateModes)
    {
        return (new[] { updateMode }).Excluding(excludingUpdateModes);
    }
}
