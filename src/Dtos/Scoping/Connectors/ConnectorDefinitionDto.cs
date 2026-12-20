using BindOpen.Data.Stores;
using System.ComponentModel;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Scoping.Connectors;

/// <summary>
/// Represents a connector definition DTO.
/// </summary>
[XmlType("ConnectorDefinition", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "connector.definition", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class ConnectorDefinitionDto() : ExtensionDefinitionDto()
{
    /// <summary>
    /// Gets or sets the data source kind of this instance.
    /// </summary>
    [JsonPropertyName("dataSourceKind")]
    [XmlElement("dataSourceKind")]
    [DefaultValue(DatasourceKind.None)]
    public DatasourceKind DatasourceKind { get; set; } = DatasourceKind.None;

    /// <summary>
    /// Gets or sets the item class of this instance.
    /// </summary>
    [JsonPropertyName("itemClass")]
    [XmlElement("itemClass")]
    public string ItemClass { get; set; }
}