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
/// <param name="extensionDefinition">The extension definition to consider.</param>
public class BdoConnectorDefinition(
    string name,
    IBdoPackageDefinition extensionDefinition) : BdoEntityDefinition(name, extensionDefinition, "connectorDef_"),
    IBdoConnectorDefinition
{
    /// <summary>
    /// Data source kind of this instance.
    /// </summary>
    public DatasourceKind DatasourceKind { get; set; } = DatasourceKind.None;

    /// <summary>
    /// Returns the key of this instance.
    /// </summary>
    /// <returns></returns>
    public override string Key()
    {
        return UniqueName;
    }
}
