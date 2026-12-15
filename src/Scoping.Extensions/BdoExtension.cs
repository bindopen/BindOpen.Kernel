using BindOpen.Data.Fluent;
using BindOpen.Data.Objects;

namespace BindOpen.Scoping;

/// <summary>
/// This class represents a BindOpen extension item config.
/// </summary>
public abstract class BdoExtension : BdoObject, IBdoExtension
{
    /// <summary>
    /// Instantiates a new instance of the BdoExtension class.
    /// </summary>
    protected BdoExtension() : base()
    {
        this.WithId();
    }

    // -----------------------------------------------
    // IBdoExtension
    // -----------------------------------------------

    #region IBdoExtension

    /// <summary>
    /// The config of this instance.
    /// </summary>
    public string DefinitionUniqueName { get; set; }

    /// <summary>
    /// The extension kind of this instance.
    /// </summary>
    public BdoExtensionKinds ExtensionKind { get; set; }

    #endregion

    // ------------------------------------------
    // IIdentified Implementation
    // ------------------------------------------

    #region IIdentified

    /// <summary>
    /// The identifier of this instance.
    /// </summary>
    public string Identifier { get; set; }

    #endregion
}
