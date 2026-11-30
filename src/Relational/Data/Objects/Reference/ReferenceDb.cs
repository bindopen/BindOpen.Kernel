using BindOpen.Data.Meta;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BindOpen.Data
{
    /// <summary>
    /// This class represents a reference database entity.
    /// </summary>
    public class ReferenceDb : IBdoDb
    {
        // ------------------------------------------
        // PROPERTIES
        // ------------------------------------------

        #region Properties

        /// <summary>
        /// The unique identifier of this instance.
        /// </summary>
        [Key]
        [Column("ItemId")]
        public string Identifier { get; set; }

        /// <summary>
        /// The kind of this instance.
        /// </summary>
        [DefaultValue(BdoReferenceKind.Expression)]
        public BdoReferenceKind Kind { get; set; } = BdoReferenceKind.Expression;

        /// <summary>
        /// The associated expression entity.
        /// </summary>
        [ForeignKey(nameof(ExpressionId))]
        public ExpressionDb Expression { get; set; }

        /// <summary>
        /// The identifier of the associated expression entity.
        /// </summary>
        public string ExpressionId { get; set; }

        /// <summary>
        /// The associated meta data entity.
        /// </summary>
        [ForeignKey(nameof(MetaDataId))]
        public MetaDataDb MetaData { get; set; }

        /// <summary>
        /// The identifier of the associated meta data entity.
        /// </summary>
        public string MetaDataId { get; set; }

        #endregion

        // ------------------------------------------
        // CONSTRUCTORS
        // ------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of ReferenceDb class.
        /// </summary>
        public ReferenceDb()
        {
        }

        #endregion
    }
}