using BindOpen.Logging.Process;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Logging.Execution;

/// <summary>
/// Represents a process execution data transfer object.
/// </summary>
public class ProcessExecutionDto : IBdoDto
{
    /// <summary>
    /// Gets or sets the custom status of this instance.
    /// </summary>
    [JsonPropertyName("custom.status")]
    [XmlElement("custom.status")]
    public string CustomStatus { get; set; }

    /// <summary>
    /// Gets or sets the end date of this instance.
    /// </summary>
    [JsonPropertyName("end.date")]
    [XmlElement("end.date")]
    public string EndDate { get; set; }

    /// <summary>
    /// Gets or sets the location of this instance.
    /// </summary>
    [JsonPropertyName("location")]
    [XmlElement("location")]
    public string Location { get; set; }

    /// <summary>
    /// Gets or sets the current progress index of this instance.
    /// </summary>
    [JsonPropertyName("progressIndex")]
    [XmlElement("progressIndex")]
    public float ProgressIndex { get; set; }

    /// <summary>
    /// Gets or sets the maximum progress value of this instance.
    /// </summary>
    [JsonPropertyName("progressMax")]
    [XmlElement("progressMax")]
    public float ProgressMax { get; set; }

    /// <summary>
    /// Gets or sets the restart date of this instance.
    /// </summary>
    [JsonPropertyName("restartDate")]
    [XmlElement("restartDate")]
    public string RestartDate { get; set; }

    /// <summary>
    /// Gets or sets the result level of this instance.
    /// </summary>
    [JsonPropertyName("resultLevel")]
    [XmlElement("resultLevel")]
    public int ResultLevel { get; set; }

    /// <summary>
    /// Gets or sets the start date of this instance.
    /// </summary>
    [JsonPropertyName("startDate")]
    [XmlElement("startDate")]
    public string StartDate { get; set; }

    /// <summary>
    /// Gets or sets the execution state of this instance.
    /// </summary>
    [JsonPropertyName("date")]
    [XmlElement("date")]
    public BdoProcessExecutionState State { get; set; }

    /// <summary>
    /// Gets or sets the execution status of this instance.
    /// </summary>
    [JsonPropertyName("status")]
    [XmlElement("status")]
    public BdoProcessExecutionStatus Status { get; set; }
}