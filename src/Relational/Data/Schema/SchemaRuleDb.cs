using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging.Events;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BindOpen.Data.Schema;

/// <summary>
/// This class represents a schema rule database entity.
/// </summary>
public class SchemaRuleDb
{
    // --------------------------------------------------
    // PROPERTIES
    // --------------------------------------------------

    #region Properties

    /// <summary>
    /// Identifier of this instance.
    /// </summary>
    [Key]
    [Column("SchemaRuleId")]
    public string Identifier { get; set; }

    /// <summary>
    /// ID of the related schema.
    /// </summary>
    public string SchemaId { get; set; }

    /// <summary>
    /// The kind of this instance.
    /// </summary>
    public BdoSchemaRuleKinds Kind { get; set; }

    /// <summary>
    /// The group identifier of this instance.
    /// </summary>
    public string GroupId { get; set; }

    /// <summary>
    /// Values of this instance.
    /// </summary>
    [ForeignKey(nameof(ValueMetaDataId))]
    public MetaDataDb Value { get; set; }

    /// <summary>
    /// The identifier of the value metadata database entity.
    /// </summary>
    public string ValueMetaDataId { get; set; }

    /// <summary>
    /// The reference of this instance.
    /// </summary>
    [ForeignKey(nameof(ReferenceId))]
    public ReferenceDb Reference { get; set; }

    /// <summary>
    /// The identifier of the reference database entity.
    /// </summary>
    public string ReferenceId { get; set; }

    /// <summary>
    /// The condition of this instance.
    /// </summary>
    [ForeignKey(nameof(ConditionId))]
    public ConditionDb Condition { get; set; }

    /// <summary>
    /// The identifier of the condition database entity.
    /// </summary>
    public string ConditionId { get; set; }

    /// <summary>
    /// The result code of this instance.
    /// </summary>
    public string ResultCode { get; set; }

    /// <summary>
    /// The event level of the rule result.
    /// </summary>
    public BdoEventKinds ResultEventLevel { get; set; }

    /// <summary>
    /// The title of the rule result.
    /// </summary>
    public string ResultTitle { get; set; }

    /// <summary>
    /// The description of the rule result.
    /// </summary>
    public string ResultDescription { get; set; }

    #endregion

    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of SchemaRuleDb class.
    /// </summary>
    public SchemaRuleDb()
    {
    }

    #endregion
}
