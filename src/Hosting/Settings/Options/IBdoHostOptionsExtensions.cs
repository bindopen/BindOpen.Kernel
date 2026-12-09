using BindOpen.Data.Helpers;
using BindOpen.Hosting.Settings;
using System;

namespace BindOpen.Hosting;

/// <summary>
/// This static class provides extension methods for <see cref="IBdoHostOptions"/>.
/// </summary>
public static class IBdoHostOptionsExtensions
{
    /// <summary>
    /// Sets the library folder path.
    /// </summary>
    /// <param name="path">The library folder path.</param>
    /// <returns>Returns the options instance.</returns>
    public static T WithLibraryFolder<T>(this T settings, string path)
        where T : IBdoHostOptions
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings.LibraryFolderPath = path;

        return settings;
    }

    /// <summary>
    /// Gets the settings of the specified type.
    /// </summary>
    /// <typeparam name="T">The type of the settings.</typeparam>
    /// <returns>Returns the settings.</returns>
    public static T GetSettings<T>(this IBdoHostOptions options)
        where T : IBdoSettings
    {
        return options.Settings.As<T>();
    }
}
