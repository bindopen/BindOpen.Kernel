using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BindOpen.Scoping.Functions
{
    /// <summary>
    /// This class represents a function dictionary database entity.
    /// </summary>
    public class FunctionDictionaryDb : TBdoExtensionDictionaryDb<FunctionDefinitionDb>
    {
        // ------------------------------------------
        // PROPERTIES
        // ------------------------------------------

        #region Properties

        /// <summary>
        /// The fully qualified name of the function definition class.
        /// </summary>
        public string DefinitionClass { get; set; }

        /// <summary>
        /// The function definitions stored by this instance.
        /// </summary>
        [ForeignKey("ExtensionDefinitionId")]
        public List<FunctionDefinitionDb> Definitions { get; set; }

        #endregion

        // ------------------------------------------
        // CONSTRUCTORS
        // ------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of the FunctionDictionaryDb class.
        /// </summary>
        public FunctionDictionaryDb()
        {
        }

        #endregion
    }
}
