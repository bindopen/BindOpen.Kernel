using BindOpen.Data.Assemblies;
using BindOpen.Data.Objects;
using System;

namespace BindOpen.Scoping.Entities;

/// <summary>
/// This class represents the entity definition.
/// </summary>
/// <remarks>
/// Instantiates a new instance of the BdoEntityDefinition class.
/// </remarks>
/// <param name="name">The name to consider.</param>
/// <param name="extensionDefinition">The extension definition to consider.</param>
public class BdoEntityDefinition(
    string name,
    IBdoPackageDefinition extensionDefinition,
    string prefix = "entityDef_") : BdoExtensionDefinition(name, prefix, extensionDefinition),
    IBdoEntityDefinition
{
    // --------------------------------------------------
    // PROPERTIES
    // --------------------------------------------------

    #region Properties

    /// <summary>
    /// The class reference of this instance.
    /// </summary>
    public IBdoClassReference ClassReference { get; set; }

    /// <summary>
    /// The runtime type of this instance.
    /// </summary>
    public Type RuntimeType { get; set; }

    /// <summary>
    /// The viewer dictionary of this instance.
    /// </summary>
    public IBdoDictionary<string> ViewerDictionary { get; set; }

    #endregion

    // --------------------------------------------------
    // ACCESSORS
    // --------------------------------------------------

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
