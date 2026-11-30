using BindOpen.Data.Assemblies;
using BindOpen.Data.Meta;

namespace BindOpen.Data.Stores
{
    /// <summary>
    /// This class represents a data source.
    /// </summary>
    public class BdoDatasource : TBdoMetaWrapper<BdoMetaSet>, IBdoDatasource
    {
        // ------------------------------------------
        // PROPERTIES
        // ------------------------------------------

        #region Properties

        /// <summary>
        /// The name of this data source.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The data type of the items managed by this data source.
        /// </summary>
        public IBdoDataType DataType { get; set; }

        /// <summary>
        /// The kind of this data source.
        /// </summary>
        [BdoProperty("datasourceKind")]
        public DatasourceKind DatasourceKind { get; set; }

        /// <summary>
        /// The connection string of this data source.
        /// </summary>
        [BdoProperty("connectionString")]
        public string ConnectionString { get; set; }

        /// <summary>
        /// The detail of this data source.
        /// </summary>
        public new IBdoMetaSet Detail
        {
            get => base.Detail;
            set
            {
                base.Detail = value as BdoMetaSet;
            }
        }

        #endregion

        // ------------------------------------------
        // CONSTRUCTORS
        // ------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of the BdoDatasource class.
        /// </summary>
        public BdoDatasource() : base()
        {
        }

        #endregion

        /// <summary>
        /// Returns the key of this instance.
        /// </summary>
        /// <returns></returns>
        public override string Key()
        {
            return Name;
        }

    }
}
