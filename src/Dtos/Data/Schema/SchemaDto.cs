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
/// Represents a data element schema DTO.
/// </summary>
[XmlType("Schema", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "schema", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class SchemaDto() : IBdoDto, IIdentified
{
    /// <summary>
    /// Gets or sets the unique identifier of this instance.
    /// </summary>
    [JsonPropertyName("id")]
    [XmlAttribute("id")]
    public string Identifier { get; set; }

    /// <summary>
    /// Gets or sets the name of this instance.
    /// </summary>
    [JsonPropertyName("name")]
    [XmlAttribute("name")]
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the index of this instance.
    /// </summary>
    [JsonPropertyName("index")]
    [XmlElement("index")]
    [DefaultValue(null)]
    public int? Index { get; set; }

    /// <summary>
    /// Gets a value indicating whether <see cref="Index"/> should be serialized in XML.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool IndexSpecified => Index is not null;

    /// <summary>
    /// Gets or sets the rules applied to this instance.
    /// </summary>
    [JsonPropertyName("rules")]
    [XmlElement("rule", Type = typeof(SchemaRuleDto))]
    public List<SchemaRuleDto> Rules { get; set; }

    /// <summary>
    /// Gets a value indicating whether <see cref="Rules"/> should be serialized in XML.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool RulesSpecified => Rules?.Count > 0;

    /// <summary>
    /// Gets or sets the child schemas of this instance.
    /// </summary>
    [JsonPropertyName("children")]
    [XmlElement("child", Type = typeof(SchemaDto))]
    public List<SchemaDto> Children { get; set; }

    /// <summary>
    /// Gets a value indicating whether <see cref="Children"/> should be serialized in XML.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool ChildrenSpecified => Children?.Count > 0;

    /// <summary>
    /// Gets or sets the item schemas carried by this instance.
    /// </summary>
    [JsonPropertyName("items")]
    [XmlElement("item", Type = typeof(SchemaDto))]
    public List<SchemaDto> Items { get; set; }

    /// <summary>
    /// Gets or sets the condition that must be satisfied for this instance to be applied.
    /// </summary>
    [JsonPropertyName("condition")]
    [XmlElement("condition", Type = typeof(BasicConditionDto))]
    [XmlElement("condition.composite", Type = typeof(CompositeConditionDto))]
    [XmlElement("condition.expression", Type = typeof(ExpressionConditionDto))]
    public ConditionDto Condition { get; set; }

    /// <summary>
    /// Gets or sets the reference of this instance.
    /// </summary>
    [JsonPropertyName("ref")]
    [XmlElement("ref")]
    public ReferenceDto Reference { get; set; }

    /// <summary>
    /// Gets or sets the localized title of this instance.
    /// </summary>
    [JsonPropertyName("title")]
    [XmlElement("title")]
    public StringDictionaryDto Title { get; set; }

    /// <summary>
    /// Gets or sets the localized description of this instance.
    /// </summary>
    [JsonPropertyName("description")]
    [XmlElement("description")]
    public StringDictionaryDto Description { get; set; }

    /// <summary>
    /// Gets or sets the detailed metadata of this instance.
    /// </summary>
    [JsonPropertyName("detail")]
    [XmlElement("detail")]
    public MetaSetDto Detail { get; set; }

    /// <summary>
    /// Gets or sets the value type of this instance.
    /// </summary>
    [JsonPropertyName("valueType")]
    [XmlAttribute("valueType")]
    [DefaultValue(DataValueTypes.Any)]
    public DataValueTypes ValueType { get; set; } = DataValueTypes.Any;

    /// <summary>
    /// Gets or sets the unique name of the definition this instance belongs to.
    /// </summary>
    [JsonPropertyName("definition")]
    [XmlAttribute("definition")]
    public string DefinitionUniqueName { get; set; }

    /// <summary>
    /// Gets or sets the class reference of this instance.
    /// </summary>
    [JsonPropertyName("class")]
    [XmlElement("class")]
    public ClassReferenceDto ClassReference { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the group this instance belongs to.
    /// </summary>
    [JsonPropertyName("groupId")]
    [XmlElement("groupId")]
    public string GroupId { get; set; }

    /// <summary>
    /// Gets or sets the default values of the items of this instance.
    /// </summary>
    [JsonPropertyName("default.items")]
    [XmlArray("default.items")]
    [XmlArrayItem("set", Type = typeof(MetaSetDto))]
    [XmlArrayItem("object", Type = typeof(MetaObjectDto))]
    [XmlArrayItem("scalar", Type = typeof(MetaScalarDto))]
    [XmlArrayItem("word", Type = typeof(ScriptwordDto))]
    public List<MetaDataDto> DefaultItems { get; set; }

    /// <summary>
    /// Gets or sets the aliases of the entry.
    /// </summary>
    [JsonPropertyName("aliases")]
    [XmlArray("aliases")]
    [XmlArrayItem("add")]
    public List<string> Aliases { get; set; }

    /// <summary>
    /// Gets or sets the available itemization modes of this instance.
    /// </summary>
    [JsonPropertyName("data.modes")]
    [XmlArray("data.modes")]
    [XmlArrayItem("add")]
    public List<DataMode> AvailableDataModes { get; set; }

    /// <summary>
    /// Gets or sets the minimum item number of this instance.
    /// </summary>
    [JsonPropertyName("items.minNumber")]
    [XmlElement("items.minNumber")]
    [DefaultValue(null)]
    public int? MinDataItemNumber { get; set; }

    /// <summary>
    /// Gets a value indicating whether <see cref="MinDataItemNumber"/> should be serialized in XML.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool MinDataItemNumberSpecified => MinDataItemNumber is not null;

    /// <summary>
    /// Gets or sets the maximum item number of this instance.
    /// </summary>
    [JsonPropertyName("items.maxNumber")]
    [XmlElement("items.maxNumber")]
    [DefaultValue(null)]
    public int? MaxDataItemNumber { get; set; }

    /// <summary>
    /// Gets a value indicating whether <see cref="MaxDataItemNumber"/> should be serialized in XML.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool MaxDataItemNumberSpecified => MaxDataItemNumber is not null;

    /// <summary>
    /// Gets or sets a value indicating whether this instance can be allocated.
    /// </summary>
    [JsonPropertyName("isAllocatable")]
    [XmlElement("isAllocatable")]
    [DefaultValue(null)]
    public bool? IsAllocatable { get; set; }

    /// <summary>
    /// Gets a value indicating whether <see cref="IsAllocatable"/> should be serialized in XML.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool IsAllocatableSpecified => IsAllocatable is not null;

    /// <summary>
    /// Gets or sets a value indicating whether this instance is static.
    /// </summary>
    [JsonPropertyName("isStatic")]
    [XmlElement("isStatic")]
    [DefaultValue(null)]
    public bool? IsStatic { get; set; }

    /// <summary>
    /// Gets a value indicating whether <see cref="IsStatic"/> should be serialized in XML.
    /// </summary>
    [NotMapped]
    [JsonIgnore]
    [XmlIgnore]
    public bool IsStaticSpecified => IsStatic is not null;

    /// <summary>
    /// Gets or sets the display label of this instance.
    /// </summary>
    [JsonPropertyName("label")]
    [XmlElement("label")]
    public string Label { get; set; }

    /// <summary>
    /// Gets or sets the accessibility level of this instance.
    /// </summary>
    [JsonPropertyName("accessibility.level")]
    [XmlElement("accessibility.level")]
    [DefaultValue(AccessibilityLevels.Public)]
    public AccessibilityLevels AccessibilityLevel { get; set; } = AccessibilityLevels.Public;

    /// <summary>
    /// Gets or sets the inheritance level of this instance.
    /// </summary>
    [JsonPropertyName("inheritance.level")]
    [XmlElement("inheritance.level")]
    [DefaultValue(InheritanceLevels.None)]
    public InheritanceLevels InheritanceLevel { get; set; } = InheritanceLevels.None;
}