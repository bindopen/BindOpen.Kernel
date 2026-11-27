using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Data.Meta
{
    /// <summary>
    /// This class represents a scalar metadata item, holding a single value or a collection of values.
    /// </summary>
    [XmlType("MetaScalar", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel")]
    [XmlRoot(ElementName = "scalar", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel", IsNullable = false)]
    public class MetaScalarDto : MetaDataDto
    {
        // --------------------------------------------------
        // PROPERTIES
        // --------------------------------------------------

        #region Properties

        /// <summary>
        /// The single value of this instance.
        /// </summary>
        [NotMapped]
        [JsonPropertyName("item")]
        [XmlText()]
        public string Item { get; set; }

        /// <summary>
        /// The collection of values of this instance.
        /// </summary>
        [JsonPropertyName("items")]
        [XmlArray("items")]
        [XmlArrayItem("add")]
        public List<string> Items { get; set; }

        /// <summary>
        /// Indicates whether the <see cref="Items"/> property is set.
        /// </summary>
        [JsonIgnore]
        [XmlIgnore]
        public bool ItemsSpecified => Items?.Count > 0;

        #endregion

        // --------------------------------------------------
        // CONSTRUCTORS
        // --------------------------------------------------

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MetaScalarDto"/> class.
        /// </summary>
        public MetaScalarDto()
        {
        }

        #endregion
    }
}
