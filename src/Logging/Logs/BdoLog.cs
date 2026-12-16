using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging.Events;
using BindOpen.Logging.Listeners;
using BindOpen.Logging.Process;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading;

namespace BindOpen.Logging.Logs;

/// <summary>
/// This class represents a thread-safe hierarchical log of tasks and events.
/// </summary>
public class BdoLog() : BdoObject(), IBdoCompleteLog
{
    private readonly Lock _syncRoot = new();
    private List<IBdoLogEvent> _events;
    private List<IBdoLogListener> _listeners;
    private volatile bool _isDisposed;

    /// <summary>
    /// Gets a thread-safe snapshot of the events contained in this log.
    /// </summary>
    public IList<IBdoLogEvent> _Events
    {
        get
        {
            lock (_syncRoot)
            {
                return _events is { Count: > 0 } ? [.. _events] : [];
            }
        }
    }

    // ------------------------------------------
    // Identification & Hierarchy
    // ------------------------------------------

    /// <summary>
    /// Gets or sets the unique identifier of this log node.
    /// </summary>
    public string Identifier { get; set; } = GlobalHelpers.NewGuid();

    /// <summary>
    /// Gets or sets the name of this instance.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the title of this instance.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Gets or sets the description of this instance.
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// Gets the key identifying this instance.
    /// </summary>
    public string Key() => Name ?? Identifier;

    /// <summary>
    /// Gets or sets the parent log of this instance.
    /// </summary>
    [JsonIgnore]
    public IBdoLog Parent { get; set; }

    /// <summary>
    /// Gets the identifier of the parent log, or <see langword="null"/> when this node is the root.
    /// </summary>
    public string ParentId => Parent?.Identifier;

    /// <summary>
    /// Gets the identifier of the root log in the hierarchy.
    /// </summary>
    public string RootId
    {
        get
        {
            var current = (IBdoLog)this;
            var guard = 0;
            while (current.Parent is not null && guard++ < 1024)
            {
                current = current.Parent;
            }

            return current.Identifier;
        }
    }

    // ------------------------------------------
    // Listeners (Upward Propagation)
    // ------------------------------------------

    /// <summary>
    /// Gets or sets the real-time listeners attached directly to this log node.
    /// </summary>
    [JsonIgnore]
    public List<IBdoLogListener> Listeners
    {
        get
        {
            lock (_syncRoot)
            {
                return _listeners is { Count: > 0 } ? [.. _listeners] : null;
            }
        }
        set
        {
            lock (_syncRoot)
            {
                _listeners = value is { Count: > 0 } ? [.. value] : null;
            }
        }
    }

    /// <summary>
    /// Attaches a real-time listener to this log node.
    /// </summary>
    public BdoLog AddListener(IBdoLogListener listener)
    {
        if (listener is null || _isDisposed)
        {
            return this;
        }

        lock (_syncRoot)
        {
            if (_isDisposed)
            {
                return this;
            }

            _listeners ??= [];
            if (!_listeners.Contains(listener))
            {
                _listeners.Add(listener);
            }
        }

        return this;
    }

    /// <summary>
    /// Removes a real-time listener from this log node.
    /// </summary>
    public bool RemoveListener(IBdoLogListener listener)
    {
        if (listener is null)
        {
            return false;
        }

        lock (_syncRoot)
        {
            return _listeners?.Remove(listener) ?? false;
        }
    }

    internal void NotifyEventAdded(IBdoLogEvent ev)
    {
        var current = (IBdoLog)this;
        var depth = 0;

        while (current is not null && depth < 1024)
        {
            if (current is BdoLog bdoLog)
            {
                var snapshot = bdoLog.GetListenersSnapshot();
                if (snapshot is not null)
                {
                    for (var i = 0; i < snapshot.Length; i++)
                    {
                        snapshot[i]?.OnEventAdded(ev, this, depth);
                    }
                }
            }

            current = current.Parent;
            depth++;
        }
    }

    internal void NotifyExecutionUpdated()
    {
        var current = (IBdoLog)this;
        var depth = 0;

        while (current is not null && depth < 1024)
        {
            if (current is BdoLog bdoLog)
            {
                var snapshot = bdoLog.GetListenersSnapshot();
                if (snapshot is not null)
                {
                    for (var i = 0; i < snapshot.Length; i++)
                    {
                        snapshot[i]?.OnExecutionUpdated(this, depth);
                    }
                }
            }

            current = current.Parent;
            depth++;
        }
    }

    internal void NotifyDetailUpdated()
    {
        var current = (IBdoLog)this;
        var depth = 0;

        while (current is not null && depth < 1024)
        {
            if (current is BdoLog bdoLog)
            {
                var snapshot = bdoLog.GetListenersSnapshot();
                if (snapshot is not null)
                {
                    for (var i = 0; i < snapshot.Length; i++)
                    {
                        snapshot[i]?.OnDetailUpdated(this, depth);
                    }
                }
            }

            current = current.Parent;
            depth++;
        }
    }

    private IBdoLogListener[] GetListenersSnapshot()
    {
        lock (_syncRoot)
        {
            return _listeners is { Count: > 0 } ? [.. _listeners] : null;
        }
    }

    // ------------------------------------------
    // IBdoLog Properties & Indexers
    // ------------------------------------------

    /// <summary>
    /// Gets or sets the result code of this instance.
    /// </summary>
    public string ResultCode { get; set; }

    /// <summary>
    /// Gets or sets the execution tracking object of this instance.
    /// </summary>
    public IBdoProcessExecution Execution { get; set; }

    /// <summary>
    /// Initializes and assigns a new execution tracker to this instance.
    /// </summary>
    public IBdoProcessExecution InitExecution()
    {
        lock (_syncRoot)
        {
            return Execution = BdoLogging.NewExecution();
        }
    }

    /// <summary>
    /// Gets or sets the task configuration of this instance.
    /// </summary>
    public IBdoConfiguration TaskConfig { get; set; }

    /// <summary>
    /// Gets or sets the detail metadata of this instance.
    /// </summary>
    public IBdoMetaSet Detail { get; set; }

    /// <summary>
    /// Gets or sets the predicate used to filter incoming events.
    /// </summary>
    [JsonIgnore]
    public Predicate<IBdoLogEvent> EventFilter { get; set; }

    /// <summary>
    /// Gets the event with the specified identifier.
    /// </summary>
    public IBdoLogEvent this[string id] => this.Event(id, false);

    /// <summary>
    /// Gets the event at the specified index.
    /// </summary>
    public IBdoLogEvent this[int index]
    {
        get
        {
            lock (_syncRoot)
            {
                return _events is not null && (uint)index < (uint)_events.Count ? _events[index] : null;
            }
        }
    }

    // ------------------------------------------
    // Children Management
    // ------------------------------------------

    [JsonIgnore]
    public IBdoSet<IBdoLog> _Children
    {
        get => BdoData.NewItemSet(this.Children()?.ToArray());
        set
        {
            RemoveEvents(q => q.Log is not null, false);

            if (value is null)
            {
                return;
            }

            foreach (var log in value)
            {
                AddChild(log);
            }
        }
    }

    public Q InsertChild<Q>(Action<Q> updater) where Q : IBdoLog, new()
    {
        var child = NewLog<Q>();
        updater?.Invoke(child);

        InsertEvent(BdoEventKinds.Any).WithLog(child);

        return child;
    }

    public IBdoLog InsertChild(BdoEventKinds kind = BdoEventKinds.Any, Action<IBdoLogEvent> updater = null)
    {
        var child = NewLog<BdoLog>();
        InsertEvent(kind, updater).WithLog(child);

        return child;
    }

    public IBdoLog InsertChild(
        BdoEventKinds kind,
        string title,
        string description = null,
        DateTime? date = null,
        string resultCode = null)
    {
        var child = NewLog<BdoLog>();
        child.Title = title;
        child.Description = description;

        var ev = new BdoLogEvent
        {
            Kind = kind,
            Title = title,
            Description = description,
            Date = date,
            ResultCode = resultCode,
            Log = child
        };

        AddEvent(ev);

        return child;
    }

    public IBdoLog AddChild(
        IBdoLog child = null,
        BdoEventKinds kind = BdoEventKinds.Any,
        string title = null,
        string description = null,
        DateTime? date = null,
        string resultCode = null)
    {
        var resolvedChild = (child ?? BdoLogging.NewLog()) as IBdoCompleteLog;
        if (resolvedChild is not null)
        {
            resolvedChild.Title ??= title;
            resolvedChild.Description ??= description;
        }

        var ev = new BdoLogEvent
        {
            Kind = kind,
            Title = title,
            Description = description,
            Date = date,
            ResultCode = resultCode,
            Log = resolvedChild
        };

        AddEvent(ev);

        return this;
    }

    public void RemoveChildren(Predicate<IBdoLog> filter = null, bool isRecursive = false)
    {
        IBdoCompleteLog[] childLogs = null;

        lock (_syncRoot)
        {
            if (_events is null || _events.Count == 0)
            {
                return;
            }

            _events.RemoveAll(p => p?.Log is not null && (filter is null || filter(p.Log)));

            if (isRecursive && _events.Count > 0)
            {
                childLogs = ExtractChildLogsUnsafe();
            }
        }

        if (childLogs is not null)
        {
            for (var i = 0; i < childLogs.Length; i++)
            {
                var childLog = childLogs[i];
                if (childLog is not null && !ReferenceEquals(childLog, this))
                {
                    childLog.RemoveChildren(filter, true);
                }
            }
        }
    }

    // ------------------------------------------
    // Events Management
    // ------------------------------------------

    public void Sanitize()
    {
        if (!this.HasErrorOrExceptionOrWarning())
        {
            RemoveEventsByKinds(true, [BdoEventKinds.Checkpoint]);
        }
    }

    public bool HasEvent(bool isRecursive = true, params BdoEventKinds[] kinds)
        => this.HasEvent(isRecursive, kinds.AsSpan());

    public int RemoveEvents(
        Predicate<IBdoLogEvent> filter = null,
        bool isRecursive = true)
    {
        var count = 0;
        IBdoCompleteLog[] childLogs = null;

        lock (_syncRoot)
        {
            if (_events is null || _events.Count == 0)
            {
                return 0;
            }

            count = _events.RemoveAll(q => filter is null || filter(q));

            if (isRecursive && _events.Count > 0)
            {
                childLogs = ExtractChildLogsUnsafe();
            }
        }

        if (childLogs is not null)
        {
            for (var i = 0; i < childLogs.Length; i++)
            {
                var childLog = childLogs[i];
                if (childLog is not null && !ReferenceEquals(childLog, this))
                {
                    count += childLog.RemoveEvents(filter, true);
                }
            }
        }

        return count;
    }

    public int RemoveEvents(bool isRecursive = true, params BdoEventKinds[] kinds)
        => RemoveEventsByKinds(isRecursive, kinds.AsSpan());

    private int RemoveEventsByKinds(bool isRecursive, ReadOnlySpan<BdoEventKinds> kinds)
    {
        if (kinds.IsEmpty)
        {
            return 0;
        }

        var count = 0;
        IBdoCompleteLog[] childLogs = null;

        lock (_syncRoot)
        {
            if (_events is null || _events.Count == 0)
            {
                return 0;
            }

            for (var i = _events.Count - 1; i >= 0; i--)
            {
                var ev = _events[i];
                if (ev is not null && kinds.Contains(ev.Kind))
                {
                    _events.RemoveAt(i);
                    count++;
                }
            }

            if (isRecursive && _events.Count > 0)
            {
                childLogs = ExtractChildLogsUnsafe();
            }
        }

        if (childLogs is not null)
        {
            for (var i = 0; i < childLogs.Length; i++)
            {
                if (childLogs[i] is BdoLog childLog && !ReferenceEquals(childLog, this))
                {
                    count += childLog.RemoveEventsByKinds(true, kinds);
                }
            }
        }

        return count;
    }

    public IBdoLogEvent InsertEvent(
        BdoEventKinds kind = BdoEventKinds.Any,
        Action<IBdoLogEvent> updater = null)
    {
        var ev = new BdoLogEvent { Kind = kind };
        updater?.Invoke(ev);

        AddEvent(ev);

        return ev;
    }

    public IBdoLog AddEvent(
        BdoEventKinds kind,
        string title,
        string description = null,
        DateTime? date = null,
        string resultCode = null)
    {
        var ev = new BdoLogEvent
        {
            Kind = kind,
            Title = title,
            Description = description,
            Date = date,
            ResultCode = resultCode
        };

        return AddEvent(ev);
    }

    public IBdoLog AddEvent(IBdoLogEvent ev)
    {
        if (ev is null || _isDisposed || EventFilter?.Invoke(ev) == false)
        {
            return this;
        }

        lock (_syncRoot)
        {
            if (_isDisposed)
            {
                return this;
            }

            if (ev.Log is not null && IsAncestorOrSelf(ev.Log))
            {
                throw new InvalidOperationException("Cannot attach a log event referencing an ancestor or self log.");
            }

            ev.Parent = this;
            if (ev.Log is not null)
            {
                ev.Log.Parent = this;
            }

            _events ??= [];
            _events.Add(ev);
        }

        // Notify upward outside the lock to prevent deadlocks
        NotifyEventAdded(ev);

        return this;
    }

    public Q NewLog<Q>() where Q : IBdoLog, new()
        => BdoLogging.NewLog<Q>(this);

    IBdoLog IBdoLog.NewLog()
        => BdoLogging.NewLog(this);

    public void BuildTree()
    {
        var visited = new HashSet<IBdoLog>(ReferenceEqualityComparer.Instance) { this };
        BuildTreeCore(visited);
    }

    private void BuildTreeCore(HashSet<IBdoLog> visited)
    {
        IBdoLogEvent[] snapshot;
        lock (_syncRoot)
        {
            if (_events is null || _events.Count == 0)
            {
                return;
            }

            snapshot = [.. _events];
        }

        for (var i = 0; i < snapshot.Length; i++)
        {
            var ev = snapshot[i];
            if (ev is null)
            {
                continue;
            }

            ev.Parent = this;
            if (ev.Log is not null && visited.Add(ev.Log))
            {
                ev.Log.Parent = this;
                if (ev.Log is BdoLog childBdoLog)
                {
                    childBdoLog.BuildTreeCore(visited);
                }
                else
                {
                    ev.Log.BuildTree();
                }
            }
        }
    }

    private IBdoCompleteLog[] ExtractChildLogsUnsafe()
    {
        var count = 0;
        for (var i = 0; i < _events.Count; i++)
        {
            if (_events[i]?.Log is not null)
            {
                count++;
            }
        }

        if (count == 0)
        {
            return null;
        }

        var result = new IBdoCompleteLog[count];
        var index = 0;
        for (var i = 0; i < _events.Count; i++)
        {
            var childLog = _events[i]?.Log;
            if (childLog is not null)
            {
                result[index++] = childLog;
            }
        }

        return result;
    }

    private bool IsAncestorOrSelf(IBdoLog candidate)
    {
        var current = (IBdoLog)this;
        var guard = 0;
        while (current is not null && guard++ < 1024)
        {
            if (ReferenceEquals(current, candidate))
            {
                return true;
            }

            current = current.Parent;
        }

        return false;
    }

    // ------------------------------------------
    // IBdoObject & IDisposable Implementation
    // ------------------------------------------

    public override object Clone() => Clone(null);

    public IBdoCompleteLog Clone(IBdoCompleteLog parent)
    {
        if (base.Clone() is not BdoLog cloned)
        {
            return null;
        }

        cloned.Identifier = Identifier;
        cloned.Parent = parent;
        cloned.TaskConfig = TaskConfig?.Clone<IBdoConfiguration>();
        cloned.Detail = Detail?.Clone<IBdoMetaSet>();
        cloned.Execution = Execution?.Clone<IBdoProcessExecution>();

        IBdoLogEvent[] snapshot;
        lock (_syncRoot)
        {
            snapshot = _events is { Count: > 0 } ? [.. _events] : null;
        }

        if (snapshot is not null)
        {
            var clonedEvents = new List<IBdoLogEvent>(snapshot.Length);
            for (var i = 0; i < snapshot.Length; i++)
            {
                var clonedEvent = snapshot[i]?.Clone(cloned);
                if (clonedEvent is not null)
                {
                    clonedEvents.Add(clonedEvent);
                }
            }

            cloned._events = clonedEvents;
        }

        return cloned;
    }

    protected override void Dispose(bool isDisposing)
    {
        if (_isDisposed)
        {
            return;
        }

        IBdoLogEvent[] eventsToDispose = null;

        lock (_syncRoot)
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;

            if (isDisposing)
            {
                if (_events is { Count: > 0 })
                {
                    eventsToDispose = [.. _events];
                    _events.Clear();
                }

                _events = null;
                _listeners?.Clear();
                _listeners = null;
            }
        }

        if (isDisposing)
        {
            if (eventsToDispose is not null)
            {
                for (var i = 0; i < eventsToDispose.Length; i++)
                {
                    eventsToDispose[i]?.Dispose();
                }
            }

            Execution?.Dispose();
            Execution = null;

            TaskConfig?.Dispose();
            TaskConfig = null;

            Detail?.Dispose();
            Detail = null;

            EventFilter = null;
            Parent = null;
        }

        base.Dispose(isDisposing);
    }
}