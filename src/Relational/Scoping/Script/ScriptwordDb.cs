using BindOpen.Data;
using BindOpen.Data.Meta;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Scoping.Script
{
    /// <summary>
    /// This class represents a script word database entity.
    /// </summary>
    public class ScriptwordDb : MetaDataDb
    {
        // ------------------------------------------
        // PROPERTIES
        // ------------------------------------------

        #region Properties

        /// <summary>
        /// The kind of the script token handled by this instance.
        /// </summary>
        /// <example>Script word, syntax, text...</example>
        public ScriptTokenKinds TokenKind { get; set; } = ScriptTokenKinds.None;

        // Expression ----------------------------------

        /// <summary>
        /// The script word child of this instance.
        /// </summary>
        [NotMapped]
        public ExpressionDb Expression { get; set; }

        /// <summary>
        /// The identifier of the expression associated with this instance.
        /// </summary>
        [Column("ExpressionItemId")]
        public string ExpressionIdentifier { get; set; }

        // Tree ----------------------------------

        /// <summary>
        /// The script word child of this instance.
        /// </summary>
        [ForeignKey(nameof(ChildWordId))]
        public ScriptwordDb Child { get; set; }

        /// <summary>
        /// The ID of the child script word.
        /// </summary>
        [JsonIgnore]
        [XmlIgnore]
        public string ChildWordId { get; set; }

        // Expression

        /// <summary>
        /// The token text of this instance.
        /// </summary>
        public string Text { get; set; }

        #endregion

        // ------------------------------------------
        // CONSTRUCTORS
        // ------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of the ScriptwordDb class.
        /// </summary>
        public ScriptwordDb()
        {
        }

        #endregion

        /// <summary>
        /// Recalculates the parent links in the tree of child script words and returns the current instance.
        /// </summary>
        /// <returns>The current instance.</returns>
        public MetaDataDb UpdateTree()
        {
            if (Child != null)
            {
                Child.Parent = this;
                Child.UpdateTree();
            }

            return this;
        }

    }
}
