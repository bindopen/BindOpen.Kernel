using BindOpen.Data.Assemblies;
using BindOpen.Data.Schema;
using BindOpen.Scoping.Script;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml;
using System.Xml.Serialization;

namespace BindOpen.Data.Meta
{
    /// <summary>
    /// This abstract class represents a metadata item.
    /// Derived types include <see cref="MetaSetDto"/>, <see cref="MetaObjectDto"/>, <see cref="MetaScalarDto"/> and <see cref="ScriptwordDto"/>.
    /// </summary>
    [XmlType("MetaData", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel")]
    [XmlInclude(typeof(MetaSetDto))]
    [XmlInclude(typeof(MetaObjectDto))]
    [XmlInclude(typeof(MetaScalarDto))]
    [XmlInclude(typeof(ScriptwordDto))]
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "metaKind")]
    [JsonDerivedType(typeof(MetaSetDto), "Set")]
    [JsonDerivedType(typeof(MetaObjectDto), "Object")]
    [JsonDerivedType(typeof(MetaScalarDto), "Scalar")]
    [JsonDerivedType(typeof(ScriptwordDto), "Scripword")]
    public abstract class MetaDataDto : IBdoDto, IIdentified
    {
        // --------------------------------------------------
        // PROPERTIES
        // --------------------------------------------------

        #region Properties

        /// <summary>
        /// The unique identifier of this instance.
        /// </summary>
        [JsonPropertyName("id")]
        [XmlAttribute("id")]
        public string Identifier { get; set; }

        /// <summary>
        /// The name of this instance.
        /// </summary>
        [JsonPropertyName("name")]
        [XmlAttribute("name")]
        [DefaultValue(null)]
        public string Name { get; set; }

        // IIndexedDataItem -------------------------------

        /// <summary>
        /// The index of this instance.
        /// </summary>
        [JsonPropertyName("index")]
        [XmlElement("index")]
        public int? Index { get; set; }

        /// <summary>
        /// Indicates whether the <see cref="Index"/> property is set.
        /// </summary>
        [NotMapped]
        [JsonIgnore()]
        [XmlIgnore()]
        public bool IndexSpecified => Index != null;

        // Items

        /// <summary>
        /// The reference to the data item this instance points to.
        /// </summary>
        [JsonPropertyName("ref")]
        [XmlElement("ref")]
        public ReferenceDto Reference { get; set; }

        /// <summary>
        /// The schema applied to this instance.
        /// </summary>
        [JsonPropertyName("schema")]
        [XmlElement("schema")]
        public SchemaDto Schema { get; set; }

        /// <summary>
        /// The value type of this instance, as defined by <see cref="DataValueTypes"/>.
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

        #endregion

        // --------------------------------------------------
        // CONSTRUCTORS
        // --------------------------------------------------

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MetaDataDto"/> class.
        /// </summary>
        public MetaDataDto()
        {
        }

        #endregion
    }
}
