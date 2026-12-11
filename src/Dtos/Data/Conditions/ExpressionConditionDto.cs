using BindOpen.Data.Objects;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Conditions;

/// <summary>
/// This class represents an expression condition DTO.
/// An expression condition is evaluated from a single <see cref="ExpressionDto"/>.
/// </summary>
[XmlType("ExpressionCondition", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "condition.expression", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel", IsNullable = false)]
public class ExpressionConditionDto : ConditionDto
{
    // ------------------------------------------
    // PROPERTIES
    // ------------------------------------------

    #region Properties

    /// <summary>
    /// The expression to evaluate for this instance.
    /// </summary>
    [JsonPropertyName("expression")]
    [XmlElement("expression")]
    public ExpressionDto ExpressionItem { get; set; }

    #endregion

    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the <see cref="ExpressionConditionDto"/> class.
    /// </summary>
    public ExpressionConditionDto()
    {
    }

    #endregion
}