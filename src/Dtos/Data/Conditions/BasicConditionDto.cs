using BindOpen.Data.Meta;
using BindOpen.Scoping.Script;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Conditions;


/// <summary>
/// This class represents a basic condition DTO.
/// A basic condition compares two metadata arguments with a <see cref="DataOperators"/> operator.
/// </summary>
[XmlType("BasicCondition", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "condition", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel", IsNullable = false)]
public class BasicConditionDto : ConditionDto
{
    // ------------------------------------------
    // PROPERTIES
    // ------------------------------------------

    #region Properties

    /// <summary>
    /// The first argument of this instance, compared using <see cref="Operator"/>.
    /// </summary>
    [JsonPropertyName("arg1")]
    [XmlElement("node1", Type = typeof(MetaSetDto))]
    [XmlElement("object1", Type = typeof(MetaObjectDto))]
    [XmlElement("scalar1", Type = typeof(MetaScalarDto))]
    [XmlElement("word1", Type = typeof(ScriptwordDto))]
    public MetaDataDto ArgumentMetaData1 { get; set; }

    /// <summary>
    /// The operator of this instance, used to compare <see cref="ArgumentMetaData1"/> and <see cref="ArgumentMetaData2"/>.
    /// </summary>
    [JsonPropertyName("operator")]
    [XmlElement("operator")]
    public DataOperators Operator { get; set; }

    /// <summary>
    /// The second argument of this instance, compared using <see cref="Operator"/>.
    /// </summary>
    [JsonPropertyName("arg2")]
    [XmlElement("node2", Type = typeof(MetaSetDto))]
    [XmlElement("object2", Type = typeof(MetaObjectDto))]
    [XmlElement("scalar2", Type = typeof(MetaScalarDto))]
    [XmlElement("word2", Type = typeof(ScriptwordDto))]
    public MetaDataDto ArgumentMetaData2 { get; set; }

    #endregion

    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the <see cref="BasicConditionDto"/> class.
    /// </summary>
    public BasicConditionDto()
    {
    }

    #endregion
}