using BindOpen.Data;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BindOpen.Scoping
{
    /// <summary>
    /// This class represents the group of BindOpen extension items.
    /// </summary>
    public class ExtensionGroupDb : IBdoDb
    {
        // ------------------------------------------
        // PROPERTIES
        // ------------------------------------------

        #region Properties

        /// <summary>
        /// The identifier of this instance.
        /// </summary>
        [Key]
        [Column("ExtensionGroupId")]
        public string Identifier { get; set; }

        /// <summary>
        /// The description of this instance.
        /// </summary>
        [ForeignKey(nameof(DescriptionStringDictionaryId))]
        public StringDictionaryDb Description { get; set; }

        /// <summary>
        /// The ID of the string dictionary entry storing the description.
        /// </summary>
        public string DescriptionStringDictionaryId { get; set; }

        /// <summary>
        /// Sub groups of this instance.
        /// </summary>
        public List<ExtensionGroupDb> SubGroups { get; set; }

        /// <summary>
        /// Super groups of this instance.
        /// </summary>
        [NotMapped]
        public List<ExtensionGroupDb> Supers { get; set; }

        /// <summary>
        /// Extension definitions belonging to this instance.
        /// </summary>
        [NotMapped]
        public List<ExtensionDefinitionDb> Definitions { get; set; }

        #endregion

        // ------------------------------------------
        // CONSTRUCTORS
        // ------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of the ExtensionGroupDb class.
        /// </summary>
        public ExtensionGroupDb()
        {
        }

        #endregion
    }
}