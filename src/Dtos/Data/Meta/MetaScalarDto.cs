using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Meta;

/// <summary>
/// Represents a scalar metadata DTO holding a single value or a collection of values.
/// </summary>
[XmlType("MetaScalar", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "scalar", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class MetaScalarDto() : MetaDataDto()
{
    /// <summary>
    /// Gets or sets the single value of this instance.
    /// </summary>
    [NotMapped]
    [JsonPropertyName("item")]
    [XmlText]
    public string Item { get; set; }

    /// <summary>
    /// Gets or sets the collection of values of this instance.
    /// </summary>
    [JsonPropertyName("items")]
    [XmlArray("items")]
    [XmlArrayItem("add")]
    public List<string> Items { get; set; }

    /// <summary>
    /// Gets a value indicating whether <see cref="Items"/> should be serialized in XML.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool ItemsSpecified => Items?.Count > 0;
}