using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Conditions;

/// <summary>
/// Represents the base class for condition DTOs:
/// <see cref="BasicConditionDto"/>, <see cref="CompositeConditionDto"/>, and <see cref="ExpressionConditionDto"/>.
/// </summary>
[XmlType("Condition", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "condition", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
[XmlInclude(typeof(BasicConditionDto))]
[XmlInclude(typeof(CompositeConditionDto))]
[XmlInclude(typeof(ExpressionConditionDto))]
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(BasicConditionDto), "Condition")]
[JsonDerivedType(typeof(CompositeConditionDto), "Composite")]
[JsonDerivedType(typeof(ExpressionConditionDto), "Reference")]
public abstract class ConditionDto() : IBdoDto, IIdentified
{
    /// <summary>
    /// Gets or sets the unique identifier of this instance.
    /// </summary>
    [JsonPropertyName("id")]
    [XmlAttribute("id")]
    public string Identifier { get; set; }

    /// <summary>
    /// Gets or sets the name of this instance, unique within the scope of its parent.
    /// </summary>
    [JsonPropertyName("name")]
    [XmlAttribute("name")]
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the parent condition if nested; otherwise, <see langword="null"/>.
    /// </summary>
    [JsonPropertyName("parentId")]
    [XmlAttribute("parentId")]
    public string ParentId { get; set; }
}