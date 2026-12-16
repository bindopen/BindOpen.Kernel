using BindOpen.Data;
using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging.Process;
using System;
using System.Linq;

namespace BindOpen.Logging;

/// <summary>
/// Represents the execution tracking information for a BindOpen process.
/// </summary>
public class BdoProcessExecution() : BdoObject(), IBdoProcessExecution
{
    private BdoProcessExecutionStatus _status = BdoProcessExecutionStatus.None;
    private BdoProcessExecutionState _state = BdoProcessExecutionState.None;
    private bool _isDisposed;

    // ------------------------------------------
    // Identification & Detail
    // ------------------------------------------

    /// <summary>
    /// Gets or sets the unique identifier of this execution.
    /// </summary>
    public string Identifier { get; set; }

    /// <summary>
    /// Gets or sets the metadata details associated with this execution.
    /// </summary>
    public IBdoMetaSet Detail { get; set; }

    /// <summary>
    /// Gets or sets the machine name or environment URI where the process is executing.
    /// </summary>
    public string Location { get; set; }

    /// <summary>
    /// Returns the unique key of this execution instance.
    /// </summary>
    public string Key() => Identifier;

    // ------------------------------------------
    // Progression
    // ------------------------------------------

    /// <summary>
    /// Gets or sets the current progress value (e.g., number of items processed).
    /// </summary>
    public float ProgressIndex { get; set; }

    /// <summary>
    /// Gets or sets the maximum progress value (e.g., total items to process).
    /// </summary>
    public float ProgressMax { get; set; }

    // ------------------------------------------
    // States & Status
    // ------------------------------------------

    /// <summary>
    /// Gets or sets the detailed status of the execution.
    /// </summary>
    public BdoProcessExecutionStatus Status
    {
        get => _status;
        set
        {
            if (_status == value)
            {
                return;
            }

            _status = value;
            var targetState = _status.ToState();
            if (_state != targetState)
            {
                _state = targetState;
            }
        }
    }

    /// <summary>
    /// Gets or sets the high-level state of the execution.
    /// </summary>
    public BdoProcessExecutionState State
    {
        get => _state;
        set
        {
            if (_state == value)
            {
                return;
            }

            _state = value;
            if (!_state.ToStatuses().Contains(_status))
            {
                _status = _state.ToDefaultStatus();
            }
        }
    }

    /// <summary>
    /// Gets or sets a custom string representing the business-logic status of the process.
    /// </summary>
    public string CustomStatus { get; set; }

    // ------------------------------------------
    // Time
    // ------------------------------------------

    /// <summary>
    /// Gets or sets the UTC date and time when the process began.
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Gets or sets the UTC date and time when the process was last restarted.
    /// </summary>
    public DateTime? RestartDate { get; set; }

    /// <summary>
    /// Gets or sets the UTC date and time when the process finished.
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Gets the total UTC duration of the execution.
    /// </summary>
    public TimeSpan? Duration
    {
        get
        {
            if (!StartDate.HasValue)
            {
                return null;
            }

            var end = EndDate ?? DateTime.UtcNow;
            var duration = end - StartDate.Value;
            return duration < TimeSpan.Zero ? TimeSpan.Zero : duration;
        }
    }

    // ------------------------------------------
    // Result
    // ------------------------------------------

    /// <summary>
    /// Gets or sets a numerical representation of the result quality.
    /// </summary>
    public int ResultLevel { get; set; }

    // ------------------------------------------
    // IBdoObject & IDisposable Implementation
    // ------------------------------------------

    /// <summary>
    /// Creates a deep copy of this execution instance.
    /// </summary>
    /// <returns>A cloned <see cref="BdoProcessExecution"/> instance.</returns>
    public override object Clone()
    {
        if (base.Clone() is not BdoProcessExecution clone)
        {
            return null;
        }

        if (!string.IsNullOrEmpty(Identifier))
        {
            clone.Identifier = GlobalHelpers.NewGuid();
        }

        clone.Detail = Detail?.Clone() as IBdoMetaSet;

        return clone;
    }

    /// <summary>
    /// Releases the managed resources used by this instance.
    /// </summary>
    /// <param name="isDisposing"><see langword="true"/> when called from <see cref="IDisposable.Dispose"/>.</param>
    protected override void Dispose(bool isDisposing)
    {
        if (_isDisposed)
        {
            return;
        }

        if (isDisposing)
        {
            Detail?.Dispose();
            Detail = null;
        }

        _isDisposed = true;
        base.Dispose(isDisposing);
    }
}