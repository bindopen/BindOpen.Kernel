using BindOpen.Data.Objects;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Schema;

/// <summary>
/// This class represents a definition document, extending the <see cref="SchemaSetDto"/> with metadata.
/// </summary>
[XmlType("Definition", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel")]
[XmlRoot("definition", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel", IsNullable = false)]
public class DefinitionDto : SchemaSetDto
{
    // -------------------------------------------------------
    // PROPERTIES
    // -------------------------------------------------------

    #region Properties

    /// <summary>
    /// The creation date of this instance, as a string.
    /// </summary>
    [JsonPropertyName("creationDate")]
    [XmlElement("creationDate")]
    public string CreationDate { get; set; }

    /// <summary>
    /// The last modification date of this instance, as a string.
    /// </summary>
    [JsonPropertyName("lastModificationDate")]
    [XmlElement("lastModificationDate")]
    public string LastModificationDate { get; set; }

    /// <summary>
    /// The localized title of this instance.
    /// </summary>
    [JsonPropertyName("title")]
    [XmlElement("title")]
    public StringDictionaryDto Title { get; set; }

    /// <summary>
    /// The localized description of this instance.
    /// </summary>
    [JsonPropertyName("description")]
    [XmlElement("description")]
    public StringDictionaryDto Description { get; set; }

    /// <summary>
    /// The child definitions of this instance.
    /// </summary>
    [JsonPropertyName("children")]
    [XmlElement("config")]
    public List<DefinitionDto> Children { get; set; }

    /// <summary>
    /// Indicates whether the <see cref="Children"/> property is set.
    /// </summary>
    [JsonIgnore()]
    [XmlIgnore()]
    public bool ChildrenSpecficied => Children?.Count > 0;

    /// <summary>
    /// The identifiers of the items used by this instance.
    /// </summary>
    [JsonPropertyName("usedItemIds")]
    [XmlArray("usedItemIds")]
    [XmlArrayItem("add")]
    public List<string> UsedItemIds { get; set; }

    /// <summary>
    /// Indicates whether the <see cref="UsedItemIds"/> property is set.
    /// </summary>
    [JsonIgnore()]
    [XmlIgnore()]
    public bool UsedItemIdsSpecified => UsedItemIds?.Count > 0;

    /// <summary>
    /// Indicates whether the <see cref="UsedItemIds"/> property should be serialized.
    /// </summary>
    [JsonIgnore()]
    [XmlIgnore()]
    public bool ShouldUsedItemIds => UsedItemIds?.Count > 0;

    #endregion

    // -------------------------------------------------------------
    // CONSTRUCTORS
    // -------------------------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the <see cref="DefinitionDto"/> class.
    /// </summary>
    public DefinitionDto() : base()
    {
    }

    #endregion
}
