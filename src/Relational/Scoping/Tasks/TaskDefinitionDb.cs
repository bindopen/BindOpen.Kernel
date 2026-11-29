using BindOpen.Data.Meta;
using System.Collections.Generic;

namespace BindOpen.Scoping.Tasks
{
    /// <summary>
    /// This class represents a task definition database entity.
    /// </summary>
    /// <seealso cref="ConfigurationDb"/>
    public class TaskDefinitionDb : ExtensionDefinitionDb
    {
        // ------------------------------------------
        // PROPERTIES
        // ------------------------------------------

        #region Properties

        /// <summary>
        /// The name of the group this task belongs to.
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Indicates whether this instance is executable.
        /// </summary>
        public bool IsExecutable { get; set; }

        /// <summary>
        /// The fully qualified name of the item class processed by this task.
        /// </summary>
        public string ItemClass { get; set; }

        /// <summary>
        /// The maximum index of this instance.
        /// </summary>
        public float MaximumIndex { get; set; } = 100;

        /// <summary>
        /// The input specification of this task.
        /// </summary>
        public List<MetaDataDb> InputSpecification { get; set; }

        /// <summary>
        /// The output specification of this task.
        /// </summary>
        public List<MetaDataDb> OutputSpecification { get; set; }

        #endregion

        // ------------------------------------------
        // CONSTRUCTORS
        // ------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of the TaskDefinitionDb class. 
        /// </summary>
        public TaskDefinitionDb()
        {
        }

        #endregion
    }
}