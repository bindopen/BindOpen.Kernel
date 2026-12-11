using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging;
using System.ComponentModel;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Schema;

/// <summary>
/// This class represents a schema rule.
/// A schema rule defines a check applied to a data element, with a resulting code, event level and messages.
/// </summary>
[XmlType("rule", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "rule", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel", IsNullable = false)]
public class SchemaRuleDto
{
    // --------------------------------------------------
    // PROPERTIES
    // --------------------------------------------------

    #region Properties

    /// <summary>
    /// Identifier of this instance.
    /// </summary>
    [JsonPropertyName("id")]
    [XmlAttribute("id")]
    public string Identifier { get; set; }

    /// <summary>
    /// The kind of this instance, as defined by <see cref="BdoSchemaRuleKinds"/>.
    /// </summary>
    [JsonPropertyName("kind")]
    [XmlAttribute("kind")]
    [DefaultValue(BdoSchemaRuleKinds.None)]
    public BdoSchemaRuleKinds Kind { get; set; }

    /// <summary>
    /// The group identifier of this instance.
    /// </summary>
    [JsonPropertyName("groupId")]
    [XmlElement("groupId")]
    public string GroupId { get; set; }

    /// <summary>
    /// The value to be checked by this instance.
    /// </summary>
    [JsonPropertyName("value")]
    [XmlElement("value")]
    public MetaScalarDto Value { get; set; }

    /// <summary>
    /// The reference of this instance.
    /// </summary>
    [JsonPropertyName("reference")]
    [XmlElement("reference")]
    public ReferenceDto Reference { get; set; }

    /// <summary>
    /// The condition that must be satisfied for this instance to be applied.
    /// </summary>
    [JsonPropertyName("condition")]
    [XmlElement("condition", Type = typeof(BasicConditionDto))]
    [XmlElement("condition.composite", Type = typeof(CompositeConditionDto))]
    [XmlElement("condition.expression", Type = typeof(ExpressionConditionDto))]
    public ConditionDto Condition { get; set; }

    /// <summary>
    /// The result code produced by this instance when it is evaluated.
    /// </summary>
    [JsonPropertyName("resultCode")]
    [XmlElement("resultCode")]
    public string ResultCode { get; set; }

    /// <summary>
    /// The event level of the result of this instance.
    /// </summary>
    [JsonPropertyName("resultEventLevel")]
    [XmlElement("resultEventLevel")]
    [DefaultValue(BdoEventKinds.None)]
    public BdoEventKinds ResultEventLevel { get; set; }

    /// <summary>
    /// The localized title of the result of this instance.
    /// </summary>
    [JsonPropertyName("resultTitle")]
    [XmlElement("resultTitle")]
    public string ResultTitle { get; set; }

    /// <summary>
    /// The localized description of the result of this instance.
    /// </summary>
    [JsonPropertyName("resultDescription")]
    [XmlElement("resultDescription")]
    public string ResultDescription { get; set; }

    #endregion

    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the <see cref="SchemaRuleDto"/> class.
    /// </summary>
    public SchemaRuleDto()
    {
    }

    #endregion
}
