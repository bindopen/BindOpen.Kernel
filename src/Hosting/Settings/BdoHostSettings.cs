using BindOpen.Data.Meta;

namespace BindOpen.Hosting.Settings;

/// <summary>
/// This class represents the settings of a BindOpen host.
/// </summary>
public class BdoHostSettings : TBdoMetaWrapper<BdoConfiguration>, IBdoSettings
{        
    // -------------------------------------------------------
    // PROPERTIES
    // -------------------------------------------------------

    #region Properties

    /// <summary>
    /// Gets or sets the kernel settings of the host.
    /// </summary>
    public IBdoHostKernelSettings Kernel { get => KernelSettings; set { KernelSettings = value as BdoHostKernelSettings; } }

    /// <summary>
    /// Gets or sets the kernel settings of the host.
    /// </summary>
    [BdoProperty(Name = "kernel", Reference = "^$kernel/bdo")]
    public BdoHostKernelSettings KernelSettings { get; set; } = new BdoHostKernelSettings();

    #endregion

    // -------------------------------------------------------------
    // CONSTRUCTORS
    // -------------------------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the <see cref="BdoHostSettings"/> class.
    /// </summary>
    public BdoHostSettings() : base()
    {
    }

    #endregion
}
