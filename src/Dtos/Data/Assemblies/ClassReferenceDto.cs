using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Assemblies;

/// <summary>
/// Represents a class reference DTO.
/// </summary>
[XmlType("ClassReference", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "class", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class ClassReferenceDto() : AssemblyReferenceDto()
{
    /// <summary>
    /// Gets or sets the class name of this instance.
    /// </summary>
    [JsonPropertyName("className")]
    [XmlElement("className")]
    public string ClassName { get; set; }
}