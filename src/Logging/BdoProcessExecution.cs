using BindOpen.Data;
using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using System;

namespace BindOpen.Logging;

/// <summary>
/// Represents the execution tracking information for a BindOpen process.
/// </summary>
public class BdoProcessExecution : BdoObject, IBdoProcessExecution
{
    private bool _isDisposed;

    // ------------------------------------------
    // PROPERTIES
    // ------------------------------------------

    #region Properties

    /// <summary>
    /// Gets or sets a custom string representing the business-logic status of the process.
    /// </summary>
    public string CustomStatus { get; set; }

    /// <summary>
    /// Gets the total UTC duration of the execution.
    /// </summary>
    public TimeSpan? Duration
    {
        get
        {
            if (StartDate == null)
            {
                return null;
            }

            var end = EndDate ?? DateTime.UtcNow;
            var duration = end - StartDate.Value;
            return duration < TimeSpan.Zero ? TimeSpan.Zero : duration;
        }
    }

    /// <summary>
    /// Gets or sets the UTC date and time when the process finished.
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Gets or sets the machine name or environment URI where the process is executing.
    /// </summary>
    public string Location { get; set; }

    /// <summary>
    /// Gets or sets the current progress value (e.g., number of items processed).
    /// </summary>
    public float ProgressIndex { get; set; }

    /// <summary>
    /// Gets or sets the maximum progress value (e.g., total items to process).
    /// </summary>
    public float ProgressMax { get; set; }

    /// <summary>
    /// Gets or sets the UTC date and time when the process was last restarted.
    /// </summary>
    public DateTime? RestartDate { get; set; }

    /// <summary>
    /// Gets or sets a numerical representation of the result quality.
    /// </summary>
    public int ResultLevel { get; set; }

    /// <summary>
    /// Gets or sets the UTC date and time when the process began.
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Gets or sets the high-level state of the execution.
    /// </summary>
    public ProcessExecutionState State { get; set; }

    /// <summary>
    /// Gets or sets the detailed status of the execution.
    /// </summary>
    public ProcessExecutionStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the metadata details associated with this execution.
    /// </summary>
    public IBdoMetaSet Detail { get; set; }

    #endregion

    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="BdoProcessExecution"/> class.
    /// </summary>
    public BdoProcessExecution()
    {
    }

    #endregion

    /// <summary>
    /// Returns the unique key of this execution instance.
    /// </summary>
    public string Key() => Identifier;

    // ------------------------------------------
    // IIdentified Implementation
    // ------------------------------------------

    #region IIdentified

    /// <summary>
    /// Gets or sets the unique identifier of this execution.
    /// </summary>
    public string Identifier { get; set; }

    #endregion

    /// <summary>
    /// Creates a deep copy of this execution instance.
    /// </summary>
    /// <returns>A cloned <see cref="BdoProcessExecution"/> instance.</returns>
    public override object Clone()
    {
        var clone = base.Clone().As<BdoProcessExecution>();

        if (clone != null)
        {
            if (!string.IsNullOrEmpty(Identifier))
            {
                clone.Identifier = GlobalHelpers.NewGuid();
            }

            clone.Detail = Detail?.Clone() as IBdoMetaSet;
        }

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