using BindOpen.Scoping.Script;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Meta;

/// <summary>
/// Represents a meta set DTO containing nested metadata items.
/// </summary>
[XmlType("MetaSet", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot("set", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class MetaSetDto() : MetaDataDto()
{
    /// <summary>
    /// Gets or sets the meta items contained in this instance.
    /// </summary>
    [JsonPropertyName("items")]
    [XmlElement("set", Type = typeof(MetaSetDto))]
    [XmlElement("object", Type = typeof(MetaObjectDto))]
    [XmlElement("scalar", Type = typeof(MetaScalarDto))]
    [XmlElement("word", Type = typeof(ScriptwordDto))]
    public List<MetaDataDto> MetaItems { get; set; }

    /// <summary>
    /// Gets a value indicating whether <see cref="MetaItems"/> should be serialized in XML.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool MetaItemsSpecified => MetaItems?.Count > 0;
}