using BindOpen.Data;
using BindOpen.Data.Assemblies;
using BindOpen.Data.Meta;
using BindOpen.Data.Meta.Reflection;
using BindOpen.Data.Stores;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using BindOpen.Scoping.Connectors;
using BindOpen.Scoping.Fluent;
using System;

namespace BindOpen.Scoping;

/// <summary>
/// This class provides extension methods for creating and opening connectors within a <see cref="IBdoScope"/>.
/// </summary>
public static partial class BdoConnectorExtensions
{
    // Create ------------------------------------------

    /// <summary>
    /// Creates an instance of the connector matching the specified data type.
    /// </summary>
    /// <param name="scope">The scope to create the connector in.</param>
    /// <param name="dataType">The data type matching the connector.</param>
    /// <param name="metaSet">The optional metadata set to initialize the connector with.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The created <see cref="IBdoConnector"/>, or <see langword="null"/> when it cannot be resolved.</returns>
    public static IBdoConnector CreateConnector(
        this IBdoScope scope,
        IBdoDataType dataType,
        IBdoMetaSet metaSet = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (dataType == null || scope?.Check(true, log: log) != true)
            return null;

        Type type = null;
        string definitionUniqueName = dataType.DefinitionUniqueName;

        // 1. Fast O(1) lookup via ExtensionStore when DefinitionUniqueName is specified
        if (!string.IsNullOrEmpty(definitionUniqueName))
        {
            var definition = scope.ExtensionStore?.GetDefinition(BdoExtensionKinds.Connector, definitionUniqueName)
                as IBdoConnectorDefinition;

            if (definition != null)
            {
                type = definition.RuntimeType;
                definitionUniqueName = definition.UniqueName ?? definitionUniqueName;
            }
        }

        // 2. Fallback to generic DataType runtime resolution (ClassReference, Type, etc.)
        type ??= dataType.GetRuntimeType(scope, log);
        if (type == null)
            return null;

        definitionUniqueName ??= scope.ExtensionStore?.GetDefinitionFromType(type)?.UniqueName;

        return InstantiateConnector(scope, type, definitionUniqueName, metaSet, varSet, log);
    }

    /// <summary>
    /// Creates an instance of the connector described by the specified configuration.
    /// </summary>
    /// <param name="scope">The scope to create the connector in.</param>
    /// <param name="config">The configuration describing the connector.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The created <see cref="IBdoConnector"/>, or <see langword="null"/> when it cannot be created.</returns>
    public static IBdoConnector CreateConnector(
        this IBdoScope scope,
        IBdoConfiguration config,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (config == null) return null;

        return scope.CreateConnector(config.DataType, config, varSet, log);
    }

    /// <summary>
    /// Creates an instance of the connector described by the specified meta object.
    /// </summary>
    /// <param name="scope">The scope to create the connector in.</param>
    /// <param name="meta">The meta object describing the connector.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The created <see cref="IBdoConnector"/>, or <see langword="null"/> when it cannot be created.</returns>
    public static IBdoConnector CreateConnector(
        this IBdoScope scope,
        IBdoMetaObject meta,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (meta == null) return null;

        return scope.CreateConnector(meta.DataType, meta.Detail, varSet, log);
    }

    /// <summary>
    /// Creates a strongly-typed connector instance of <typeparamref name="T"/> in O(1)
    /// without reflection or intermediate <see cref="IBdoDataType"/> allocations.
    /// </summary>
    /// <typeparam name="T">The connector type to create.</typeparam>
    /// <param name="scope">The scope to create the connector in.</param>
    /// <param name="metaSet">The optional metadata set to initialize the connector with.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The created connector instance, or <see langword="null"/> when the scope is invalid.</returns>
    public static T CreateConnector<T>(
        this IBdoScope scope,
        IBdoMetaSet metaSet = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        where T : class, IBdoConnector, new()
    {
        if (scope?.Check(true, log: log) != true)
            return null;

        var connector = new T
        {
            DefinitionUniqueName = scope.ExtensionStore?.GetDefinitionFromType(typeof(T))?.UniqueName
        };

        if (metaSet != null)
        {
            connector.UpdateFromMeta(metaSet, true, scope: scope, varSet: varSet);
        }

        return connector;
    }

    /// <summary>
    /// Creates a connector instance by its unique definition name in O(1)
    /// without allocating an intermediate <see cref="IBdoDataType"/>.
    /// </summary>
    /// <param name="scope">The scope to create the connector in.</param>
    /// <param name="definitionUniqueName">The unique name of the connector definition.</param>
    /// <param name="metaSet">The optional metadata set to initialize the connector with.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The created <see cref="IBdoConnector"/>, or <see langword="null"/> when it cannot be resolved.</returns>
    public static IBdoConnector CreateConnector(
        this IBdoScope scope,
        string definitionUniqueName,
        IBdoMetaSet metaSet = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (string.IsNullOrEmpty(definitionUniqueName) || scope?.Check(true, log: log) != true)
            return null;

        var definition = scope.ExtensionStore?.GetDefinition(BdoExtensionKinds.Connector, definitionUniqueName)
            as IBdoConnectorDefinition;
        var type = definition?.RuntimeType;

        if (type == null)
        {
            var dataType = BdoData.NewDataType(BdoExtensionKinds.Connector, definitionUniqueName);
            return scope.CreateConnector(dataType, metaSet, varSet, log);
        }

        return InstantiateConnector(scope, type, definition.UniqueName ?? definitionUniqueName, metaSet, varSet, log);
    }

    /// <summary>
    /// Creates a connector instance from the specified data source.
    /// </summary>
    /// <param name="scope">The scope to create the connector in.</param>
    /// <param name="dataSource">The data source to create the connector from.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The created <see cref="IBdoConnector"/>, or <see langword="null"/> when it cannot be created.</returns>
    public static IBdoConnector CreateConnector(
        this IBdoScope scope,
        IBdoDatasource dataSource,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (dataSource == null) return null;

        dataSource.UpdateDetail(null);
        return scope.CreateConnector(dataSource.DataType, dataSource.Detail, varSet, log);
    }

    // Internal Instantiation Helper -------------------

    private static IBdoConnector InstantiateConnector(
        IBdoScope scope,
        Type runtimeType,
        string definitionUniqueName,
        IBdoMetaSet metaSet,
        IBdoMetaSet varSet,
        IBdoLog log)
    {
        object item = runtimeType.CreateInstance(log);

        if (log?.HasEvent(BdoEventKinds.Error, BdoEventKinds.Exception) == true)
            return null;

        if (item is IBdoConnector connector)
        {
            connector.DefinitionUniqueName = definitionUniqueName;

            if (metaSet != null)
            {
                connector.UpdateFromMeta(metaSet, true, scope: scope, varSet: varSet);
            }

            return connector;
        }

        return null;
    }

    // Connected Service & Connection ------------------

    /// <summary>
    /// Creates a new connected service bound to the specified connector.
    /// </summary>
    /// <typeparam name="T">The connected service type to create.</typeparam>
    /// <param name="scope">The scope to create the service in.</param>
    /// <param name="connector">The connector to bind the service to.</param>
    /// <returns>The created <see cref="IBdoConnected"/> service, or <see langword="null"/> when it cannot be created.</returns>
    public static T CreateConnected<T>(
        this IBdoScope scope,
        IBdoConnector connector)
        where T : IBdoConnected, new()
    {
        var service = scope.CreateScoped<T>();
        service?.WithConnector(connector);

        return service;
    }

    /// <summary>
    /// Creates and opens a connection of type <typeparamref name="T"/> from the specified meta object.
    /// </summary>
    /// <typeparam name="T">The connection type to create.</typeparam>
    /// <param name="scope">The scope to create the connection in.</param>
    /// <param name="meta">The meta object describing the connection.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The opened connection, or <see langword="null"/> when it cannot be created.</returns>
    public static T Open<T>(
        this IBdoScope scope,
        IBdoMetaObject meta,
        IBdoLog log = null)
        where T : class, IBdoConnection
    {
        if (meta == null)
        {
            log?.AddEvent(BdoEventKinds.Error, "Connection missing");
            return default;
        }

        if (scope?.Check(true, log: log) == true)
        {
            var connector = scope.CreateConnector(meta, log: log);
            if (connector != null)
            {
                var connection = connector.NewConnection(log) as T;
                connection?.Connect(log);

                return connection;
            }
        }

        return default;
    }

    // Connection String Helpers -----------------------

    /// <summary>
    /// Adds or updates the connection string entry on the specified meta set.
    /// </summary>
    /// <typeparam name="T">The type of the meta set.</typeparam>
    /// <param name="metaSet">The meta set to update.</param>
    /// <param name="connectionString">The connection string to store.</param>
    /// <returns>The same meta set for fluent chaining.</returns>
    public static T WithConnectionString<T>(
        this T metaSet,
        string connectionString)
        where T : IBdoMetaSet
    {
        metaSet?.AddItems(("connectionString", connectionString));
        return metaSet;
    }

    /// <summary>
    /// Gets the connection string entry from the specified meta set.
    /// </summary>
    /// <typeparam name="T">The type of the meta set.</typeparam>
    /// <param name="metaSet">The meta set to read from.</param>
    /// <returns>The stored connection string, or <see langword="null"/> when absent.</returns>
    public static string GetConnectionString<T>(
        this T metaSet)
        where T : IBdoMetaSet
    {
        return metaSet?.GetData<string>("connectionString");
    }
}