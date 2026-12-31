using BindOpen.Data.Meta;
using BindOpen.Logging.Logs;
using BindOpen.Scoping.Connectors;
using BindOpen.Scoping.Script;
using System;
using System.Linq;

namespace BindOpen.Scoping.Fluent;

/// <summary>
/// This static class provides extension methods for <see cref="IBdoConnected"/> objects.
/// </summary>
public static class ScopingFluentExtensions
{
    /// <summary>
    /// Sets the connector for the specified connected object.
    /// </summary>
    /// <typeparam name="T">The type of the connected object.</typeparam>
    /// <param name="connected">The object to which the connector will be attached.</param>
    /// <param name="connector">The BindOpen connector to attach.</param>
    /// <returns>Returns the specified connected object for fluent chaining.</returns>
    /// <remarks>
    /// Linking a connector allows the object to interact with external data sources 
    /// or services defined within the current scope.
    /// </remarks>
    public static T WithConnector<T>(
        this T connected,
        IBdoConnector connector)
        where T : IBdoConnected
    {
        ArgumentNullException.ThrowIfNull(connected);
        connected.Connector = connector;

        return connected;
    }

    /// <summary>
    /// Sets the connection string of the specified connector.
    /// </summary>
    /// <typeparam name="T">The type of the connector.</typeparam>
    /// <param name="connector">The connector to configure.</param>
    /// <param name="connectionString">The connection string to set.</param>
    /// <returns>Returns the specified connector for fluent chaining.</returns>
    public static T WithConnectionString<T>(
        this T connector,
        string connectionString)
        where T : IBdoConnector
    {
        ArgumentNullException.ThrowIfNull(connector);
        connector.ConnectionString = connectionString;

        return connector;
    }

    /// <summary>
    /// Sets the connection timeout of the specified connector.
    /// </summary>
    /// <typeparam name="T">The type of the connector.</typeparam>
    /// <param name="connector">The connector to configure.</param>
    /// <param name="timeOut">The timeout value in seconds.</param>
    /// <returns>Returns the specified connector for fluent chaining.</returns>
    public static T WithConnectionTimeOut<T>(
        this T connector,
        int timeOut)
        where T : IBdoConnector
    {
        ArgumentNullException.ThrowIfNull(connector);
        connector.ConnectionTimeOut = timeOut;

        return connector;
    }

    /// <summary>
    /// Sets the package definition of this instance.
    /// </summary>
    /// <param name="obj">The extension definition to configure.</param>
    /// <param name="definition">The package definition to set.</param>
    public static T WithPackage<T>(
        this T obj,
        IBdoPackageDefinition definition)
        where T : IBdoExtensionDefinition
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.PackageDefinition = definition;
        return obj;
    }

    /// <summary>
    /// Sets the image URI of this instance.
    /// </summary>
    /// <param name="obj">The extension definition to configure.</param>
    /// <param name="imageUri">The image URI to set.</param>
    public static T WithImageUri<T>(
        this T obj,
        string imageUri)
        where T : IBdoExtensionDefinition
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.ImageUri = imageUri;
        return obj;
    }

    /// <summary>
    /// Sets whether this instance is editable.
    /// </summary>
    /// <param name="obj">The extension definition to configure.</param>
    /// <param name="isEditable">Indicates whether the extension is editable.</param>
    public static T AsEditable<T>(
        this T obj,
        bool isEditable)
        where T : IBdoExtensionDefinition
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.IsEditable = isEditable;
        return obj;
    }

    /// <summary>
    /// Sets whether this instance is indexed.
    /// </summary>
    /// <param name="obj">The extension definition to configure.</param>
    /// <param name="isIndexed">Indicates whether the extension should be indexed.</param>
    public static T AsIndexed<T>(
        this T obj,
        bool isIndexed)
        where T : IBdoExtensionDefinition
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.IsIndexed = isIndexed;
        return obj;
    }

    /// <summary>
    /// Sets the library ID of this instance.
    /// </summary>
    /// <param name="obj">The extension definition to configure.</param>
    /// <param name="libraryId">The library ID to set.</param>
    public static T WithLibraryId<T>(
        this T obj,
        string libraryId)
        where T : IBdoExtensionDefinition
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.LibraryId = libraryId;
        return obj;
    }

    /// <summary>
    /// Sets the groups of the specified dictionary, replacing any existing ones.
    /// </summary>
    /// <param name="obj">The extension dictionary to configure.</param>
    /// <param name="groups">The extension groups to set.</param>
    public static T WithGroups<T>(
        this T obj,
        params IBdoExtensionGroup[] groups)
        where T : IBdoExtensionDictionary
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Groups = groups?.ToList() ?? [];
        return obj;
    }

    /// <summary>
    /// Sets the library name for the specified dictionary.
    /// </summary>
    /// <param name="obj">The extension dictionary to configure.</param>
    /// <param name="libraryName">The library name to set.</param>
    public static T WithLibraryName<T>(
        this T obj,
        string libraryName)
        where T : IBdoExtensionDictionary
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.LibraryName = libraryName;
        return obj;
    }

    /// <summary>
    /// Sets the scope of the specified scoped object.
    /// </summary>
    /// <typeparam name="T">The type of the scoped object.</typeparam>
    /// <param name="scoped">The object to which the scope will be attached.</param>
    /// <param name="scope">The BindOpen scope to attach.</param>
    /// <returns>Returns the specified scoped object for fluent chaining.</returns>
    public static T WithScope<T>(
        this T scoped,
        IBdoScope scope)
        where T : IBdoScoped
    {
        ArgumentNullException.ThrowIfNull(scoped);
        scoped.Scope = scope;

        return scoped;
    }

    /// <summary>
    /// Sets the variable set of the specified script domain.
    /// </summary>
    /// <typeparam name="T">The type of the script domain.</typeparam>
    /// <param name="function">The script domain to configure.</param>
    /// <param name="variableSet">The variable set to set.</param>
    /// <returns>Returns the specified script domain for fluent chaining.</returns>
    public static T WithVariableSet<T>(
        this T function,
        IBdoMetaSet variableSet)
        where T : IBdoScriptContext
    {
        ArgumentNullException.ThrowIfNull(function);
        function.VariableSet = variableSet;

        return function;
    }

    /// <summary>
    /// Sets the log of the specified script domain.
    /// </summary>
    /// <typeparam name="T">The type of the script domain.</typeparam>
    /// <param name="function">The script domain to configure.</param>
    /// <param name="log">The log to set.</param>
    /// <returns>Returns the specified script domain for fluent chaining.</returns>
    public static T WithLog<T>(
        this T function,
        IBdoLog log)
        where T : IBdoScriptContext
    {
        ArgumentNullException.ThrowIfNull(function);
        function.Log = log;

        return function;
    }

    /// <summary>
    /// Sets the scriptword of the specified script domain.
    /// </summary>
    /// <typeparam name="T">The type of the script domain.</typeparam>
    /// <param name="function">The script domain to configure.</param>
    /// <param name="word">The scriptword to set.</param>
    /// <returns>Returns the specified script domain for fluent chaining.</returns>
    public static T WithScriptword<T>(
        this T function,
        IBdoScriptword word)
        where T : IBdoScriptContext
    {
        ArgumentNullException.ThrowIfNull(function);
        function.Scriptword = word;

        return function;
    }

    /// <summary>
    /// Adds the specified groups to the dictionary's existing groups.
    /// </summary>
    /// <param name="obj">The extension dictionary to configure.</param>
    /// <param name="groups">The extension groups to add.</param>
    public static T AddGroups<T>(
        this T obj,
        params IBdoExtensionGroup[] groups)
        where T : IBdoExtensionDictionary
    {
        if (obj != null && groups != null)
        {
            obj.Groups ??= [];
            foreach (var group in groups)
            {
                obj.Groups.Add(group);
            }
        }
        return obj;
    }

    /// <summary>
    /// Sets the token kind of the scriptword.
    /// </summary>
    /// <typeparam name="T">The type of scriptword.</typeparam>
    /// <param name="word">The scriptword to configure.</param>
    /// <param name="kind">The kind of token to assign.</param>
    /// <returns>Returns the specified scriptword for fluent chaining.</returns>
    public static T WithTokenKind<T>(
        this T word,
        ScriptTokenKinds kind)
        where T : IBdoScriptword
    {
        ArgumentNullException.ThrowIfNull(word);
        word.TokenKind = kind;

        return word;
    }

    /// <summary>
    /// Sets the child scriptword, creating a bi-directional link.
    /// </summary>
    /// <typeparam name="T">The type of scriptword.</typeparam>
    /// <param name="word">The current scriptword (parent).</param>
    /// <param name="scriptword">The scriptword to add as a child.</param>
    /// <returns>Returns the parent scriptword.</returns>
    public static T WithChild<T>(
        this T word, IBdoScriptword scriptword)
        where T : IBdoScriptword
    {
        ArgumentNullException.ThrowIfNull(word);
        word.Child = scriptword;

        scriptword?.Parent = word;

        return word;
    }

    /// <summary>
    /// Sets the parent of the current scriptword by adding it as a child to the specified parent.
    /// </summary>
    /// <typeparam name="T">The type of scriptword.</typeparam>
    /// <param name="word">The current scriptword.</param>
    /// <param name="scriptword">The scriptword to set as parent.</param>
    /// <returns>Returns the current scriptword.</returns>
    public static T WithParent<T>(
        this T word, IBdoScriptword scriptword)
        where T : IBdoScriptword
    {
        scriptword?.WithChild(word);

        return word;
    }
}
