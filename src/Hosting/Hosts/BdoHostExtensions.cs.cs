using BindOpen.Data;
using BindOpen.Hosting.Settings;
using System;

namespace BindOpen.Hosting;

/// <summary>
/// This static class provides extension methods for <see cref="IBdoHost"/>.
/// </summary>
public static class BdoHostExtensions
{
    /// <summary>
    /// Configures the application host.
    /// </summary>
    /// <param name="setupOptions">The setup action to consider.</param>
    /// <returns>Returns the application host.</returns>
    public static T Configure<T>(this T host, Action<IBdoHostOptions> setupOptions)
        where T : IBdoHost
    {
        if (host != null)
        {
            host.Options ??= BdoData.New<BdoHostOptions>();
            setupOptions?.Invoke(host.Options);
        }

        return host;
    }
}