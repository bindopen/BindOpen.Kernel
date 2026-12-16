using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using System;
using System.Runtime.InteropServices;

namespace BindOpen.Scoping.Connectors;

/// <summary>
/// This static class provides extension methods for <see cref="IBdoConnector"/>.
/// </summary>
public static class IBdoConnectorExtensions
{
    /// <summary>
    /// Executes an action using a managed connection instance.
    /// </summary>
    /// <param name="connector">The connector to use.</param>
    /// <param name="action">The action to execute, receiving the connection and the current log.</param>
    /// <param name="autoConnect">Indicates whether the connection should be automatically opened before the action.</param>
    /// <param name="log">The log to use for tracking the operation.</param>
    /// <remarks>The connection is automatically disposed of after the action completes.</remarks>
    public static void UsingConnection(
        this IBdoConnector connector,
        Action<IBdoConnection, IBdoLog> action,
        bool autoConnect = true,
        IBdoLog log = null)
    {
        if (connector != null)
        {
            using var connection = connector.NewConnection(log);
            if (connection != null)
            {
                if (autoConnect)
                {
                    try
                    {
                        connection.Connect(log);
                    }
                    catch (ExternalException ex)
                    {
                        log?.AddEvent(BdoEventKinds.Exception,
                            "An exception occurred while trying to open the connection",
                            ex.ToString());
                    }
                }

                action?.Invoke(connection, log);
            }
        }
    }

    /// <summary>
    /// Executes an action using a strongly-typed managed connection instance.
    /// </summary>
    /// <typeparam name="TConnection">The type of the connection.</typeparam>
    /// <param name="connector">The generic connector to use.</param>
    /// <param name="action">The action to execute.</param>
    /// <param name="autoConnect">Indicates whether the connection should be automatically opened.</param>
    /// <param name="log">The log to use for tracking.</param>
    public static void UsingConnection<TConnection>(
        this IBdoConnector<TConnection> connector,
        Action<TConnection, IBdoLog> action,
        bool autoConnect = true,
        IBdoLog log = null)
        where TConnection : IBdoConnection
    {
        (connector as IBdoConnector).UsingConnection(
            (conn, log) => action?.Invoke((TConnection)conn, log),
            autoConnect, log);
    }
}
