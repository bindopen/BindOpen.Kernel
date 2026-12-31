using BindOpen.Data.Meta;
using BindOpen.Logging.Events;
using BindOpen.Logging.Execution;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BindOpen.Logging.Logs;

/// <summary>
/// This class represents a log database entity.
/// </summary>
public class LogDb : IBdoDb
{
    // --------------------------------------------------
    // PROPERTIES
    // --------------------------------------------------

    #region Properties

    /// <summary>
    /// The log identifier of this instance.
    /// </summary>
    [Key]
    [Column("LogId")]
    public string Identifier { get; set; }

    /// <summary>
    /// The name of this instance.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// The result code of this instance.
    /// </summary>
    public string ResultCode { get; set; }

    #endregion

    // ------------------------------------------
    // ITDetailedPoco Implementation
    // ------------------------------------------

    #region ITDetailedPoco

    /// <summary>
    /// The parent log of this instance.
    /// </summary>
    [ForeignKey(nameof(ParentId))]
    public LogDb Parent { get; set; }

    /// <summary>
    /// The parent log identifier of this instance.
    /// </summary>
    public string ParentId { get; set; }

    /// <summary>
    /// The title of this instance.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// The description of this instance.
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// The process execution of this instance.
    /// </summary>
    [ForeignKey(nameof(ProcessExecutionId))]
    public ProcessExecutionDb ProcessExecution { get; set; }

    /// <summary>
    /// The process execution identifier of this instance.
    /// </summary>
    public string ProcessExecutionId { get; set; }

    /// <summary>
    /// The detail metadata set of this instance.
    /// </summary>
    [ForeignKey(nameof(DetailId))]
    public MetaSetDb Detail { get; set; }

    /// <summary>
    /// The detail metadata set identifier of this instance.
    /// </summary>
    public string DetailId { get; set; }

    /// <summary>
    /// The task configuration of this instance.
    /// </summary>
    [ForeignKey(nameof(TaskConfigurationId))]
    public ConfigurationDb TaskConfiguration { get; set; }

    /// <summary>
    /// The task configuration identifier of this instance.
    /// </summary>
    public string TaskConfigurationId { get; set; }

    /// <summary>
    /// The events of this instance.
    /// </summary>
    [NotMapped]
    public List<LogEventDb> Events { get; set; }

    #endregion

    // --------------------------------------------------
    // CONSTRUCTORS
    // --------------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the LogDb class.
    /// </summary>
    public LogDb()
    {
    }

    #endregion
}
