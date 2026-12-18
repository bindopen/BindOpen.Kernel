using BindOpen.Data.Meta;
using BindOpen.Scoping.Script;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Scoping.Tasks;

/// <summary>
/// Represents a task definition DTO.
/// </summary>
/// <seealso cref="ConfigurationDto"/>
[XmlType("TaskDefinition", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "task.definition", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class TaskDefinitionDto() : ExtensionDefinitionDto()
{
    /// <summary>
    /// Gets or sets the name of the group of this instance.
    /// </summary>
    [JsonPropertyName("groupName")]
    [XmlElement("groupName")]
    public string GroupName { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this instance is executable.
    /// </summary>
    [JsonPropertyName("isExecutable")]
    [XmlElement("isExecutable")]
    public bool IsExecutable { get; set; }

    /// <summary>
    /// Gets or sets the item class of this instance.
    /// </summary>
    [JsonPropertyName("itemClass")]
    [XmlElement("itemClass")]
    public string ItemClass { get; set; }

    /// <summary>
    /// Gets or sets the maximum index of this instance.
    /// </summary>
    [JsonPropertyName("maximumIndex")]
    [XmlElement("maximumIndex")]
    [DefaultValue(100f)]
    public float MaximumIndex { get; set; } = 100f;

    /// <summary>
    /// Gets or sets the input specifications of this instance.
    /// </summary>
    [JsonPropertyName("inputs")]
    [XmlArray("inputs")]
    [XmlArrayItem("set", Type = typeof(MetaSetDto))]
    [XmlArrayItem("object", Type = typeof(MetaObjectDto))]
    [XmlArrayItem("scalar", Type = typeof(MetaScalarDto))]
    [XmlArrayItem("word", Type = typeof(ScriptwordDto))]
    public List<MetaDataDto> InputSpecification { get; set; }

    /// <summary>
    /// Gets a value indicating whether <see cref="InputSpecification"/> should be serialized in XML.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool InputSpecificationSpecified => InputSpecification?.Count > 0;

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