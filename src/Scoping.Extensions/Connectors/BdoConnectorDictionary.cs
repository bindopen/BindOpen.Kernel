namespace BindOpen.Scoping.Connectors;

/// <summary>
/// This class represents a DTO connector dico.
/// </summary>
public class BdoConnectorDictionary : BdoExtensionDictionary<IBdoConnectorDefinition>, IBdoConnectorDictionary
{
    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the BdoConnectorDictionary class.
    /// </summary>
    public BdoConnectorDictionary() : base()
    {
    }

    #endregion
}
