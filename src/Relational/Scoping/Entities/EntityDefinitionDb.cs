using BindOpen.Data.Assemblies;
using BindOpen.Data.Meta;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BindOpen.Scoping.Entities
{
    /// <summary>
    /// This class represents an entity definition database entity.
    /// </summary>
    public class EntityDefinitionDb : ExtensionDefinitionDb
    {
        // --------------------------------------------------
        // PROPERTIES
        // --------------------------------------------------

        #region Properties

        /// <summary>
        /// The item class represented by this instance.
        /// </summary>
        [ForeignKey("ItemClassId")]
        public ClassReferenceDb ItemClass { get; set; }

        /// <summary>
        /// The ID of the class reference of the item class.
        /// </summary>
        public string ItemClassId { get; set; }

        /// <summary>
        /// The fully qualified name of the viewer class.
        /// </summary>
        public string ViewerClass { get; set; }

        /// <summary>
        /// The output specification of this instance.
        /// </summary>
        [ForeignKey("MetaDataId")]
        public List<MetaDataDb> OutputSpecification { get; set; }

        #endregion

        // --------------------------------------------------
        // CONSTRUCTORS
        // --------------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of the EntityDefinitionDb class.
        /// </summary>
        public EntityDefinitionDb()
        {
        }

        #endregion
    }
}
