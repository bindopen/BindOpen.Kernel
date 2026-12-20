using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Assemblies;

/// <summary>
/// Represents an assembly reference DTO.
/// </summary>
[XmlType("AssemblyReference", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "assembly", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class AssemblyReferenceDto() : IBdoDto
{
    /// <summary>
    /// Gets or sets the unique identifier of this instance.
    /// </summary>
    [JsonPropertyName("id")]
    [XmlElement("id")]
    public string Identifier { get; set; }

    /// <summary>
    /// Gets or sets the assembly name of this instance.
    /// </summary>
    [JsonPropertyName("assemblyName")]
    [XmlElement("assemblyName")]
    public string AssemblyName { get; set; }

    /// <summary>
    /// Gets or sets the assembly version of this instance.
    /// </summary>
    [JsonPropertyName("assemblyVersion")]
    [XmlElement("assemblyVersion")]
    public string AssemblyVersion { get; set; }

    /// <summary>
    /// Gets or sets the assembly file name of this instance.
    /// </summary>
    [JsonPropertyName("assemblyFileName")]
    [XmlElement("assemblyFileName")]
    public string AssemblyFileName { get; set; }

    /// <summary>
    /// Gets or sets the alias of this instance.
    /// </summary>
    [JsonPropertyName("alias")]
    [XmlElement("alias")]
    public string Alias { get; set; }
}