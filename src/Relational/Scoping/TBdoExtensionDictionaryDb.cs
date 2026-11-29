using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BindOpen.Scoping
{
    /// <summary>
    /// This class represents a generic BindOpen extension dictionary.
    /// </summary>
    /// <typeparam name="T">The class of extension item definition to consider.</typeparam>
    public class TBdoExtensionDictionaryDb<T> : IBdoDb where T : ExtensionDefinitionDb
    {
        // ------------------------------------------
        // PROPERTIES
        // ------------------------------------------

        #region Properties

        /// <summary>
        /// The identifier of this instance.
        /// </summary>
        [Key]
        [Column("ExtensionDictionaryId")]
        public string Identifier { get; set; }

        /// <summary>
        /// The creation date of this instance.
        /// </summary>
        public DateTime CreationDate { get; set; }

        /// <summary>
        /// The last modification date of this instance.
        /// </summary>
        public DateTime LastModificationDate { get; set; }

        /// <summary>
        /// The ID of the package this instance belongs to.
        /// </summary>
        public string LibraryId { get; set; }

        /// <summary>
        /// The name of the package this instance belongs to.
        /// </summary>
        public string LibraryName { get; set; }

        #endregion

        // ------------------------------------------
        // CONSTRUCTORS
        // ------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of the TBdoExtensionDictionaryDb class.
        /// </summary>
        public TBdoExtensionDictionaryDb()
        {
        }

        #endregion
    }
}
