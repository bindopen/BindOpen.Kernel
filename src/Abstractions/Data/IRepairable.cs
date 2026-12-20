using BindOpen.Data.Meta;
using BindOpen.Logging.Logs;
namespace BindOpen.Data;

/// <summary>
/// This interface defines a repairable object.
/// </summary>
public interface IRepairable
{
    /// <summary>
    /// Repairs this object.
    /// </summary>
    /// <param name="areas">The areas of repair.</param>
    /// <param name="updateModes">The update modes to consider.</param>
    /// <param name="log">The BindOpen log used for tracking.</param>
    void Repair(string[] areas = null, UpdateModes[] updateModes = null, IBdoLog log = null);
}
