using BindOpen.Data;
using BindOpen.Logging.Events;
using BindOpen.Logging.Listeners;
using BindOpen.Logging.Process;
using System;
using System.Collections.Generic;

namespace BindOpen.Logging.Logs;

/// <summary>
/// This interface defines a complete log with event management, execution tracking, and logger integration.
/// </summary>
public interface IBdoCompleteLog : IBdoLog, IChildClonable<IBdoCompleteLog, IBdoCompleteLog>
{
    /// <summary>
    /// 
    /// </summary>
    List<IBdoLogListener> Listeners { get; set; }

    /// <summary>
    /// Gets or sets the predicate used to filter incoming log events.
    /// </summary>
    Predicate<IBdoLogEvent> EventFilter { get; set; }

    /// <summary>
    /// Gets the raw list of events contained in this log.
    /// </summary>
    IList<IBdoLogEvent> _Events { get; }

    // Indexers ---------------------

    /// <summary>
    /// Gets the event at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the event.</param>
    /// <returns>The log event at the specified index.</returns>
    IBdoLogEvent this[int index] { get; }

    /// <summary>
    /// Gets the event with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier of the event.</param>
    /// <returns>The matching log event, or <see langword="null"/> if not found.</returns>
    IBdoLogEvent this[string id] { get; }

    // Events -----------------------

    /// <summary>
    /// Adds an existing event to this log.
    /// </summary>
    /// <param name="ev">The event to add.</param>
    /// <returns>The current log instance.</returns>
    IBdoLog AddEvent(IBdoLogEvent ev);

    /// <summary>
    /// Creates, configures, and inserts a new event into this log.
    /// </summary>
    /// <param name="kind">The kind of the event.</param>
    /// <param name="updater">Optional action to configure the event before insertion.</param>
    /// <returns>The inserted log event.</returns>
    IBdoLogEvent InsertEvent(
        BdoEventKinds kind = BdoEventKinds.Any,
        Action<IBdoLogEvent> updater = null);

    /// <summary>
    /// Removes events matching the specified filter from this log.
    /// </summary>
    /// <param name="filter">Optional predicate selecting the events to remove. When <see langword="null"/>, all events are removed.</param>
    /// <param name="isRecursive">Indicates whether the removal applies recursively to child logs.</param>
    /// <returns>The number of removed events.</returns>
    int RemoveEvents(
        Predicate<IBdoLogEvent> filter = null,
        bool isRecursive = true);

    // Hierarchy & Execution --------

    /// <summary>
    /// Inserts a new child log wrapped in an event of the specified kind.
    /// </summary>
    /// <param name="kind">The kind of the wrapper event.</param>
    /// <param name="updater">Optional action to configure the wrapper event.</param>
    /// <returns>The newly created child log.</returns>
    IBdoLog InsertChild(
        BdoEventKinds kind = BdoEventKinds.Any,
        Action<IBdoLogEvent> updater = null);

    /// <summary>
    /// Creates a new child log of the specified type attached to this log.
    /// </summary>
    /// <typeparam name="Q">The concrete type of log to instantiate.</typeparam>
    /// <returns>The newly created log instance.</returns>
    Q NewLog<Q>() where Q : IBdoLog, new();

    /// <summary>
    /// Rebuilds parent references across the entire hierarchy of events and child logs.
    /// </summary>
    void BuildTree();

    /// <summary>
    /// Initializes and assigns a new execution tracker to this log.
    /// </summary>
    /// <returns>The initialized process execution instance.</returns>
    IBdoProcessExecution InitExecution();
}