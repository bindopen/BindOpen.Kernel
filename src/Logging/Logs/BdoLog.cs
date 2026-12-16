using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging.Events;
using BindOpen.Logging.Fluent;
using BindOpen.Logging.Loggers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Logging.Logs;

/// <summary>
/// This class represents a log of tasks and events.
/// </summary>
public class BdoLog() : BdoObject(), IBdoCompleteLog
{
    private List<IBdoLogEvent> _events;
    private bool _isDisposed;

    public IList<IBdoLogEvent> _Events => _events;

    // ------------------------------------------
    // IBdoCompleteLog Implementation
    // ------------------------------------------

    public List<IBdoLogger> Loggers { get; set; }

    public int RemoveEvents(
        Predicate<IBdoLogEvent> filter = null,
        bool isRecursive = true)
    {
        if (_events == null || _events.Count == 0)
        {
            return 0;
        }

        var count = _events.RemoveAll(q => filter == null || filter(q));

        if (isRecursive)
        {
            for (var i = 0; i < _events.Count; i++)
            {
                var childLog = _events[i]?.Log;
                if (childLog != null && !ReferenceEquals(childLog, this))
                {
                    count += childLog.RemoveEvents(filter, true);
                }
            }
        }

        return count;
    }

    // ------------------------------------------
    // IParent Implementation
    // ------------------------------------------

    /// <summary>
    /// Parent of this instance.
    /// </summary>
    public IBdoLog Parent { get; set; }

    public IBdoSet<IBdoLog> _Children
    {
        get => BdoData.NewItemSet(this.Children()?.ToArray());
        set
        {
            RemoveEvents(q => q.Log != null, false);

            if (value == null)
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

    public void RemoveChildren(Predicate<IBdoLog> filter = null, bool isRecursive = false)
    {
        if (_events == null || _events.Count == 0)
        {
            return;
        }

        _events.RemoveAll(p => p?.Log != null && (filter == null || filter(p.Log)));

        if (isRecursive)
        {
            for (var i = 0; i < _events.Count; i++)
            {
                var childLog = _events[i]?.Log;
                if (childLog != null && !ReferenceEquals(childLog, this))
                {
                    childLog.RemoveChildren(filter, true);
                }
            }
        }
    }

    // ------------------------------------------
    // IBdoLog Implementation
    // ------------------------------------------

    /// <summary>
    /// Result code of this instance.
    /// </summary>
    public string ResultCode { get; set; }

    /// <summary>
    /// Execution of this instance.
    /// </summary>
    public IBdoProcessExecution Execution { get; set; }

    /// <summary>
    /// Initializes the execution of this instance.
    /// </summary>
    public IBdoProcessExecution InitExecution() => Execution = BdoLogging.NewExecution();

    /// <summary>
    /// Task configuration of this instance.
    /// </summary>
    public IBdoConfiguration TaskConfig { get; set; }

    /// <summary>
    /// Function that filters events.
    /// </summary>
    public Predicate<IBdoLogEvent> EventFilter { get; set; }

    /// <summary>
    /// Gets the event with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier of the event.</param>
    public IBdoLogEvent this[string id] => this.Event(id, false);

    /// <summary>
    /// Gets the event at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the event.</param>
    public IBdoLogEvent this[int index] =>
        _events != null && (uint)index < (uint)_events.Count ? _events[index] : null;

    /// <summary>
    /// Removes checkpoint events when no error, exception, or warning is present.
    /// </summary>
    public void Sanitize()
    {
        if (!this.HasErrorOrExceptionOrWarning())
        {
            RemoveEventsByKinds(true, [BdoEventKinds.Checkpoint]);
        }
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
        var ev = new BdoLogEvent
        {
            Kind = kind,
            Title = title,
            Description = description,
            Date = date,
            ResultCode = resultCode,
            Log = (child ?? BdoLogging.NewLog()) as IBdoCompleteLog
        };

        AddEvent(ev);

        return this;
    }

    public bool HasEvent(bool isRecursive = true, params BdoEventKinds[] kinds)
        => this.HasEvent(isRecursive, kinds.AsSpan());

    public int RemoveEvents(bool isRecursive = true, params BdoEventKinds[] kinds)
        => RemoveEventsByKinds(isRecursive, kinds.AsSpan());

    private int RemoveEventsByKinds(bool isRecursive, ReadOnlySpan<BdoEventKinds> kinds)
    {
        if (_events == null || _events.Count == 0 || kinds.IsEmpty)
        {
            return 0;
        }

        var count = 0;
        for (var i = _events.Count - 1; i >= 0; i--)
        {
            var ev = _events[i];
            if (ev != null && kinds.Contains(ev.Kind))
            {
                _events.RemoveAt(i);
                count++;
            }
            else if (isRecursive && ev?.Log is BdoLog childLog && !ReferenceEquals(childLog, this))
            {
                count += childLog.RemoveEventsByKinds(true, kinds);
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
        if (ev == null || _isDisposed || EventFilter?.Invoke(ev) == false)
        {
            return this;
        }

        // Prevent direct or ancestor self-reference cycles
        if (ev.Log != null && IsAncestorOrSelf(ev.Log))
        {
            throw new InvalidOperationException("Cannot attach a log event referencing an ancestor or self log.");
        }

        ev.Parent = this;
        if (ev.Log != null)
        {
            ev.Log.Parent = this;
        }

        _events ??= [];
        _events.Add(ev);

        if (Loggers != null)
        {
            for (var i = 0; i < Loggers.Count; i++)
            {
                Loggers[i]?.LogEvent(ev);
            }
        }

        return this;
    }

    public Q NewLog<Q>() where Q : IBdoLog, new()
        => BdoLogging.NewLog<Q>(this);

    IBdoLog IBdoLog.NewLog()
        => BdoLogging.NewLog(this);

    public void BuildTree()
    {
        if (_events == null)
        {
            return;
        }

        var visited = new HashSet<IBdoLog>(ReferenceEqualityComparer.Instance) { this };
        BuildTreeCore(visited);
    }

    private void BuildTreeCore(HashSet<IBdoLog> visited)
    {
        if (_events == null)
        {
            return;
        }

        for (var i = 0; i < _events.Count; i++)
        {
            var ev = _events[i];
            if (ev == null)
            {
                continue;
            }

            ev.Parent = this;
            if (ev.Log != null && visited.Add(ev.Log))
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

    private bool IsAncestorOrSelf(IBdoLog candidate)
    {
        var current = (IBdoLog)this;
        var guard = 0;
        while (current != null && guard++ < 1024)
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
    // IReferenced Implementation
    // ------------------------------------------

    /// <summary>
    /// Gets the key identifying this instance.
    /// </summary>
    public string Key() => Name ?? Identifier;

    // ------------------------------------------
    // IIdentifiedPoco Implementation
    // ------------------------------------------

    /// <summary>
    /// Gets or sets the identifier of this instance.
    /// </summary>
    public string Identifier { get; set; }

    // ------------------------------------------
    // INamedPoco Implementation
    // ------------------------------------------

    /// <summary>
    /// Gets or sets the name of this instance.
    /// </summary>
    public string Name { get; set; }

    // ------------------------------------------
    // ITDetailedPoco Implementation
    // ------------------------------------------

    /// <summary>
    /// Gets or sets the detail of this instance.
    /// </summary>
    public IBdoMetaSet Detail { get; set; }

    // ------------------------------------------
    // IDescribed Implementation
    // ------------------------------------------

    /// <summary>
    /// Gets or sets the description of this instance.
    /// </summary>
    public string Description { get; set; }

    // ------------------------------------------
    // IDisplayNamed Implementation
    // ------------------------------------------

    /// <summary>
    /// Gets or sets the title of this instance.
    /// </summary>
    public string Title { get; set; }

    // ------------------------------------------
    // IBdoObject Implementation
    // ------------------------------------------

    /// <summary>
    /// Clones this instance.
    /// </summary>
    /// <returns>Returns a cloned instance.</returns>
    public override object Clone() => Clone(null);

    public IBdoCompleteLog Clone(IBdoCompleteLog parent)
    {
        if (base.Clone() is not BdoLog cloned)
        {
            return null;
        }

        cloned.Parent = parent;
        cloned.TaskConfig = TaskConfig?.Clone<IBdoConfiguration>();
        cloned.Detail = Detail?.Clone<IBdoMetaSet>();
        cloned.Execution = Execution?.Clone<IBdoProcessExecution>();

        if (_events != null)
        {
            var clonedEvents = new List<IBdoLogEvent>(_events.Count);
            for (var i = 0; i < _events.Count; i++)
            {
                var clonedEvent = _events[i]?.Clone(cloned);
                if (clonedEvent != null)
                {
                    clonedEvents.Add(clonedEvent);
                }
            }

            cloned._events = clonedEvents;
        }

        return cloned;
    }

    // ------------------------------------------
    // IDisposable Implementation
    // ------------------------------------------

    /// <summary>
    /// Disposes this instance and all owned events, child logs, metadata, and execution state.
    /// </summary>
    /// <param name="isDisposing">Indicates whether this instance is disposing.</param>
    protected override void Dispose(bool isDisposing)
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;

        if (isDisposing)
        {
            if (_events != null)
            {
                for (var i = 0; i < _events.Count; i++)
                {
                    _events[i]?.Dispose();
                }

                _events.Clear();
                _events = null;
            }

            Execution?.Dispose();
            Execution = null;

            TaskConfig?.Dispose();
            TaskConfig = null;

            Detail?.Dispose();
            Detail = null;

            Loggers?.Clear();
            Loggers = null;

            EventFilter = null;
            Parent = null;
        }

        base.Dispose(isDisposing);
    }
}