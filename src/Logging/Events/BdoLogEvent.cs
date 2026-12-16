using BindOpen.Logging.Logs;
using System;
using System.Collections.Generic;

namespace BindOpen.Logging.Events;

/// <summary>
/// This class represents a log event.
/// </summary>
public class BdoLogEvent() : BdoEvent(), IBdoLogEvent
{
    private bool _isDisposed;

    // ------------------------------------------
    // IBdoLogEvent Implementation
    // ------------------------------------------

    /// <summary>
    /// Result code of this instance.
    /// </summary>
    public string ResultCode { get; set; }

    /// <summary>
    /// Source of this instance.
    /// </summary>
    public string Source { get; set; }

    /// <summary>
    /// Stack traces of this instance.
    /// </summary>
    public IList<IBdoLogEventStackTrace> StackTraces { get; set; }

    /// <summary>
    /// The log of this instance.
    /// </summary>
    public IBdoCompleteLog Log { get; set; }

    /// <summary>
    /// Parent of this instance.
    /// </summary>
    public IBdoCompleteLog Parent { get; set; }

    // ------------------------------------------
    // IBdoChildClonable Implementation
    // ------------------------------------------

    /// <summary>
    /// Clones this instance.
    /// </summary>
    /// <returns>Returns a cloned instance.</returns>
    public override object Clone() => Clone(null);

    /// <summary>
    /// Clones this instance.
    /// </summary>
    /// <param name="parent">The parent log to assign to the cloned instance. May be <see langword="null"/>.</param>
    /// <returns>The cloned <see cref="IBdoLogEvent"/> instance.</returns>
    public IBdoLogEvent Clone(IBdoCompleteLog parent)
    {
        if (base.Clone() is not BdoLogEvent cloned)
        {
            return null;
        }

        cloned.Parent = parent;

        if (Log != null)
        {
            cloned.Log = Log.Clone(parent) as IBdoCompleteLog;
        }

        if (StackTraces != null)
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

    // ------------------------------------------
    // IDisposable Implementation
    // ------------------------------------------

    /// <summary>
    /// Releases the managed resources used by this instance, including any nested child log.
    /// </summary>
    /// <param name="isDisposing"><see langword="true"/> when called from <see cref="IDisposable.Dispose"/>.</param>
    protected override void Dispose(bool isDisposing)
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;

        if (isDisposing)
        {
            if (Log != null && !ReferenceEquals(Log, Parent))
            {
                Log.Dispose();
            }
            Log = null;

            if (StackTraces != null)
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