using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Schema;

/// <summary>
/// Represents a set of data element schemas DTO.
/// </summary>
[XmlType("SchemaSet", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot("schemaSet", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class SchemaSetDto() : IBdoDto
{
    /// <summary>
    /// Gets or sets the unique identifier of this instance.
    /// </summary>
    [JsonPropertyName("id")]
    [XmlAttribute("id")]
    public string Identifier { get; set; }

    /// <summary>
    /// Gets or sets the name of this instance.
    /// </summary>
    [JsonPropertyName("name")]
    [XmlAttribute("name")]
    [DefaultValue(null)]
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the data element schemas contained in this instance.
    /// </summary>
    [NotMapped]
    [JsonPropertyName("items")]
    [XmlElement("schema", Type = typeof(SchemaDto))]
    public List<SchemaDto> Items { get; set; }
}