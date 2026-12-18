using BindOpen.Logging.Logs;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Logging.Events;

/// <summary>
/// Represents a log event data transfer object.
/// </summary>
[XmlType("LogEvent", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "logEvent", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class LogEventDto : EventDto
{
    /// <summary>
    /// Gets or sets the result code of this instance.
    /// </summary>
    [JsonPropertyName("resultCode")]
    [XmlElement("resultCode")]
    [DefaultValue(null)]
    public string ResultCode { get; set; }

    /// <summary>
    /// Gets or sets the source of this instance.
    /// </summary>
    [JsonPropertyName("source")]
    [XmlElement("source")]
    public string Source { get; set; }

    /// <summary>
    /// Gets or sets the stack traces of this instance.
    /// </summary>
    [JsonPropertyName("stack.trace")]
    [XmlArray("stack.traces")]
    [XmlArrayItem("stack.trace")]
    public List<LogEventStackTraceDto> StackTraces { get; set; }

    /// <summary>
    /// Gets or sets the log of this instance.
    /// </summary>
    [JsonPropertyName("log")]
    [XmlElement("log")]
    public LogDto Log { get; set; }
}