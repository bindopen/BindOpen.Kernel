using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Logging.Logs;

/// <summary>
/// Represents a stack trace entry for a log event data transfer object.
/// </summary>
[XmlType("LogEventStackTrace", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
public class LogEventStackTraceDto : IBdoDto
{
    /// <summary>
    /// Gets or sets the full name of the class.
    /// </summary>
    [JsonPropertyName("fullClassName")]
    [XmlElement("fullClassName")]
    public string FullClassName { get; set; }

    /// <summary>
    /// Gets or sets the name of the called method.
    /// </summary>
    [JsonPropertyName("methodName")]
    [XmlElement("methodName")]
    public string MethodName { get; set; }

    /// <summary>
    /// Gets or sets the parameters of the called method.
    /// </summary>
    [JsonPropertyName("methodParams")]
    [XmlElement("methodParams")]
    public string MethodParams { get; set; }

    /// <summary>
    /// Gets or sets the path of the source file.
    /// </summary>
    [JsonPropertyName("filePath")]
    [XmlElement("filePath")]
    public string FilePath { get; set; }

    /// <summary>
    /// Gets or sets the called line number.
    /// </summary>
    [JsonPropertyName("lineNumber")]
    [XmlElement("lineNumber")]
    public string LineNumber { get; set; }
}