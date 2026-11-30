using BindOpen.Data.Meta;

namespace BindOpen.Hosting.Settings;

/// <summary>
/// This interface defines the settings of a BindOpen host.
/// </summary>
public interface IBdoSettings : IBdoMetaWrapper
{
    /// <summary>
    /// Gets or sets the kernel settings of the host.
    /// </summary>
    IBdoHostKernelSettings Kernel { get; set; }
}