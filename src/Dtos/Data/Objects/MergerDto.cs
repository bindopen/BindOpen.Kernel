using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Objects;

/// <summary>
/// Represents a merger DTO.
/// </summary>
[XmlType("Merger", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "merger", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class MergerDto() : IBdoDto
{
    /// <summary>
    /// Gets or sets the unique identifier of this instance.
    /// </summary>
    [JsonPropertyName("id")]
    [XmlAttribute("id")]
    public string Identifier { get; set; }

    /// <summary>
    /// Gets or sets the added values of this instance.
    /// </summary>
    /// <remarks>If empty, all values are added.</remarks>
    [JsonPropertyName("add")]
    [XmlElement("add")]
    public List<string> AddedValues { get; set; }

    /// <summary>
    /// Gets or sets the removed values of this instance.
    /// </summary>
    /// <remarks>If empty, no value is removed.</remarks>
    [JsonPropertyName("remove")]
    [XmlElement("remove")]
    public List<string> RemovedValues { get; set; }
}