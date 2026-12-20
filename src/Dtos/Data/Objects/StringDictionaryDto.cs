using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Objects;

/// <summary>
/// Represents a string dictionary DTO.
/// </summary>
/// <example>Titles, descriptions.</example>
/// <seealso cref="KeyValuePairDto"/>
[XmlType("Dictionary", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "dictionary", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class StringDictionaryDto() : IBdoDto
{
    /// <summary>
    /// Gets or sets the unique identifier of this instance.
    /// </summary>
    [JsonPropertyName("id")]
    [XmlAttribute("id")]
    public string Identifier { get; set; }

    /// <summary>
    /// Gets or sets the key-value pairs of this instance.
    /// </summary>
    [JsonPropertyName("values")]
    [XmlElement("add")]
    public List<KeyValuePairDto> Values { get; set; }
}