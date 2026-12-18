using BindOpen.Data.Meta;
using BindOpen.Scoping.Script;
using System.ComponentModel;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Objects;

/// <summary>
/// Represents a reference DTO.
/// </summary>
[XmlType("Reference", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "reference", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class ReferenceDto() : IBdoDto
{
    /// <summary>
    /// Gets or sets the unique identifier of this instance.
    /// </summary>
    [JsonPropertyName("id")]
    [XmlAttribute("id")]
    public string Identifier { get; set; }

    /// <summary>
    /// Gets or sets the kind of this instance.
    /// </summary>
    [JsonPropertyName("kind")]
    [XmlAttribute("kind")]
    [DefaultValue(BdoReferenceKind.Expression)]
    public BdoReferenceKind Kind { get; set; } = BdoReferenceKind.Expression;

    /// <summary>
    /// Gets or sets the expression of this instance.
    /// </summary>
    [JsonPropertyName("expression")]
    [XmlElement("expression")]
    public ExpressionDto Expression { get; set; }

    /// <summary>
    /// Gets or sets the metadata of this instance.
    /// </summary>
    [JsonPropertyName("meta")]
    [XmlElement("set", Type = typeof(MetaSetDto))]
    [XmlElement("object", Type = typeof(MetaObjectDto))]
    [XmlElement("scalar", Type = typeof(MetaScalarDto))]
    [XmlElement("scriptword", Type = typeof(ScriptwordDto))]
    public MetaDataDto MetaData { get; set; }
}