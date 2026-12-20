using BindOpen.Data.Meta;
using System.ComponentModel;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Scoping.Script;

/// <summary>
/// Represents a script word DTO.
/// </summary>
[XmlType("Scriptword", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "word", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class ScriptwordDto() : MetaObjectDto()
{
    /// <summary>
    /// Gets or sets the token kind of this instance.
    /// </summary>
    [JsonPropertyName("kind")]
    [XmlAttribute("tokenKind")]
    [DefaultValue(ScriptTokenKinds.None)]
    public ScriptTokenKinds TokenKind { get; set; } = ScriptTokenKinds.None;

    /// <summary>
    /// Gets or sets the child script word of this instance.
    /// </summary>
    [JsonPropertyName("child")]
    [XmlElement("child")]
    public ScriptwordDto Child { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the child script word.
    /// </summary>
    [JsonIgnore]
    [XmlIgnore]
    public string ChildWordId { get; set; }

    /// <summary>
    /// Gets or sets the text of this instance.
    /// </summary>
    [JsonPropertyName("text")]
    [XmlText]
    public string Text { get; set; }
}