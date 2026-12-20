using BindOpen.Data;
using BindOpen.Data.Helpers;
using BindOpen.Logging.Logs;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BindOpen.Logging.Events;

/// <summary>
/// This class represents a log event.
/// </summary>
public class BdoLogEvent : BdoEvent, IBdoLogEvent
{
    private bool _isDisposed;

    /// <summary>
    /// Instantiates a new instance of the BdoLogEvent class.
    /// </summary>
    public BdoLogEvent() : base()
    {
        Identifier = GlobalHelpers.NewGuid();
    }

    /// <summary>
    /// Gets or sets the result code of this instance.
    /// </summary>
    public string ResultCode { get; set; }

    /// <summary>
    /// Gets or sets the source of this instance.
    /// </summary>
    public string Source { get; set; }

    /// <summary>
    /// Gets or sets the stack traces of this instance.
    /// </summary>
    public IList<IBdoLogEventStackTrace> StackTraces { get; set; }

    /// <summary>
    /// Gets or sets the child log of this instance.
    /// </summary>
    public IBdoCompleteLog Log { get; set; }

    /// <summary>
    /// Gets or sets the parent log of this instance.
    /// </summary>
    [JsonIgnore]
    public IBdoCompleteLog Parent { get; set; }

    /// <summary>
    /// Gets the identifier of the parent log, enabling flat tree reconstruction.
    /// </summary>
    public string ParentId => Parent?.Identifier;

    /// <summary>
    /// Clones this instance.
    /// </summary>
    public override object Clone() => Clone(null);

    /// <summary>
    /// Clones this instance.
    /// </summary>
    /// <param name="parent">The parent log to assign to the cloned instance. May be <see langword="null"/>.</param>
    public IBdoLogEvent Clone(IBdoCompleteLog parent)
    {
        if (base.Clone() is not BdoLogEvent cloned)
        {
            return null;
        }

        cloned.Identifier = Identifier;
        cloned.Parent = parent;
        cloned.Log = Log?.Clone(parent);

        if (StackTraces is not null)
        {
            var clonedTraces = new List<IBdoLogEventStackTrace>(StackTraces.Count);
            for (var i = 0; i < StackTraces.Count; i++)
            {
                if (StackTraces[i]?.Clone() is IBdoLogEventStackTrace clonedTrace)
                {
                    clonedTraces.Add(clonedTrace);
                }
            }

            cloned.StackTraces = clonedTraces;
        }

        return cloned;
    }

    /// <summary>
    /// Releases the managed resources used by this instance, including any nested child log.
    /// </summary>
    protected override void Dispose(bool isDisposing)
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;

        if (isDisposing)
        {
            if (Log is not null && !ReferenceEquals(Log, Parent))
            {
                Log.Dispose();
            }

            Log = null;

            if (StackTraces is not null)
            {
                for (var i = 0; i < StackTraces.Count; i++)
                {
                    StackTraces[i]?.Dispose();
                }

                StackTraces.Clear();
                StackTraces = null;
            }

            Parent = null;
        }

        base.Dispose(isDisposing);
    }
}