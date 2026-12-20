using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Scoping.Script;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Scoping.Functions;

/// <summary>
/// Represents a function definition DTO.
/// </summary>
[XmlType("FunctionDefinition", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "scriptWord.definition", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class FunctionDefinitionDto() : ExtensionDefinitionDto()
{
    /// <summary>
    /// Gets or sets the calling class of this instance.
    /// </summary>
    [JsonPropertyName("callingClass")]
    [XmlElement("callingClass")]
    public string CallingClass { get; set; }

    /// <summary>
    /// Gets or sets the kind of this instance.
    /// </summary>
    [JsonPropertyName("kind")]
    [XmlElement("kind")]
    [DefaultValue(ScriptTokenKinds.None)]
    public ScriptTokenKinds Kind { get; set; } = ScriptTokenKinds.None;

    /// <summary>
    /// Gets or sets the maximum number of parameters of this instance.
    /// </summary>
    [JsonPropertyName("maxParameterNumber")]
    [XmlElement("maxParameterNumber")]
    [DefaultValue(-1)]
    public int MaxParameterNumber { get; set; } = -1;

    /// <summary>
    /// Gets or sets the minimum number of parameters of this instance.
    /// </summary>
    [JsonPropertyName("minParameterNumber")]
    [XmlElement("minParameterNumber")]
    [DefaultValue(-1)]
    public int MinParameterNumber { get; set; } = -1;

    /// <summary>
    /// Gets or sets the name of repeated parameters of this instance.
    /// </summary>
    /// <seealso cref="RepeatedParameterValueType"/>
    /// <seealso cref="RepeatedParameterDescription"/>
    [JsonPropertyName("repeatedParameterName")]
    [XmlElement("repeatedParameterName")]
    public string RepeatedParameterName { get; set; }

    /// <summary>
    /// Gets or sets the value type of repeated parameters of this instance.
    /// </summary>
    /// <seealso cref="RepeatedParameterName"/>
    /// <seealso cref="RepeatedParameterDescription"/>
    [JsonPropertyName("repeatedParameterValueType")]
    [XmlElement("repeatedParameterValueType")]
    public DataValueTypes RepeatedParameterValueType { get; set; }

    /// <summary>
    /// Gets or sets the localized description of repeated parameters of this instance.
    /// </summary>
    /// <seealso cref="RepeatedParameterName"/>
    /// <seealso cref="RepeatedParameterValueType"/>
    [JsonPropertyName("repeatedParameterDescription")]
    [XmlElement("repeatedParameterDescription")]
    public StringDictionaryDto RepeatedParameterDescription { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the repeated parameter description.
    /// </summary>
    [JsonIgnore]
    [XmlIgnore]
    public string RepeatedParameterDescriptionId { get; set; }

    /// <summary>
    /// Gets or sets the reference unique name of this instance.
    /// </summary>
    [JsonPropertyName("referenceUniqueName")]
    [XmlAttribute("referenceUniqueName")]
    public string ReferenceUniqueName { get; set; }

    /// <summary>
    /// Gets or sets the return value type of this instance.
    /// </summary>
    [JsonPropertyName("returnValueType")]
    [XmlElement("returnValueType")]
    [DefaultValue(DataValueTypes.Text)]
    public DataValueTypes ReturnValueType { get; set; } = DataValueTypes.Text;

    /// <summary>
    /// Gets or sets the name of the runtime function.
    /// </summary>
    [JsonPropertyName("functionName")]
    [XmlElement("functionName")]
    public string RuntimeFunctionName { get; set; }

    /// <summary>
    /// Gets or sets the child function definitions of this instance.
    /// </summary>
    [JsonPropertyName("children")]
    [XmlArray("children")]
    [XmlArrayItem("add.definition")]
    public new List<FunctionDefinitionDto> Children { get; set; }

    /// <summary>
    /// Gets or sets the parameter specifications of this instance.
    /// </summary>
    [JsonPropertyName("parameters")]
    [XmlArray("parameters")]
    [XmlArrayItem("set", Type = typeof(MetaSetDto))]
    [XmlArrayItem("object", Type = typeof(MetaObjectDto))]
    [XmlArrayItem("scalar", Type = typeof(MetaScalarDto))]
    [XmlArrayItem("word", Type = typeof(ScriptwordDto))]
    public List<MetaDataDto> ParameterSpecification { get; set; }

    /// <summary>
    /// Gets a value indicating whether <see cref="ParameterSpecification"/> should be serialized in XML.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool ParameterSpecificationSpecified => ParameterSpecification?.Count > 0;
}