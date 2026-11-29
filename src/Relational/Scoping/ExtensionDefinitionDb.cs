using BindOpen.Data.Schema;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Scoping
{
    /// <summary>
    /// This class represents the definition of BindOpen extension item.
    /// </summary>
    public abstract class ExtensionDefinitionDb : DefinitionDb
    {
        // --------------------------------------------------
        // PROPERTIES
        // --------------------------------------------------

        #region Properties

        /// <summary>
        /// The index of this instance.
        /// </summary>
        [JsonPropertyName("index")]
        [XmlAttribute("index")]
        public int Index { get; set; } = -1;

        /// <summary>
        /// The URI of the image representing this instance.
        /// </summary>
        [JsonPropertyName("imageUri")]
        [XmlElement("imageUri")]
        public string ImageUri { get; set; }

        /// <summary>
        /// Indicates whether this instance is editable.
        /// </summary>
        [JsonPropertyName("isEditable")]
        [XmlElement("isEditable")]
        [DefaultValue(true)]
        public bool IsEditable { get; set; } = true;

        /// <summary>
        /// Indicates whether this instance is indexed.
        /// </summary>
        [JsonPropertyName("isIndexed")]
        [XmlElement("isIndexed")]
        [DefaultValue(true)]
        public bool IsIndexed { get; set; } = true;

        /// <summary>
        /// The groups this instance belongs to.
        /// </summary>
        [NotMapped]
        [JsonPropertyName("groups")]
        [XmlArray("groups")]
        [XmlArrayItem("group")]
        public List<ExtensionGroupDb> Groups { get; set; }

        #endregion

        // --------------------------------------------------
        // CONSTRUCTORS
        // --------------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of the ExtensionDefinitionDb class.
        /// </summary>
        protected ExtensionDefinitionDb()
        {
        }
    }

    #endregion
}

