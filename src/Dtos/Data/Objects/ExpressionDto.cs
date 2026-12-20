using BindOpen.Scoping.Script;
using System.ComponentModel;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Objects;

/// <summary>
/// Represents an expression DTO.
/// </summary>
[XmlType("Expression", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "expression", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class ExpressionDto() : IBdoDto
{
    /// <summary>
    /// Gets or sets the unique identifier of this instance.
    /// </summary>
    [JsonPropertyName("id")]
    [XmlAttribute("id")]
    public string Identifier { get; set; }

    /// <summary>
    /// Gets or sets the text of this instance.
    /// </summary>
    [JsonPropertyName("text")]
    [XmlText]
    public string Text { get; set; }

    /// <summary>
    /// Gets or sets the expression kind of this instance.
    /// </summary>
    [JsonPropertyName("kind")]
    [XmlAttribute("kind")]
    [DefaultValue(BdoExpressionKind.Auto)]
    public BdoExpressionKind ExpressionKind { get; set; } = BdoExpressionKind.Auto;

    /// <summary>
    /// Gets or sets the script word of this instance.
    /// </summary>
    [JsonPropertyName("word")]
    [XmlElement("word")]
    public ScriptwordDto Scriptword { get; set; }
}