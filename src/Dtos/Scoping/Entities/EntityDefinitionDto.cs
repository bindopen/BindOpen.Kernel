using BindOpen.Data.Assemblies;
using BindOpen.Data.Meta;
using BindOpen.Scoping.Script;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Scoping.Entities;

/// <summary>
/// Represents an entity definition DTO.
/// </summary>
[XmlType("EntityDefinition", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "entity.definition", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class EntityDefinitionDto() : ExtensionDefinitionDto()
{
    /// <summary>
    /// Gets or sets the item class reference of this instance.
    /// </summary>
    [JsonPropertyName("itemClass")]
    [XmlElement("itemClass")]
    public ClassReferenceDto ItemClass { get; set; }

    /// <summary>
    /// Gets or sets the item class identifier of this instance.
    /// </summary>
    [JsonIgnore]
    [XmlIgnore]
    public string ItemClassId { get; set; }

    /// <summary>
    /// Gets or sets the viewer class of this instance.
    /// </summary>
    [JsonPropertyName("viewerClass")]
    [XmlElement("viewerClass")]
    public string ViewerClass { get; set; }

    /// <summary>
    /// Gets or sets the output specifications of this instance.
    /// </summary>
    [JsonPropertyName("outputs")]
    [XmlArray("outputs")]
    [XmlArrayItem("set", Type = typeof(MetaSetDto))]
    [XmlArrayItem("object", Type = typeof(MetaObjectDto))]
    [XmlArrayItem("scalar", Type = typeof(MetaScalarDto))]
    [XmlArrayItem("word", Type = typeof(ScriptwordDto))]
    public List<MetaDataDto> OutputSpecification { get; set; }

    /// <summary>
    /// Gets a value indicating whether <see cref="OutputSpecification"/> should be serialized in XML.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool OutputSpecificationSpecified => OutputSpecification?.Count > 0;
}