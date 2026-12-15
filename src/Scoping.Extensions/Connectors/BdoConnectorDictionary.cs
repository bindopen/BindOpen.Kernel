namespace BindOpen.Scoping.Connectors;

/// <summary>
/// This class represents a connector dictionary.
/// </summary>
public class BdoConnectorDictionary : BdoExtensionDictionary<IBdoConnectorDefinition>, IBdoConnectorDictionary
{
    /// <summary>
    /// Instantiates a new instance of the BdoConnectorDictionary class.
    /// </summary>
    public BdoConnectorDictionary() : base()
    {
    }
}
