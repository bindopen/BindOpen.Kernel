namespace BindOpen.Hosting;

/// <summary>
/// This interface defines a hosted item.
/// </summary>
public interface IBdoHosted
{
    // Execution ---------------------------------

    /// <summary>
    /// The host of the instance.
    /// </summary>
    IBdoHost Host { get; }
}