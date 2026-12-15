using BindOpen.Data.Meta;
using System.ComponentModel;
using System.Text.Json.Serialization;
using System.Xml.Serialization;
namespace BindOpen.Scoping.Script;

/// <summary>
/// This class represents a script word DTO.
/// </summary>
[XmlType("Scriptword", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "word", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class ScriptwordDto : MetaObjectDto
{
    // ------------------------------------------
    // PROPERTIES
    // ------------------------------------------

    #region Properties

    /// <summary>
    /// The token kind of this instance.
    /// </summary>
    [JsonPropertyName("kind")]
    [XmlAttribute("tokenKind")]
    [DefaultValue(ScriptTokenKinds.None)]
    public ScriptTokenKinds TokenKind { get; set; } = ScriptTokenKinds.None;

    // Tree ----------------------------------

    /// <summary>
    /// The script word child of this instance.
    /// </summary>
    [JsonPropertyName("child")]
    [XmlElement("child")]
    public ScriptwordDto Child { get; set; }

    /// <summary>
    /// The class name of this instance.
    /// </summary>
    [JsonIgnore]
    [XmlIgnore]
    public string ChildWordId { get; set; }

    // Expression

    /// <summary>
    /// The text of this instance.
    /// </summary>
    [JsonPropertyName("text")]
    [XmlText()]
    public string Text { get; set; }

    #endregion

    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the ScriptwordDto class.
    /// </summary>
    public ScriptwordDto()
    {
    }

    #endregion
}
