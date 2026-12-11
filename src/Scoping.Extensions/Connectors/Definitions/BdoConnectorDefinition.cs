using BindOpen.Data;
using BindOpen.Data.Stores;
using BindOpen.Scoping.Entities;

namespace BindOpen.Scoping.Connectors;

/// <summary>
/// This class represents a DTO connector definition.
/// </summary>
/// <remarks>
/// Instantiates a new instance of the ConnectorDefinition class.
/// </remarks>
/// <param name="name">The name to consider.</param>
/// <param name="extensionDefinition">The extensition definition to consider.</param>
public class BdoConnectorDefinition(
    string name,
    IBdoPackageDefinition extensionDefinition) : BdoEntityDefinition(name, extensionDefinition, "connectorDef_"),
    IBdoConnectorDefinition
{
    // --------------------------------------------------
    // PROPERTIES
    // --------------------------------------------------

    #region Properties

    /// <summary>
    /// Data source kind of this instance.
    /// </summary>
    public DatasourceKind DatasourceKind { get; set; } = DatasourceKind.None;

    #endregion
    #region Constructors

    #endregion

    // ------------------------------------------
    // ACCESSORS
    // ------------------------------------------

    #region Accessors

    /// <summary>
    /// Returns the key of this instance.
    /// </summary>
    /// <returns></returns>
    public override string Key()
    {
        return UniqueName;
    }

    #endregion
}
