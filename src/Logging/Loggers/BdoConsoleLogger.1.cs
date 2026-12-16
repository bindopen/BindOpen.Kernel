using BindOpen.Data;
using BindOpen.Logging.Events;
using System;

namespace BindOpen.Logging.Loggers;

/// <summary>
/// This class represents a console logger that uses the specified formater.
/// </summary>
/// <typeparam name="T">The type of the logger formater.</typeparam>
public class BdoConsoleLogger<T>() : BdoLogger<T>()
    where T : IBdoLoggerFormater, new()
{
    /// <summary>
    /// Logs the specified log item.
    /// </summary>
    /// <param name="item">The log to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public override IResultItem Log(IBdoLog item, IBdoLog log = null)
        => item == null
            ? BdoData.NewResultItem(ResourceStatus.None)
            : WriteToConsole(_formater?.Format(item));

    /// <summary>
    /// Updates the execution of the specified log item.
    /// </summary>
    /// <param name="item">The log to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public override IResultItem UpdateExecution(IBdoLog item, IBdoLog log = null)
        => item?.Execution == null
            ? BdoData.NewResultItem(ResourceStatus.None)
            : WriteToConsole(_formater?.FormatExecution(item));

    /// <summary>
    /// Updates the detail of the specified log item.
    /// </summary>
    /// <param name="item">The log to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public override IResultItem UpdateDetail(IBdoLog item, IBdoLog log = null)
        => item?.Detail == null
            ? BdoData.NewResultItem(ResourceStatus.None)
            : WriteToConsole(_formater?.FormatDetail(item));

    /// <summary>
    /// Logs the specified log event.
    /// </summary>
    /// <param name="item">The event to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public override IResultItem LogEvent(IBdoLogEvent item, IBdoLog log = null)
        => item == null
            ? BdoData.NewResultItem(ResourceStatus.None)
            : WriteToConsole(_formater?.Format(item));

    /// <summary>
    /// Updates the detail of the specified log event.
    /// </summary>
    /// <param name="item">The event to consider.</param>
    /// <param name="log">The log to consider. May be <see langword="null"/>.</param>
    /// <returns>A result item indicating the status of the operation.</returns>
    public override IResultItem UpdateEventDetail(IBdoLogEvent item, IBdoLog log = null)
        => item?.Detail == null
            ? BdoData.NewResultItem(ResourceStatus.None)
            : WriteToConsole(_formater?.FormatDetail(item));

    private static IResultItem WriteToConsole(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return BdoData.NewResultItem(ResourceStatus.None);
        }

        Console.Write(text);
        return BdoData.NewResultItem(ResourceStatus.Created);
    }
}