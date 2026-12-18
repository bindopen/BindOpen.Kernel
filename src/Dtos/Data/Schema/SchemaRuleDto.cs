using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging.Events;
using System.ComponentModel;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Schema;

/// <summary>
/// Represents a schema rule DTO defining a check applied to a data element,
/// along with its resulting code, event level, and localized messages.
/// </summary>
[XmlType("rule", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "rule", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class SchemaRuleDto() : IBdoDto, IIdentified
{
    /// <summary>
    /// Gets or sets the unique identifier of this instance.
    /// </summary>
    [JsonPropertyName("id")]
    [XmlAttribute("id")]
    public string Identifier { get; set; }

    /// <summary>
    /// Gets or sets the kind of this instance, as defined by <see cref="BdoSchemaRuleKinds"/>.
    /// </summary>
    [JsonPropertyName("kind")]
    [XmlAttribute("kind")]
    [DefaultValue(BdoSchemaRuleKinds.None)]
    public BdoSchemaRuleKinds Kind { get; set; } = BdoSchemaRuleKinds.None;

    /// <summary>
    /// Gets or sets the group identifier of this instance.
    /// </summary>
    [JsonPropertyName("groupId")]
    [XmlElement("groupId")]
    public string GroupId { get; set; }

    /// <summary>
    /// Gets or sets the value to be checked by this instance.
    /// </summary>
    [JsonPropertyName("value")]
    [XmlElement("value")]
    public MetaScalarDto Value { get; set; }

    /// <summary>
    /// Gets or sets the reference of this instance.
    /// </summary>
    [JsonPropertyName("reference")]
    [XmlElement("reference")]
    public ReferenceDto Reference { get; set; }

    /// <summary>
    /// Gets or sets the condition that must be satisfied for this instance to be applied.
    /// </summary>
    [JsonPropertyName("condition")]
    [XmlElement("condition", Type = typeof(BasicConditionDto))]
    [XmlElement("condition.composite", Type = typeof(CompositeConditionDto))]
    [XmlElement("condition.expression", Type = typeof(ExpressionConditionDto))]
    public ConditionDto Condition { get; set; }

    /// <summary>
    /// Gets or sets the result code produced by this instance when it is evaluated.
    /// </summary>
    [JsonPropertyName("resultCode")]
    [XmlElement("resultCode")]
    public string ResultCode { get; set; }

    /// <summary>
    /// Gets or sets the event level of the result of this instance.
    /// </summary>
    [JsonPropertyName("resultEventLevel")]
    [XmlElement("resultEventLevel")]
    [DefaultValue(BdoEventKinds.None)]
    public BdoEventKinds ResultEventLevel { get; set; } = BdoEventKinds.None;

    /// <summary>
    /// Gets or sets the localized title of the result of this instance.
    /// </summary>
    [JsonPropertyName("resultTitle")]
    [XmlElement("resultTitle")]
    public string ResultTitle { get; set; }

    /// <summary>
    /// Gets or sets the localized description of the result of this instance.
    /// </summary>
    [JsonPropertyName("resultDescription")]
    [XmlElement("resultDescription")]
    public string ResultDescription { get; set; }
}