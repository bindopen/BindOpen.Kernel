using BindOpen.Data.Stores;
using System;
using System.Collections.Generic;

namespace BindOpen.Scoping.Stores;

/// <summary>
/// This static class provides extension methods for <see cref="IExtensionLoadOptions"/> 
/// to enable a fluent configuration of extension loading.
/// </summary>
public static partial class ExtensionLoadOptionsExtensions
{
    /// <summary>
    /// Adds a data source to the specified load options.
    /// </summary>
    /// <typeparam name="T">The type of the load options.</typeparam>
    /// <param name="options">The load options instance to update.</param>
    /// <param name="kind">The kind of data source (e.g., Memory, File, etc.).</param>
    /// <param name="uri">The URI of the data source.</param>
    /// <returns>Returns the load options instance for fluent chaining.</returns>
    public static T AddSource<T>(
        this T options,
        DatasourceKind kind,
        string uri = null)
        where T : IExtensionLoadOptions
    {
        if (options != null)
        {
            options.Sources ??= new List<(DatasourceKind Kind, string Uri)>();
            options.Sources.Add((kind, uri));
        }
        return options;
    }

    /// <summary>
    /// Sets the specific extension kinds to consider for the loading process.
    /// </summary>
    /// <typeparam name="T">The type of the load options.</typeparam>
    /// <param name="options">The load options instance to update.</param>
    /// <param name="extensionKinds">The array of extension kinds to consider.</param>
    /// <returns>Returns the load options instance for fluent chaining.</returns>
    public static T WithExtensionKinds<T>(
        this T options,
        params BdoExtensionKinds[] extensionKinds)
        where T : IExtensionLoadOptions
    {
        ArgumentNullException.ThrowIfNull(options);
        options.ExtensionKinds = extensionKinds != null ? [.. extensionKinds] : [];
        return options;
    }

    /// <summary>
    /// Registers an explicit extension type to inspect directly without scanning its entire assembly.
    /// </summary>
    /// <typeparam name="T">The type of the load options.</typeparam>
    /// <typeparam name="TExtension">The extension class or static function container type.</typeparam>
    /// <param name="options">The load options instance to update.</param>
    /// <returns>Returns the load options instance for fluent chaining.</returns>
    public static T AddType<T, TExtension>(this T options)
        where T : IExtensionLoadOptions
        => options.AddTypes(typeof(TExtension));

    /// <summary>
    /// Registers explicit extension types to inspect directly without scanning their entire assemblies.
    /// </summary>
    /// <typeparam name="T">The type of the load options.</typeparam>
    /// <param name="options">The load options instance to update.</param>
    /// <param name="types">The runtime types to inspect.</param>
    /// <returns>Returns the load options instance for fluent chaining.</returns>
    public static T AddTypes<T>(
        this T options,
        params Type[] types)
        where T : IExtensionLoadOptions
    {
        if (options is ExtensionLoadOptions extOptions && types != null)
        {
            extOptions.Types ??= [];
            for (int i = 0; i < types.Length; i++)
            {
                var type = types[i];
                if (type != null && !extOptions.Types.Contains(type))
                {
                    extOptions.Types.Add(type);
                }
            }
        }
        return options;
    }

    /// <summary>
    /// Registers pre-built extension definitions directly without any reflection.
    /// </summary>
    /// <typeparam name="T">The type of the load options.</typeparam>
    /// <param name="options">The load options instance to update.</param>
    /// <param name="definitions">The pre-built extension definitions to add.</param>
    /// <returns>Returns the load options instance for fluent chaining.</returns>
    public static T AddDefinitions<T>(
        this T options,
        params IBdoExtensionDefinition[] definitions)
        where T : IExtensionLoadOptions
    {
        if (options is ExtensionLoadOptions extOptions && definitions != null)
        {
            extOptions.Definitions ??= [];
            for (int i = 0; i < definitions.Length; i++)
            {
                var definition = definitions[i];
                if (definition != null)
                {
                    extOptions.Definitions.Add(definition);
                }
            }
        }
        return options;
    }
}