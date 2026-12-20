using BindOpen.Logging.Process;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BindOpen.Logging.Execution;

/// <summary>
/// This class represents a process execution database entity.
/// </summary>
public class ProcessExecutionDb : IBdoDb
{
    // --------------------------------------------------
    // PROPERTIES
    // --------------------------------------------------

    #region Properties

    /// <summary>
    /// The process execution identifier of this instance.
    /// </summary>
    [Key]
    [Column("ProcessExecutionId")]
    public string Identifier { get; set; }

    /// <summary>
    /// The custom status of this instance.
    /// </summary>
    public string CustomStatus { get; set; }

    /// <summary>
    /// The end date of this instance.
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// The location of this instance.
    /// </summary>
    public string Location { get; set; }

    /// <summary>
    /// The current progress of this instance.
    /// </summary>
    public float ProgressIndex { get; set; }

    /// <summary>
    /// The maximum progress of this instance.
    /// </summary>
    public float ProgressMax { get; set; }

    /// <summary>
    /// The restart date of this instance.
    /// </summary>
    public DateTime? RestartDate { get; set; }

    /// <summary>
    /// The result level of this instance.
    /// </summary>
    public int ResultLevel { get; set; }

    /// <summary>
    /// The start date of this instance.
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// The state of this instance.
    /// </summary>
    public BdoProcessExecutionState State { get; set; }

    /// <summary>
    /// The status of this instance.
    /// </summary>
    public BdoProcessExecutionStatus Status { get; set; }

    #endregion

    // --------------------------------------------------
    // CONSTRUCTORS
    // --------------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the ProcessExecutionDb class.
    /// </summary>
    public ProcessExecutionDb()
    {
    }

    #endregion
}
