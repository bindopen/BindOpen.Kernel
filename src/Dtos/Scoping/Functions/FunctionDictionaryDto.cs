using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Scoping.Functions;

/// <summary>
/// Represents a function dictionary DTO.
/// </summary>
[XmlType("FunctionDictionaryDto", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "function.dico", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class FunctionDictionaryDto() : BdoExtensionDictionaryDto<FunctionDefinitionDto>()
{
    /// <summary>
    /// Gets or sets the definition class of this instance.
    /// </summary>
    [JsonPropertyName("definitionClass")]
    [XmlElement("definitionClass")]
    public string DefinitionClass { get; set; }

    /// <summary>
    /// Gets or sets the function definitions of this instance.
    /// </summary>
    [JsonPropertyName("definitions")]
    [XmlArray("definitions")]
    [XmlArrayItem("add.definition")]
    public List<FunctionDefinitionDto> Definitions { get; set; }
}