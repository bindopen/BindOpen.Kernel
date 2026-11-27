using BindOpen.Data.Assemblies;
using BindOpen.Data.Schema;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Meta
{
    /// <summary>
    /// This class represents a data element.
    /// </summary>
    public class MetaDataDb : IBdoDb, IIdentified
    {
        // --------------------------------------------------
        // PROPERTIES
        // --------------------------------------------------

        #region Properties

        /// <summary>
        /// ID of this instance.
        /// </summary>
        [Key]
        [Column("MetaDataId")]
        public string Identifier { get; set; }

        /// <summary>
        /// The kind of this instance.
        /// </summary>
        public BdoMetaDataKind Kind { get; set; } = BdoMetaDataKind.None;

        /// <summary>
        /// The parent identifier of this instance.
        /// </summary>
        public string ParentId { get; set; }

        /// <summary>
        /// The parent data element of this instance.
        /// </summary>
        [ForeignKey(nameof(ParentId))]
        public MetaDataDb Parent { get; set; }

        /// <summary>
        /// The meta parent identifier of this instance.
        /// </summary>
        public string MetaParentId { get; set; }

        /// <summary>
        /// The meta parent data element of this instance.
        /// </summary>
        [ForeignKey(nameof(MetaParentId))]
        public MetaDataDb MetaParent { get; set; }

        /// <summary>
        /// The name of this instance.
        /// </summary>
        public string Name { get; set; }

        // IIndexedDataItem -------------------------------

        /// <summary>
        /// The index of this instance.
        /// </summary>
        public int? Index { get; set; }

        // Items

        /// <summary>
        /// The associated reference entity of this instance.
        /// </summary>
        public ReferenceDb Reference { get; set; }

        /// <summary>
        /// The associated schema entity of this instance.
        /// </summary>
        [ForeignKey(nameof(SchemaId))]
        public SchemaDb Schema { get; set; }

        /// <summary>
        /// The identifier of the associated schema entity.
        /// </summary>
        [JsonIgnore]
        [XmlIgnore]
        public string SchemaId { get; set; }

        /// <summary>
        /// The value type of this instance.
        /// </summary>
        public DataValueTypes ValueType { get; set; } = DataValueTypes.Any;

        /// <summary>
        /// The unique definition name of this instance.
        /// </summary>
        public string DefinitionUniqueName { get; set; }

        /// <summary>
        /// The associated class reference entity of this instance.
        /// </summary>
        public ClassReferenceDb ClassReference { get; set; }

        /// <summary>
        /// The sets that include this instance.
        /// </summary>
        public List<MetaSetDb> Sets { get; set; }

        // Node ------------------------

        /// <summary>
        /// The child data elements of this instance.
        /// </summary>
        [NotMapped]
        public List<MetaDataDb> MetaItems { get; set; }

        // Object ------------------------

        // Scalar ------------------------

        /// <summary>
        /// The stored values of this instance.
        /// </summary>
        public List<string> Items { get; set; }

        #endregion

        // --------------------------------------------------
        // CONSTRUCTORS
        // --------------------------------------------------

        #region Constructors

        /// <summary>
        /// Initializes a new database entity data element.
        /// </summary>
        public MetaDataDb()
        {
        }

        #endregion
    }
}
