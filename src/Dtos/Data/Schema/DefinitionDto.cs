using BindOpen.Data.Objects;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Schema;

/// <summary>
/// Represents a definition document DTO, extending <see cref="SchemaSetDto"/> with metadata.
/// </summary>
[XmlType("Definition", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot("definition", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class DefinitionDto() : SchemaSetDto()
{
    /// <summary>
    /// Gets or sets the creation date of this instance, as a string.
    /// </summary>
    [JsonPropertyName("creationDate")]
    [XmlElement("creationDate")]
    public string CreationDate { get; set; }

    /// <summary>
    /// Gets or sets the last modification date of this instance, as a string.
    /// </summary>
    [JsonPropertyName("lastModificationDate")]
    [XmlElement("lastModificationDate")]
    public string LastModificationDate { get; set; }

    /// <summary>
    /// Gets or sets the localized title of this instance.
    /// </summary>
    [JsonPropertyName("title")]
    [XmlElement("title")]
    public StringDictionaryDto Title { get; set; }

    /// <summary>
    /// Gets or sets the localized description of this instance.
    /// </summary>
    [JsonPropertyName("description")]
    [XmlElement("description")]
    public StringDictionaryDto Description { get; set; }

    /// <summary>
    /// Gets or sets the child definitions of this instance.
    /// </summary>
    [JsonPropertyName("children")]
    [XmlElement("config")]
    public List<DefinitionDto> Children { get; set; }

    /// <summary>
    /// Gets a value indicating whether <see cref="Children"/> should be serialized in XML.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool ChildrenSpecified => Children?.Count > 0;

    /// <summary>
    /// Gets or sets the identifiers of the items used by this instance.
    /// </summary>
    [JsonPropertyName("usedItemIds")]
    [XmlArray("usedItemIds")]
    [XmlArrayItem("add")]
    public List<string> UsedItemIds { get; set; }

    /// <summary>
    /// Gets a value indicating whether <see cref="UsedItemIds"/> should be serialized in XML.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool UsedItemIdsSpecified => UsedItemIds?.Count > 0;
}