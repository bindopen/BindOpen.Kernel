using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BindOpen.Scoping.Tasks
{
    /// <summary>
    /// This class represents a task dictionary database entity.
    /// </summary>
    public class TaskDictionaryDb : TBdoExtensionDictionaryDb<TaskDefinitionDb>
    {
        // ------------------------------------------
        // PROPERTIES
        // ------------------------------------------

        #region Properties

        /// <summary>
        /// The task definitions stored by this instance.
        /// </summary>
        [ForeignKey("ExtensionDefinitionId")]
        public List<TaskDefinitionDb> Definitions { get; set; }

        #endregion

        // ------------------------------------------
        // CONSTRUCTORS
        // ------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of the TaskDictionaryDb class.
        /// </summary>
        public TaskDictionaryDb()
        {
        }

        #endregion
    }
}
