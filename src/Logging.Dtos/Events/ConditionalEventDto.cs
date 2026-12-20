using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Logging.Events;

/// <summary>
/// Represents a conditional event data transfer object.
/// </summary>
[XmlType("ConditionalEvent", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "event", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class ConditionalEventDto : EventDto
{
    /// <summary>
    /// Gets or sets the condition script of this instance.
    /// </summary>
    [JsonPropertyName("conditionScript")]
    [XmlElement("conditionScript")]
    public string ConditionScript { get; set; }
}