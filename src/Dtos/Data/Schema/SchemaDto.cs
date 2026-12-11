using BindOpen.Data.Assemblies;
using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Scoping.Script;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Schema;

/// <summary>
/// This class represents a data element schema.
/// </summary>
[XmlType("Schema", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "schema", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel", IsNullable = false)]
public class SchemaDto : IBdoDto, IIdentified
{
    // --------------------------------------------------
    // PROPERTIES
    // --------------------------------------------------

    #region Properties

    /// <summary>
    /// ID of this instance.
    /// </summary>
    [JsonPropertyName("id")]
    [XmlAttribute("id")]
    public string Identifier { get; set; }

    /// <summary>
    /// The name of this instance.
    /// </summary>
    [JsonPropertyName("name")]
    [XmlAttribute("name")]
    public string Name { get; set; }

    /// <summary>
    /// The index of this instance.
    /// </summary>
    [JsonPropertyName("index")]
    [XmlElement("index")]
    [DefaultValue(null)]
    public int? Index { get; set; }

    /// <summary>
    /// Indicates whether the <see cref="Index"/> property is set.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool IndexSpecified => Index != null;

    /// <summary>
    /// The rules applied to this instance.
    /// </summary>
    [JsonPropertyName("rules")]
    [XmlElement("rule", Type = typeof(SchemaRuleDto))]
    public List<SchemaRuleDto> Rules { get; set; }

    /// <summary>
    /// Indicates whether the <see cref="Rules"/> property is set.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool RulesSpecified => Rules?.Count > 0;

    /// <summary>
    /// The child schemas of this instance.
    /// </summary>
    [JsonPropertyName("children")]
    [XmlElement("child", Type = typeof(SchemaDto))]
    public List<SchemaDto> Children { get; set; }

    /// <summary>
    /// Indicates whether the <see cref="Children"/> property is set.
    /// </summary>
    [NotMapped]
    [JsonIgnore()]
    [XmlIgnore()]
    public bool ChildrenSpecficied => Children?.Count > 0;

    /// <summary>
    /// The item schemas carried by this instance.
    /// </summary>
    [JsonPropertyName("items")]
    [XmlElement("item", Type = typeof(SchemaDto))]
    public List<SchemaDto> Items { get; set; }

    // General ------------------------------------------

    /// <summary>
    /// The condition that must be satisfied for this instance to be applied.
    /// </summary>
    [JsonPropertyName("condition")]
    [XmlElement("condition", Type = typeof(BasicConditionDto))]
    [XmlElement("condition.composite", Type = typeof(CompositeConditionDto))]
    [XmlElement("condition.expression", Type = typeof(ExpressionConditionDto))]
    public ConditionDto Condition { get; set; }

    /// <summary>
    /// The reference of this instance.
    /// </summary>
    [JsonPropertyName("ref")]
    [XmlElement("ref")]
    public ReferenceDto Reference { get; set; }

    /// <summary>
    /// The localized title of this instance.
    /// </summary>
    [JsonPropertyName("title")]
    [XmlElement("title")]
    public StringDictionaryDto Title { get; set; }

    /// <summary>
    /// The localized description of this instance.
    /// </summary>
    [JsonPropertyName("description")]
    [XmlElement("description")]
    public StringDictionaryDto Description { get; set; }

    /// <summary>
    /// The detailed metadata of this instance.
    /// </summary>
    [JsonPropertyName("detail")]
    [XmlElement("detail")]
    public MetaSetDto Detail { get; set; }

    /// <summary>
    /// The value type of this instance.
    /// </summary>
    [JsonPropertyName("valueType")]
    [XmlAttribute("valueType")]
    [DefaultValue(DataValueTypes.Any)]
    public DataValueTypes ValueType { get; set; } = DataValueTypes.Any;

    /// <summary>
    /// The unique name of the definition this instance belongs to.
    /// </summary>
    [JsonPropertyName("definition")]
    [XmlAttribute("definition")]
    public string DefinitionUniqueName { get; set; }

    /// <summary>
    /// The class reference of this instance.
    /// </summary>
    [JsonPropertyName("class")]
    [XmlElement("class")]
    public ClassReferenceDto ClassReference { get; set; }

    /// <summary>
    /// The identifier of the group this instance belongs to.
    /// </summary>
    [JsonPropertyName("groupId")]
    [XmlElement("groupId")]
    public string GroupId { get; set; }

    /// <summary>
    /// The default values of the items of this instance.
    /// </summary>
    [JsonPropertyName("default.items")]
    [XmlArray("default.items")]
    [XmlArrayItem("set", Type = typeof(MetaSetDto))]
    [XmlArrayItem("object", Type = typeof(MetaObjectDto))]
    [XmlArrayItem("scalar", Type = typeof(MetaScalarDto))]
    [XmlArrayItem("word", Type = typeof(ScriptwordDto))]
    public List<MetaDataDto> DefaultItems { get; set; }

    /// <summary>
    /// The aliases of the entry.
    /// </summary>
    [JsonPropertyName("aliases")]
    [XmlArray("aliases")]
    [XmlArrayItem("add")]
    public List<string> Aliases { get; set; }

    // Items ---------------------------------

    /// <summary>
    /// The available itemization modes of this instance.
    /// </summary>
    [JsonPropertyName("data.modes")]
    [XmlArray("data.modes")]
    [XmlArrayItem("add")]
    public List<DataMode> AvailableDataModes { get; set; }

    /// <summary>
    /// Minimum item number of this instance.
    /// </summary>
    [JsonPropertyName("items.minNumber")]
    [XmlElement("items.minNumber")]
    [DefaultValue(null)]
    public int? MinDataItemNumber { get; set; }

    /// <summary>
    /// Indicates whether the <see cref="MinDataItemNumber"/> property is set.
    /// </summary>
    [JsonIgnore()]
    [XmlIgnore()]
    public bool MinDataItemNumberSpecified => MinDataItemNumber != null;

    /// <summary>
    /// Maximum item number of this instance.
    /// </summary>
    [JsonPropertyName("items.maxNumber")]
    [XmlElement("items.maxNumber")]
    [DefaultValue(null)]
    public int? MaxDataItemNumber { get; set; }

    /// <summary>
    /// Indicates whether the <see cref="MaxDataItemNumber"/> property is set.
    /// </summary>
    [JsonIgnore()]
    [XmlIgnore()]
    public bool MaxDataItemNumberSpecified => MaxDataItemNumber != null;

    // Data 

    /// <summary>
    /// Indicates whether the instance can be allocated.
    /// </summary>
    [JsonPropertyName("isAllocatable")]
    [XmlElement("isAllocatable")]
    [DefaultValue(null)]
    public bool? IsAllocatable { get; set; }

    /// <summary>
    /// Indicates whether the <see cref="IsAllocatable"/> property is set.
    /// </summary>
    [JsonIgnore()]
    [XmlIgnore()]
    public bool IsAllocatableSpecified => IsAllocatable != null;

    /// <summary>
    /// Indicates whether this instance is static.
    /// </summary>
    [JsonPropertyName("isStatic")]
    [XmlElement("isStatic")]
    [DefaultValue(null)]
    public bool? IsStatic { get; set; }

    /// <summary>
    /// Indicates whether the <see cref="IsStatic"/> property is set.
    /// </summary>
    [JsonIgnore()]
    [XmlIgnore()]
    public bool IsStaticSpecified => IsStatic != null;

    /// <summary>
    /// The display label of this instance.
    /// </summary>
    [JsonPropertyName("label")]
    [XmlElement("label")]
    public string Label { get; set; }

    // Levels

    /// <summary>
    /// Level of accessibility of this instance.
    /// </summary>
    [JsonPropertyName("accessibility.level")]
    [XmlElement("accessibility.level")]
    [DefaultValue(AccessibilityLevels.Public)]
    public AccessibilityLevels AccessibilityLevel { get; set; }

    /// <summary>
    /// The level of inheritance of this instance.
    /// </summary>
    [JsonPropertyName("inheritance.level")]
    [XmlElement("inheritance.level")]
    [DefaultValue(InheritanceLevels.None)]
    public InheritanceLevels InheritanceLevel { get; set; }

    #endregion

    // --------------------------------------------------
    // CONSTRUCTORS
    // --------------------------------------------------

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the SchemaDto class.
    /// </summary>
    public SchemaDto()
    {
    }

    #endregion
}
