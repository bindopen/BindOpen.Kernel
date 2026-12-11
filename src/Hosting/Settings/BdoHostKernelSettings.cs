using BindOpen.Data;
using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;

namespace BindOpen.Hosting.Settings;

/// <summary>
/// This class represents the kernel settings of a BindOpen host.
/// </summary>
public class BdoHostKernelSettings : BdoObject, IBdoHostKernelSettings
{
    // -------------------------------------------------------
    // PROPERTIES
    // -------------------------------------------------------

    #region Properties

    /// <summary>
    /// Gets or sets the name of the application instance.
    /// </summary>
    [BdoProperty(Name = "applicationInstanceName")]
    public string ApplicationInstanceName { get; set; }

    /// <summary>
    /// Gets or sets the path of the library folder.
    /// </summary>
    [BdoProperty(Name = "library.folderPath")]
    public string LibraryFolderPath { get; set; } = (@".\" + BdoDefaultHostPaths.__DefaultLibraryFolderPath).ToPath();

    /// <summary>
    /// Gets or sets the path of the logging folder.
    /// </summary>
    [BdoProperty(Name = "logging/folderPath")]
    public string LoggingFolderPath { get; set; }

    /// <summary>
    /// Gets or sets the name of the log file.
    /// </summary>
    [BdoProperty(Name = "logging/fileName")]
    public string LoggingFileName { get; set; }

    /// <summary>
    /// Gets or sets the number of days after which log files expire.
    /// </summary>
    [BdoProperty(Name = "logging/expirationDayNumber")]
    public int LoggingExpirationDayNumber { get; set; }

    #endregion

    // -------------------------------------------------------------
    // CONSTRUCTORS
    // -------------------------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the <see cref="BdoHostKernelSettings"/> class.
    /// </summary>
    public BdoHostKernelSettings()
        : base()
    {
    }

    #endregion
}
