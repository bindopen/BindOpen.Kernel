using BindOpen.Data.Assemblies;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using BindOpen.Scoping.Script;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Meta;

/// <summary>
/// Represents the base class for metadata DTOs.
/// Derived types include <see cref="MetaSetDto"/>, <see cref="MetaObjectDto"/>, <see cref="MetaScalarDto"/>, and <see cref="ScriptwordDto"/>.
/// </summary>
[XmlType("MetaData", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlInclude(typeof(MetaSetDto))]
[XmlInclude(typeof(MetaObjectDto))]
[XmlInclude(typeof(MetaScalarDto))]
[XmlInclude(typeof(ScriptwordDto))]
[JsonPolymorphic(TypeDiscriminatorPropertyName = "metaKind")]
[JsonDerivedType(typeof(MetaSetDto), "Set")]
[JsonDerivedType(typeof(MetaObjectDto), "Object")]
[JsonDerivedType(typeof(MetaScalarDto), "Scalar")]
[JsonDerivedType(typeof(ScriptwordDto), "Scripword")]
public abstract class MetaDataDto() : IBdoDto, IIdentified
{
    /// <summary>
    /// Gets or sets the unique identifier of this instance.
    /// </summary>
    [JsonPropertyName("id")]
    [XmlAttribute("id")]
    public string Identifier { get; set; }

    /// <summary>
    /// Gets or sets the name of this instance.
    /// </summary>
    [JsonPropertyName("name")]
    [XmlAttribute("name")]
    [DefaultValue(null)]
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the index of this instance.
    /// </summary>
    [JsonPropertyName("index")]
    [XmlElement("index")]
    public int? Index { get; set; }

    /// <summary>
    /// Gets a value indicating whether <see cref="Index"/> should be serialized in XML.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool IndexSpecified => Index.HasValue;

    /// <summary>
    /// Gets or sets the reference to the data item this instance points to.
    /// </summary>
    [JsonPropertyName("ref")]
    [XmlElement("ref")]
    public ReferenceDto Reference { get; set; }

    /// <summary>
    /// Gets or sets the schema applied to this instance.
    /// </summary>
    [JsonPropertyName("schema")]
    [XmlElement("schema")]
    public SchemaDto Schema { get; set; }

    /// <summary>
    /// Gets or sets the value type of this instance, as defined by <see cref="DataValueTypes"/>.
    /// </summary>
    [JsonPropertyName("valueType")]
    [XmlAttribute("valueType")]
    [DefaultValue(DataValueTypes.Any)]
    public DataValueTypes ValueType { get; set; } = DataValueTypes.Any;

    /// <summary>
    /// Gets or sets the unique name of the definition this instance belongs to.
    /// </summary>
    [JsonPropertyName("definition")]
    [XmlAttribute("definition")]
    public string DefinitionUniqueName { get; set; }

    /// <summary>
    /// Gets or sets the class reference of this instance.
    /// </summary>
    [JsonPropertyName("class")]
    [XmlElement("class")]
    public ClassReferenceDto ClassReference { get; set; }
}