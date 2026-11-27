using System.Xml.Serialization;

namespace BindOpen.Data.Meta
{
    /// <summary>
    /// This class represents a metadata object, whose items are nested metadata sets and objects.
    /// </summary>
    [XmlType("MetaObject", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel")]
    [XmlRoot(ElementName = "object", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel", IsNullable = false)]
    public class MetaObjectDto : MetaSetDto
    {
        // --------------------------------------------------
        // CONSTRUCTORS
        // --------------------------------------------------

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MetaObjectDto"/> class.
        /// </summary>
        public MetaObjectDto()
        {
        }

        #endregion
    }
}
