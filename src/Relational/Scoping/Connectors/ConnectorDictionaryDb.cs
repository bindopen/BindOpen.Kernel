using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BindOpen.Scoping.Connectors
{
    /// <summary>
    /// This class represents a connector dictionary database entity.
    /// </summary>
    public class ConnectorDictionaryDb : TBdoExtensionDictionaryDb<ConnectorDefinitionDb>
    {
        // ------------------------------------------
        // PROPERTIES
        // ------------------------------------------

        #region Properties

        /// <summary>
        /// The connector definitions stored by this instance.
        /// </summary>
        [ForeignKey("ExtensionDictionaryId")]
        public List<ConnectorDefinitionDb> Definitions { get; set; }

        #endregion

        // ------------------------------------------
        // CONSTRUCTORS
        // ------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of the ConnectorDictionaryDb class.
        /// </summary>
        public ConnectorDictionaryDb() : base()
        {
        }

        #endregion
    }
}
