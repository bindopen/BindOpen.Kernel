using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Scoping.Connectors;

/// <summary>
/// Represents a connector dictionary DTO.
/// </summary>
[XmlType("ConnectorDictionary", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "connector.dico", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class ConnectorDictionaryDto() : BdoExtensionDictionaryDto<ConnectorDefinitionDto>()
{
    /// <summary>
    /// Gets or sets the connector definitions of this instance.
    /// </summary>
    [JsonPropertyName("definitions")]
    [XmlArray("definitions")]
    [XmlArrayItem("add.definition")]
    public List<ConnectorDefinitionDto> Definitions { get; set; }
}