using BindOpen.Data.Meta;
using BindOpen.Scoping.Functions;

namespace BindOpen.Scoping.Script.Stores;

/// <summary>
/// This static class contains the standard implementation of metadata-related script functions.
/// </summary>
public static partial class FunctionStore
{
    /// <summary>
    /// Retrieves the data value of the specified metadata element within the current script domain.
    /// </summary>
    /// <param name="data">The metadata element to evaluate.</param>
    /// <param name="scriptDomain">The current script execution domain providing context.</param>
    /// <returns>Returns the evaluated data object.</returns>
    [BdoFunction("value")]
    public static object BdoValue(
        this IBdoMetaData data,
        IBdoScriptDomain scriptDomain = null)
    {
        // Extracts data using the scope, variables, and log from the domain
        return data?.GetData(scriptDomain?.Scope, scriptDomain?.VariableSet, scriptDomain?.Log);
    }

    /// <summary>
    /// Retrieves a specific descendant from a metadata set based on a path of tokens.
    /// </summary>
    /// <param name="set">The metadata set to search.</param>
    /// <param name="tokens">The path tokens (names or indexes) identifying the descendant.</param>
    /// <returns>Returns the found <see cref="IBdoMetaData"/>; otherwise, null.</returns>
    [BdoFunction("descendant")]
    public static IBdoMetaData Descendant(
        this IBdoMetaData meta,
        params object[] tokens)
    {
        if (meta is IBdoMetaSet metaSet)
            return metaSet.Descendant<IBdoMetaData>(tokens);
        if (meta is IBdoMetaObject metaObject)
            return metaObject.Descendant<IBdoMetaData>(tokens);
        return null;
    }

    /// <summary>
    /// Checks for the existence of a descendant within a metadata set.
    /// </summary>
    /// <param name="set">The metadata set to check.</param>
    /// <param name="tokens">The path tokens identifying the potential descendant.</param>
    /// <returns>Returns <c>true</c> if the descendant exists; otherwise, <c>false</c>.</returns>
    [BdoFunction("has")]
    public static bool Has(
        this IBdoMetaData meta,
        string key = null)
    {
        if (meta is IBdoMetaSet metaSet)
            return metaSet.Has(key);
        if (meta is IBdoMetaObject metaObject)
            return metaObject.Has(key);
        return false;
    }
}