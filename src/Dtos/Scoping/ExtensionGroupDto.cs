using BindOpen.Data.Objects;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Scoping;

/// <summary>
/// Represents a group of BindOpen extension items DTO.
/// </summary>
[XmlType("ExtensionGroup", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "extension.item.group", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class ExtensionGroupDto() : IBdoDto
{
    /// <summary>
    /// Gets or sets the unique identifier of this instance.
    /// </summary>
    [JsonPropertyName("id")]
    [XmlAttribute("id")]
    public string Identifier { get; set; }

    /// <summary>
    /// Gets or sets the localized description of this instance.
    /// </summary>
    [JsonPropertyName("description")]
    [XmlElement("description")]
    public StringDictionaryDto Description { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the description string dictionary.
    /// </summary>
    [JsonIgnore]
    [XmlIgnore]
    public string DescriptionStringDictionaryId { get; set; }

    /// <summary>
    /// Gets or sets the sub-groups of this instance.
    /// </summary>
    [JsonPropertyName("subGroups")]
    [XmlArray("subGroups")]
    [XmlArrayItem("subGroup")]
    public List<ExtensionGroupDto> SubGroups { get; set; }

    /// <summary>
    /// Gets or sets the parent groups of this instance.
    /// </summary>
    [JsonIgnore]
    [XmlIgnore]
    public List<ExtensionGroupDto> Supers { get; set; }

    /// <summary>
    /// Gets or sets the extension definitions associated with this group.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public List<ExtensionDefinitionDto> Definitions { get; set; }
}