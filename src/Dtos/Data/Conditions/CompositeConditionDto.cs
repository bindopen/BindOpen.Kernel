using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Conditions;

/// <summary>
/// This class represents a composite condition DTO.
/// A composite condition combines several nested <see cref="ConditionDto"/> instances.
/// </summary>
[XmlType("CompositeCondition", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "condition.composite", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel", IsNullable = false)]
public class CompositeConditionDto : ConditionDto
{
    // ------------------------------------------
    // PROPERTIES
    // ------------------------------------------

    #region Properties

    /// <summary>
    /// The composition kind of this instance, defining how the child conditions are combined:
/// all (<see cref="BdoCompositeConditionKind.And"/>) or at least one (<see cref="BdoCompositeConditionKind.Or"/>).
    /// </summary>
    [JsonPropertyName("compositionKind")]
    [XmlElement("compositionKind")]
    public BdoCompositeConditionKind CompositionKind { get; set; } = BdoCompositeConditionKind.And;

    /// <summary>
    /// The child conditions of this instance, combined according to <see cref="CompositionKind"/>.
    /// </summary>
    [JsonPropertyName("children")]
    [XmlArray("children")]
    [XmlArrayItem("child")]
    public List<ConditionDto> Children { get; set; }

    #endregion

    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the <see cref="CompositeConditionDto"/> class.
    /// </summary>
    public CompositeConditionDto()
    {
    }

    #endregion
}