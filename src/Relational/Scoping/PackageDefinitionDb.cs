using BindOpen.Data;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BindOpen.Scoping
{
    /// <summary>
    /// This class represents the definition of a library.
    /// </summary>
    public class PackageDefinitionDb : IBdoDb
    {
        // ------------------------------------------
        // PROPERTIES
        // ------------------------------------------

        #region Properties

        /// <summary>
        /// The identifier of this instance.
        /// </summary>
        [Key]
        [Column("PackageDefinitionId")]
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
        /// Name of the group of this instance.
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Name of the assembly where the library can be loaded.
        /// </summary>
        public string AssemblyName { get; set; }

        /// <summary>
        /// The root namespace of this instance.
        /// </summary>
        public string RootNamespace { get; set; }

        /// <summary>
        /// The alias of this instance.
        /// </summary>
        public string Alias { get; set; }

        // Files -------------------------------------

        /// <summary>
        /// The file name of this instance.
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// Names of the using assembly files of this instance.
        /// </summary>
        public List<string> UsingAssemblyFileNames { get; set; }

        // Dictionary full names -------------------------------------

        /// <summary>
        /// The full names of the dictionary items indexed by this instance.
        /// </summary>
        [ForeignKey(nameof(ItemIndexFullNameDictionaryId))]
        public StringDictionaryDb ItemIndexFullNameDictionary { get; set; }

        /// <summary>
        /// The ID of the string dictionary entry storing the item index full names.
        /// </summary>
        public string ItemIndexFullNameDictionaryId { get; set; }

        #endregion

        // ------------------------------------------
        // CONSTRUCTORS
        // ------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of the PackageDefinitionDb class.
        /// </summary>
        public PackageDefinitionDb()
        {
        }

        #endregion
    }
}
