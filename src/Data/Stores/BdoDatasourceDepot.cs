namespace BindOpen.Data.Stores;

/// <summary>
/// This class represents a data source depot.
/// </summary>
public class BdoDatasourceDepot : TBdoDepot<IBdoDatasource>, IBdoDatasourceDepot
{
    /// <summary>
    /// Instantiates a new instance of the BdoDatasourceDepot class.
    /// </summary>
    public BdoDatasourceDepot() : base()
    {
    }
}
