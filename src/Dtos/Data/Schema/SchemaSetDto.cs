using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Schema;

/// <summary>
/// This class represents a set of data element schemas.
/// </summary>
[XmlType("SchemaSet", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel")]
[XmlRoot("schemaSet", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel", IsNullable = false)]
public class SchemaSetDto : IBdoDto
{
    // -------------------------------------------------------
    // PROPERTIES
    // -------------------------------------------------------

    #region Properties

    /// <summary>
    /// The unique identifier of this instance.
    /// </summary>
    [JsonPropertyName("id")]
    [XmlAttribute("id")]
    public string Identifier { get; set; }

    /// <summary>
    /// The name of this instance.
    /// </summary>
    [JsonPropertyName("name")]
    [XmlAttribute("name")]
    [DefaultValue(null)]
    public string Name { get; set; }

    /// <summary>
    /// The data element schemas contained in this instance.
    /// </summary>
    [NotMapped]
    [JsonPropertyName("items")]
    [XmlElement("schema", Type = typeof(SchemaDto))]
    public List<SchemaDto> Items { get; set; }

    #endregion

    // -------------------------------------------------------------
    // CONSTRUCTORS
    // -------------------------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the <see cref="SchemaSetDto"/> class.
    /// </summary>
    public SchemaSetDto() : base()
    {
    }

    #endregion
}
