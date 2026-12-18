using BindOpen.Data.Objects;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Conditions;

/// <summary>
/// Represents an expression condition DTO evaluated from a single <see cref="ExpressionDto"/>.
/// </summary>
[XmlType("ExpressionCondition", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "condition.expression", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class ExpressionConditionDto() : ConditionDto()
{
    /// <summary>
    /// Gets or sets the expression to evaluate for this instance.
    /// </summary>
    [JsonPropertyName("expression")]
    [XmlElement("expression")]
    public ExpressionDto ExpressionItem { get; set; }
}