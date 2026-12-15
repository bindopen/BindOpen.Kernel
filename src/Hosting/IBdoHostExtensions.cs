using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using BindOpen.Hosting.Settings;
using System;

namespace BindOpen.Hosting;

/// <summary>
/// This static class provides extension methods for <see cref="IBdoHost"/>.
/// </summary>
public static class IBdoHostExtensions
{
    /// <summary>
    /// Sets the specified options.
    /// </summary>
    /// <param name="host">The host to consider.</param>
    /// <param name="options">The options to consider.</param>
    /// <returns>Returns this instance.</returns>
    public static T WithSettings<T>(this T host, IBdoHostOptions options)
        where T : IBdoHost
    {
        ArgumentNullException.ThrowIfNull(host);
        host.Options = options;

        return host;
    }

    /// <summary>
    /// Runs the specified action.
    /// </summary>
    /// <param name="action">The action to consider.</param>
    /// <returns>Returns this instance.</returns>
    public static T RunAction<T>(this T host, Action<IBdoHost> action)
        where T : IBdoHost
    {
        if (host != null)
        {
            action?.Invoke(host);
        }

        return host;
    }

    /// <summary>
    /// Returns the path of the application temporary folder.
    /// </summary>
    /// <param name="pathKind">The kind of paths.</param>
    /// <returns>The path of the application temporary folder.</returns>
    public static string GetKnownPath<T>(this T host, BdoHostPathKind pathKind)
        where T : IBdoHost
    {
        string path = null;

        if (host != null)
        {
            switch (pathKind)
            {
                case BdoHostPathKind.RootFolder:
                    path = host.Options?.RootFolderPath;
                    break;
                case BdoHostPathKind.LibraryFolder:
                    path = host.Options?.LibraryFolderPath;
                    if (string.IsNullOrEmpty(path))
                    {
                        path = BdoDefaultHostPaths.__DefaultLibraryFolderPath.GetConcatenatedPath(host.GetKnownPath(BdoHostPathKind.RootFolder));
                    }
                    break;
            }
        }

        return (string.IsNullOrEmpty(path) ? null : path).ToPath();
    }
}
