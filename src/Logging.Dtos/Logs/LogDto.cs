using BindOpen.Data.Meta;
using BindOpen.Logging.Events;
using BindOpen.Logging.Execution;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Logging.Logs;

/// <summary>
/// Represents a task log data transfer object.
/// </summary>
[XmlType("Log", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "log", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class LogDto : IBdoDto
{
    /// <summary>
    /// Gets or sets the display name of this instance.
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
    /// Gets or sets the execution of this instance.
    /// </summary>
    [JsonPropertyName("execution")]
    [XmlElement("execution")]
    public ProcessExecutionDto Execution { get; set; }

    /// <summary>
    /// Gets or sets the task configuration of this instance.
    /// </summary>
    [JsonPropertyName("task")]
    [XmlElement("task")]
    public ConfigurationDto Task { get; set; }

    /// <summary>
    /// Gets or sets the detail of this instance.
    /// </summary>
    [JsonPropertyName("detail")]
    [XmlElement("detail")]
    public MetaSetDto Detail { get; set; }

    /// <summary>
    /// Gets or sets the events of this instance.
    /// </summary>
    [JsonPropertyName("events")]
    [XmlArray("events")]
    [XmlArrayItem("event")]
    public List<LogEventDto> Events { get; set; }
}