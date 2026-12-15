using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BindOpen.Data.Conditions;

/// <summary>
/// This class represents a condition database entity.
/// </summary>
public class ConditionDb : IBdoDb, IIdentified
{
    // ------------------------------------------
    // PROPERTIES
    // ------------------------------------------

    #region Properties

    /// <summary>
    /// The identifier of this instance.
    /// </summary>
    [Key]
    [Column("ConditionId")]
    public string Identifier { get; set; }

    /// <summary>
    /// The kind of this instance.
    /// </summary>
    [Column("ConditionKind")]
    public BdoConditionKind Kind { get; set; }

    /// <summary>
    /// The name of this instance.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// The parent identifier of this instance.
    /// </summary>
    public string ParentId { get; set; }

    // Basic

    /// <summary>
    /// The first argument meta data entity of this instance.
    /// </summary>
    [ForeignKey(nameof(ArgumentMetaData1Id))]
    public MetaDataDb ArgumentMetaData1 { get; set; }

    /// <summary>
    /// The identifier of the first argument meta data entity.
    /// </summary>
    public string ArgumentMetaData1Id { get; set; }

    /// <summary>
    /// The operator of this instance.
    /// </summary>
    public DataOperators Operator { get; set; }

    /// <summary>
    /// The second argument meta data entity of this instance.
    /// </summary>
    [ForeignKey(nameof(ArgumentMetaData2Id))]
    public MetaDataDb ArgumentMetaData2 { get; set; }

    /// <summary>
    /// The identifier of the second argument meta data entity.
    /// </summary>
    public string ArgumentMetaData2Id { get; set; }

    // Composite

    /// <summary>
    /// The composite kind of this instance.
    /// </summary>
    public BdoCompositeConditionKind CompositionKind { get; set; } = BdoCompositeConditionKind.And;

    /// <summary>
    /// The sub-conditions of this instance, for composite conditions.
    /// </summary>
    [ForeignKey(nameof(ParentId))]
    public List<ConditionDb> Conditions { get; set; }

    // Expression

    /// <summary>
    /// The associated expression item entity, for expression conditions.
    /// </summary>
    [ForeignKey(nameof(ExpressionItemId))]
    public ExpressionDb ExpressionItem { get; set; }

    /// <summary>
    /// The identifier of the associated expression item.
    /// </summary>
    public string ExpressionItemId { get; set; }

    #endregion

    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the ConditionDb class.
    /// </summary>
    public ConditionDb() : base()
    {
    }

    #endregion
}