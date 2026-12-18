using BindOpen.Data.Meta;
using System.ComponentModel;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Logging.Events;

/// <summary>
/// Represents an event data transfer object.
/// </summary>
[XmlType("Event", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "event", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
[XmlInclude(typeof(ConditionalEventDto))]
public class EventDto : IBdoDto
{
    /// <summary>
    /// Gets or sets the title of this instance.
    /// </summary>
    [JsonPropertyName("title")]
    [XmlElement("title")]
    public string Title { get; set; }

    /// <summary>
    /// Gets or sets the description of this instance.
    /// </summary>
    [JsonPropertyName("description")]
    [XmlElement("description")]
    public string Description { get; set; }

    /// <summary>
    /// Gets or sets the kind of this instance.
    /// </summary>
    [JsonPropertyName("kind")]
    [XmlAttribute("kind")]
    [DefaultValue(BdoEventKinds.Any)]
    public BdoEventKinds Kind { get; set; } = BdoEventKinds.Other;

    /// <summary>
    /// Gets or sets the creation date of this instance.
    /// </summary>
    [JsonPropertyName("date")]
    [XmlAttribute("date")]
    [DefaultValue("")]
    public string Date { get; set; }

    /// <summary>
    /// Gets or sets the long description of this instance.
    /// </summary>
    [JsonPropertyName("longDescription")]
    [XmlElement("longDescription")]
    public string LongDescription { get; set; }

    /// <summary>
    /// Gets or sets the detail of this instance.
    /// </summary>
    [JsonPropertyName("detail")]
    [XmlElement("detail")]
    public MetaSetDto Detail { get; set; }

    /// <summary>
    /// Gets or sets the criticality of this instance.
    /// </summary>
    [JsonPropertyName("criticality")]
    [XmlElement("criticality")]
    [DefaultValue(Criticalities.None)]
    public Criticalities Criticality { get; set; } = Criticalities.None;
}