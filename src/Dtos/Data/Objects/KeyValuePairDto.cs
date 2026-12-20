using BindOpen.Data.Helpers;
using System.ComponentModel;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Objects;

/// <summary>
/// Represents a key-value pair DTO.
/// </summary>
[XmlType("KeyValuePair", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "add.value", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class KeyValuePairDto() : IBdoDto
{
    /// <summary>
    /// Gets or sets the key of this instance.
    /// </summary>
    [JsonPropertyName("key")]
    [XmlAttribute("key")]
    [DefaultValue(StringTokens.__Star)]
    public string Key { get; set; } = StringTokens.__Star;

    /// <summary>
    /// Gets or sets the value of this instance.
    /// </summary>
    [JsonPropertyName("value")]
    [XmlText]
    public string Value { get; set; }
}