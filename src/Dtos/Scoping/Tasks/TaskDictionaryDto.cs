using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Scoping.Tasks;

/// <summary>
/// Represents a task dictionary DTO.
/// </summary>
[XmlType("TaskDictionary", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "task.dico", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class TaskDictionaryDto() : BdoExtensionDictionaryDto<TaskDefinitionDto>()
{
    /// <summary>
    /// Gets or sets the task definitions of this instance.
    /// </summary>
    [JsonPropertyName("definitions")]
    [XmlArray("definitions")]
    [XmlArrayItem("add.definition")]
    public List<TaskDefinitionDto> Definitions { get; set; }
}