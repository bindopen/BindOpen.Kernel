using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Scoping.Entities;

/// <summary>
/// Represents an entity dictionary DTO.
/// </summary>
[XmlType("EntityDictionary", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "entry.dico", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class EntityDictionaryDto() : BdoExtensionDictionaryDto<EntityDefinitionDto>()
{
    /// <summary>
    /// Gets or sets the entity definitions of this instance.
    /// </summary>
    [JsonPropertyName("definitions")]
    [XmlArray("definitions")]
    [XmlArrayItem("add.definition")]
    public List<EntityDefinitionDto> Definitions { get; set; }
}