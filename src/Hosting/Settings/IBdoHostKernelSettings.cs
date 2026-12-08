namespace BindOpen.Hosting.Settings;

/// <summary>
/// This interface defines the kernel settings of a BindOpen host.
/// </summary>
public interface IBdoHostKernelSettings
{
    /// <summary>
    /// Gets or sets the name of the application instance.
    /// </summary>
    string ApplicationInstanceName { get; set; }

    /// <summary>
    /// Gets or sets the path of the library folder.
    /// </summary>
    string LibraryFolderPath { get; set; }

    /// <summary>
    /// Gets or sets the number of days after which log files expire.
    /// </summary>
    int LoggingExpirationDayNumber { get; set; }

    /// <summary>
    /// Gets or sets the name of the log file.
    /// </summary>
    string LoggingFileName { get; set; }

    /// <summary>
    /// Gets or sets the path of the logging folder.
    /// </summary>
    string LoggingFolderPath { get; set; }
}