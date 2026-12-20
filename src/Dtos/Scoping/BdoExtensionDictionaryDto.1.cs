using System.ComponentModel;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Scoping;

/// <summary>
/// Represents a BindOpen extension dictionary DTO.
/// </summary>
/// <typeparam name="T">The type of extension definition contained in this dictionary.</typeparam>
public class BdoExtensionDictionaryDto<T>() : IBdoDto
    where T : ExtensionDefinitionDto
{
    /// <summary>
    /// Gets or sets the unique identifier of this instance.
    /// </summary>
    [JsonPropertyName("id")]
    [XmlAttribute("id")]
    public string Identifier { get; set; }

    /// <summary>
    /// Gets or sets the creation date of this instance, as a string.
    /// </summary>
    [JsonPropertyName("creationDate")]
    [XmlElement("creationDate")]
    [DefaultValue("")]
    public string CreationDate { get; set; }

    /// <summary>
    /// Gets or sets the last modification date of this instance, as a string.
    /// </summary>
    [JsonPropertyName("lastModificationDate")]
    [XmlElement("lastModificationDate")]
    [DefaultValue("")]
    public string LastModificationDate { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the library of this instance.
    /// </summary>
    [JsonPropertyName("libraryId")]
    [XmlAttribute("libraryId")]
    public string LibraryId { get; set; }

    /// <summary>
    /// Gets or sets the name of the library of this instance.
    /// </summary>
    [JsonPropertyName("library")]
    [XmlAttribute("library")]
    public string LibraryName { get; set; }
}