using BindOpen.Data;
using BindOpen.Data.Assemblies;
using BindOpen.Data.Meta;
using BindOpen.Data.Meta.Reflection;
using BindOpen.Data.Stores;
using BindOpen.Logging;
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
    public static string GetConnectionString<T>(
        this T metaSet)
        where T : IBdoMetaSet
    {
        return metaSet?.GetData<string>("connectionString");
    }
}