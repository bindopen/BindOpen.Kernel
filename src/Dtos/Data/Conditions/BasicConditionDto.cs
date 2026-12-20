using BindOpen.Data.Meta;
using BindOpen.Scoping.Script;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Conditions;

/// <summary>
/// Represents a basic condition DTO that compares two metadata arguments using a <see cref="DataOperators"/> operator.
/// </summary>
[XmlType("BasicCondition", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "condition", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class BasicConditionDto() : ConditionDto()
{
    /// <summary>
    /// Gets or sets the first argument of this instance, compared using <see cref="Operator"/>.
    /// </summary>
    [JsonPropertyName("arg1")]
    [XmlElement("node1", Type = typeof(MetaSetDto))]
    [XmlElement("object1", Type = typeof(MetaObjectDto))]
    [XmlElement("scalar1", Type = typeof(MetaScalarDto))]
    [XmlElement("word1", Type = typeof(ScriptwordDto))]
    public MetaDataDto ArgumentMetaData1 { get; set; }

    /// <summary>
    /// Gets or sets the operator used to compare <see cref="ArgumentMetaData1"/> and <see cref="ArgumentMetaData2"/>.
    /// </summary>
    [JsonPropertyName("operator")]
    [XmlElement("operator")]
    public DataOperators Operator { get; set; }

    /// <summary>
    /// Gets or sets the second argument of this instance, compared using <see cref="Operator"/>.
    /// </summary>
    [JsonPropertyName("arg2")]
    [XmlElement("node2", Type = typeof(MetaSetDto))]
    [XmlElement("object2", Type = typeof(MetaObjectDto))]
    [XmlElement("scalar2", Type = typeof(MetaScalarDto))]
    [XmlElement("word2", Type = typeof(ScriptwordDto))]
    public MetaDataDto ArgumentMetaData2 { get; set; }
}