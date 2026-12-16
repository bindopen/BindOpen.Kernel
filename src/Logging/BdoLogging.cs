using BindOpen.Data.Conditions;
using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Logging.Events;
using BindOpen.Logging.Loggers;
using BindOpen.Logging.Logs;
using BindOpen.Scoping;
using Microsoft.Extensions.Logging;
using System;

namespace BindOpen.Logging;

/// <summary>
/// This static class provides factory methods for logs, events, loggers, and process executions.
/// </summary>
public static class BdoLogging
{
    // Log --------------------------

    /// <summary>
    /// Creates a new instance of the <see cref="BdoLog"/> class.
    /// </summary>
    /// <returns>The created <see cref="BdoLog"/> instance.</returns>
    public static BdoLog NewLog()
        => new();

    /// <summary>
    /// Creates a new instance of the <see cref="BdoLog"/> class with the specified event filter.
    /// </summary>
    /// <param name="eventFilter">The predicate that filters events.</param>
    /// <returns>The created <see cref="BdoLog"/> instance.</returns>
    public static BdoLog NewLog(Predicate<IBdoLogEvent> eventFilter)
        => new BdoLog().WithEventFilter(eventFilter);

    /// <summary>
    /// Creates a new instance of the <see cref="BdoLog"/> class with the specified task configuration and event filter.
    /// </summary>
    /// <param name="task">The task configuration to assign.</param>
    /// <param name="eventFilter">Optional predicate that filters events.</param>
    /// <returns>The created <see cref="BdoLog"/> instance.</returns>
    public static BdoLog NewLog(
        IBdoConfiguration task,
        Predicate<IBdoLogEvent> eventFilter = null)
        => new BdoLog()
            .WithEventFilter(eventFilter)
            .WithTask(task);

    /// <summary>
    /// Creates a new instance of the <see cref="BdoLog"/> class with the specified parent, task configuration, and event filter.
    /// </summary>
    /// <param name="parent">The parent log to assign.</param>
    /// <param name="task">Optional task configuration to assign.</param>
    /// <param name="eventFilter">Optional predicate that filters events.</param>
    /// <returns>The created <see cref="BdoLog"/> instance.</returns>
    public static BdoLog NewLog(
        IBdoCompleteLog parent,
        IBdoConfiguration task = null,
        Predicate<IBdoLogEvent> eventFilter = null)
        => new BdoLog()
            .WithEventFilter(eventFilter)
            .WithTask(task)
            .WithParent(parent);

    /// <summary>
    /// Creates a new instance of the specified log type.
    /// </summary>
    /// <typeparam name="T">The type of log to instantiate.</typeparam>
    /// <returns>The created log instance.</returns>
    public static T NewLog<T>()
        where T : IBdoLog, new()
        => new();

    /// <summary>
    /// Creates a new instance of the specified log type with the given event filter.
    /// </summary>
    /// <typeparam name="T">The type of log to instantiate.</typeparam>
    /// <param name="eventFilter">The predicate that filters events.</param>
    /// <returns>The created log instance.</returns>
    public static T NewLog<T>(Predicate<IBdoLogEvent> eventFilter)
        where T : IBdoLog, new()
        => new T().WithEventFilter(eventFilter);

    /// <summary>
    /// Creates a new instance of the specified log type with the given task configuration and event filter.
    /// </summary>
    /// <typeparam name="T">The type of log to instantiate.</typeparam>
    /// <param name="task">The task configuration to assign.</param>
    /// <param name="eventFilter">Optional predicate that filters events.</param>
    /// <returns>The created log instance.</returns>
    public static T NewLog<T>(
        IBdoConfiguration task,
        Predicate<IBdoLogEvent> eventFilter = null)
        where T : IBdoLog, new()
        => new T()
            .WithEventFilter(eventFilter)
            .WithTask(task);

    /// <summary>
    /// Creates a new instance of the specified log type with the given parent, task configuration, and event filter.
    /// </summary>
    /// <typeparam name="T">The type of log to instantiate.</typeparam>
    /// <param name="parent">The parent log to assign.</param>
    /// <param name="task">Optional task configuration to assign.</param>
    /// <param name="eventFilter">Optional predicate that filters events.</param>
    /// <returns>The created log instance.</returns>
    public static T NewLog<T>(
        IBdoCompleteLog parent,
        IBdoConfiguration task = null,
        Predicate<IBdoLogEvent> eventFilter = null)
        where T : IBdoLog, new()
        => new T()
            .WithEventFilter(eventFilter)
            .WithTask(task)
            .WithParent(parent);

    // Events -----------------------

    /// <summary>
    /// Instantiates a new <see cref="BdoEvent"/> of the specified kind.
    /// </summary>
    /// <param name="kind">The kind of the event.</param>
    /// <param name="updater">Optional action used to configure the event.</param>
    /// <returns>The created <see cref="BdoEvent"/> instance.</returns>
    public static BdoEvent NewEvent(
        BdoEventKinds kind,
        Action<BdoEvent> updater = null)
        => NewEvent<BdoEvent>(kind, updater);

    /// <summary>
    /// Instantiates a new <see cref="BdoLogEvent"/> of the specified kind.
    /// </summary>
    /// <param name="kind">The kind of the log event.</param>
    /// <param name="updater">Optional action used to configure the log event.</param>
    /// <returns>The created <see cref="BdoLogEvent"/> instance.</returns>
    public static BdoLogEvent NewLogEvent(
        BdoEventKinds kind,
        Action<BdoLogEvent> updater = null)
        => NewEvent<BdoLogEvent>(kind, updater);

    /// <summary>
    /// Instantiates a new <see cref="BdoConditionalEvent"/> with the specified condition and kind.
    /// </summary>
    /// <param name="condition">The condition associated with the event.</param>
    /// <param name="kind">The kind of the event.</param>
    /// <param name="updater">Optional action used to configure the conditional event.</param>
    /// <returns>The created <see cref="BdoConditionalEvent"/> instance.</returns>
    public static BdoConditionalEvent NewConditionalEvent(
        IBdoCondition condition,
        BdoEventKinds kind,
        Action<BdoConditionalEvent> updater = null)
        => NewEvent<BdoConditionalEvent>(kind, updater)
            .WithCondition(condition);

    /// <summary>
    /// Instantiates a new event of the specified type and kind.
    /// </summary>
    /// <typeparam name="T">The type of event to instantiate.</typeparam>
    /// <param name="kind">The kind of the event.</param>
    /// <param name="updater">Optional action used to configure the event.</param>
    /// <returns>The created event instance.</returns>
    public static T NewEvent<T>(
        BdoEventKinds kind,
        Action<T> updater = null)
        where T : class, IBdoEvent, new()
    {
        var ev = new T { Kind = kind };
        updater?.Invoke(ev);
        return ev;
    }

    // Logger -----------------------

    /// <summary>
    /// Creates a new instance of the specified logger type.
    /// </summary>
    /// <typeparam name="T">The type of logger to instantiate.</typeparam>
    /// <returns>The created logger instance.</returns>
    public static T NewLogger<T>()
        where T : IBdoLogger, new()
        => new();

    /// <summary>
    /// Creates a new external logger wrapping the specified native <see cref="ILogger"/> with the given formater type.
    /// </summary>
    /// <typeparam name="T">The type of logger formater to use.</typeparam>
    /// <param name="logger">The native logger to wrap.</param>
    /// <returns>The created external logger instance.</returns>
    public static BdoLogger<T> NewLogger<T>(ILogger logger)
        where T : IBdoLoggerFormater, new()
    {
        var bdoLogger = new BdoExternalLogger<T>();
        bdoLogger.SetExternal(logger);
        return bdoLogger;
    }

    /// <summary>
    /// Creates a new external logger wrapping the specified native <see cref="ILogger"/> with the default snap formater.
    /// </summary>
    /// <param name="logger">The native logger to wrap.</param>
    /// <returns>The created external logger instance.</returns>
    public static BdoLogger<BdoSnapLoggerFormater> NewLogger(ILogger logger)
    {
        var bdoLogger = new BdoExternalLogger<BdoSnapLoggerFormater>();
        bdoLogger.SetExternal(logger);
        return bdoLogger;
    }

    /// <summary>
    /// Creates a new external logger from the specified <see cref="ILoggerFactory"/> using the default snap formater.
    /// </summary>
    /// <param name="factory">The logger factory used to create the underlying logger.</param>
    /// <returns>The created external logger instance.</returns>
    public static BdoLogger<BdoSnapLoggerFormater> NewLogger(ILoggerFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);

        var logger = factory.CreateLogger<IBdoScope>();
        return NewLogger(logger);
    }

    // Execution --------------------

    /// <summary>
    /// Creates a new <see cref="BdoProcessExecution"/> instance.
    /// </summary>
    /// <returns>The created process execution instance.</returns>
    public static BdoProcessExecution NewExecution()
        => new();
}