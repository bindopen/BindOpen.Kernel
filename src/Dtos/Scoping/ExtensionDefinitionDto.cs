using BindOpen.Data.Schema;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Scoping;

/// <summary>
/// Represents the base definition DTO of a BindOpen extension item.
/// </summary>
[XmlType("ExtensionDefinition", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
public abstract class ExtensionDefinitionDto() : DefinitionDto()
{
    /// <summary>
    /// Gets or sets the index of this instance.
    /// </summary>
    [JsonPropertyName("index")]
    [XmlAttribute("index")]
    [DefaultValue(-1)]
    public int Index { get; set; } = -1;

    /// <summary>
    /// Gets or sets the URI of the image representing this instance.
    /// </summary>
    [JsonPropertyName("imageUri")]
    [XmlElement("imageUri")]
    public string ImageUri { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this instance is editable.
    /// </summary>
    [JsonPropertyName("isEditable")]
    [XmlElement("isEditable")]
    [DefaultValue(true)]
    public bool IsEditable { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether this instance is indexed.
    /// </summary>
    [JsonPropertyName("isIndexed")]
    [XmlElement("isIndexed")]
    [DefaultValue(true)]
    public bool IsIndexed { get; set; } = true;

    /// <summary>
    /// Gets or sets the groups of this instance.
    /// </summary>
    [NotMapped]
    [JsonPropertyName("groups")]
    [XmlArray("groups")]
    [XmlArrayItem("group")]
    public List<ExtensionGroupDto> Groups { get; set; }
}