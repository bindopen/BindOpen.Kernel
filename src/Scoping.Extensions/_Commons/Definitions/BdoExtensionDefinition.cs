using BindOpen.Data.Schema;

namespace BindOpen.Scoping;

/// <summary>
/// This class represents the definition of BindOpen extension item.
/// </summary>
/// <remarks>
/// Instantiates a new instance of the BdoExtensionDefinition class.
/// </remarks>
/// <param name="name">The name to consider.</param>
/// <param name="preffix">The preffix to consider.</param>
/// <param name="extensionDefinition">The extensition definition to consider.</param>
public abstract class BdoExtensionDefinition(
    string name,
    string preffix,
    IBdoPackageDefinition extensionDefinition) : BdoDefinition(name, preffix),
    IBdoExtensionDefinition
{
    // --------------------------------------------------
    // CONSTRUCTORS
    // --------------------------------------------------


    #region Constructors

    #endregion

    // --------------------------------------------------
    // IBdoExtensionDefinition Implementation
    // --------------------------------------------------

    #region IBdoExtensionDefinition

    /// <summary>
    /// The library of this instance.
    /// </summary>        
    public IBdoPackageDefinition PackageDefinition { get; set; } = extensionDefinition;

    /// <summary>
    /// The unique ID of this instance.
    /// </summary>
    public string UniqueName { get => (PackageDefinition?.Alias ?? PackageDefinition?.Name) + "$" + Name; }

    /// <summary>
    /// The identifier of the group of this instance.
    /// </summary>
    public string GroupId { get; set; }

    /// <summary>
    /// Uri of the image representing this instance.
    /// </summary>
    public string ImageUri { get; set; }

    /// <summary>
    /// Indicates whether this instance is editable.
    /// </summary>
    public bool IsEditable { get; set; } = true;

    /// <summary>
    /// Indicates whether this instance is indexed.
    /// </summary>
    public bool IsIndexed { get; set; } = false;

    /// <summary>
    /// Business library ID of this instance.
    /// </summary>
    public string LibraryId { get; set; }

    #endregion
}

