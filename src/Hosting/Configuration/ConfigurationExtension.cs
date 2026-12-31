using BindOpen.Data;
using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging.Logs;
using BindOpen.Scoping;
using Microsoft.Extensions.Configuration;
using System;

namespace BindOpen.Hosting.Configuration;

/// <summary>
/// This static class extends .Net core config.
/// </summary>
public static class ConfigurationExtension
{
    /// <summary>
    /// Gets the value of the specified key, converted to the specified type.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="config">The configuration instance.</param>
    /// <param name="key">The key of the value to get.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable set to consider.</param>
    /// <param name="log">The log to consider.</param>
    /// <returns>The value of the specified key.</returns>
    public static T GetBdoValue<T>(
        this IConfiguration config,
        string key, IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        where T : class
    {
        return config?.GetBdoValue<T>(key, default, scope, varSet, log);
    }

    /// <summary>
    /// Gets the value of the specified key, converted to the specified type,
    /// using a default value.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="config">The configuration instance.</param>
    /// <param name="key">The key of the value to get.</param>
    /// <param name="defaultValue">The default value to use if the key is not found.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable set to consider.</param>
    /// <param name="log">The log to consider.</param>
    /// <returns>The value of the specified key.</returns>
    public static T GetBdoValue<T>(
        this IConfiguration config,
        string key,
        string defaultValue,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        where T : class
    {
        return config?.GetBdoValue(typeof(T), key, defaultValue, scope, varSet, log) as T;
    }

    /// <summary>
    /// Gets the value of the specified key, converted to the specified type.
    /// </summary>
    /// <param name="config">The configuration instance.</param>
    /// <param name="type">The type to convert the value to.</param>
    /// <param name="key">The key of the value to get.</param>
    /// <returns>The value of the specified key.</returns>
    public static object GetBdoValue(
        this IConfiguration config,
        Type type,
        string key)
    {
        if (config == default) return default;
        return config.GetValue(type, key);
    }

    /// <summary>
    /// Gets the value of the specified key, converted to the specified type,
    /// using a default value.
    /// </summary>
    /// <param name="config">The configuration instance.</param>
    /// <param name="type">The type to convert the value to.</param>
    /// <param name="key">The key of the value to get.</param>
    /// <param name="defaultValue">The default value to use if the key is not found.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="varSet">The variable set to consider.</param>
    /// <param name="log">The log to consider.</param>
    /// <returns>The value of the specified key.</returns>
    public static object GetBdoValue(
        this IConfiguration config,
        Type type,
        string key,
        string defaultValue,
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (config == default) return default;
        var value = config.GetValue<string>(key, defaultValue);

        if (scope != null)
        {
            return ObjectHelper.ConvertValue(scope.Interpreter?.Evaluate(
                BdoData.NewExp(value, BdoExpressionKind.Script), varSet, log), type);
        }
        else if (type == typeof(string))
        {
            return ObjectHelper.ConvertValue(value, type);
        }
        return default;
    }
}