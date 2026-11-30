using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Scoping.Entities
{
    /// <summary>
    /// This class represents an entity dictionary database entity.
    /// </summary>
    public class EntityDictionaryDb : TBdoExtensionDictionaryDb<EntityDefinitionDb>
    {
        // ------------------------------------------
        // PROPERTIES
        // ------------------------------------------

        #region Properties

        /// <summary>
        /// The entity definitions stored by this instance.
        /// </summary>
        [ForeignKey("ExtensionDefinitionId")]
        [JsonPropertyName("definitions")]
        [XmlArray("definitions")]
        [XmlArrayItem("add.definition")]
        public List<EntityDefinitionDb> Definitions { get; set; }

        #endregion

        // ------------------------------------------
        // CONSTRUCTORS
        // ------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of the EntityDictionaryDb class.
        /// </summary>
        public EntityDictionaryDb()
        {
        }

        #endregion
    }
}
