using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Conditions;

/// <summary>
/// This class represents a condition DTO.
/// This is the base class of the condition hierarchy:
/// <see cref="BasicConditionDto"/>, <see cref="CompositeConditionDto"/> and <see cref="ExpressionConditionDto"/>.
/// </summary>
[XmlType("Condition", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "condition", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel", IsNullable = false)]
[XmlInclude(typeof(BasicConditionDto))]
[XmlInclude(typeof(CompositeConditionDto))]
[XmlInclude(typeof(ExpressionConditionDto))]
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(BasicConditionDto), "Condition")]
[JsonDerivedType(typeof(CompositeConditionDto), "Composite")]
[JsonDerivedType(typeof(ExpressionConditionDto), "Reference")]
public abstract class ConditionDto : IBdoDto, IIdentified
{
    // ------------------------------------------
    // PROPERTIES
    // ------------------------------------------

    #region Properties

    /// <summary>
    /// The identifier of this instance.
    /// </summary>
    [JsonPropertyName("id")]
    [XmlAttribute("id")]
    public string Identifier { get; set; }

    /// <summary>
    /// The name of this instance, unique within the scope of its parent.
    /// </summary>
    [JsonPropertyName("name")]
    [XmlAttribute("name")]
    public string Name { get; set; }

    /// <summary>
    /// The identifier of the parent condition, if this condition is nested, otherwise null.
    /// </summary>
    [JsonPropertyName("parentId")]
    [XmlAttribute("parentId")]
    public string ParentId { get; set; }

    #endregion

    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the <see cref="ConditionDto"/> class.
    /// </summary>
    protected ConditionDto() : base()
    {
    }

    #endregion
}