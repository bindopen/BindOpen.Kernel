using BindOpen.Logging;

namespace BindOpen.Data
{
    /// <summary>
    /// This interface defines a reparaible object.
    /// </summary>
    public interface IRepairable
    {
        /// <summary>
        /// Repais this object.
        /// </summary>
        /// <param name="areas">The areas of reperation.</param>
        /// <param name="updateModes">The update modes to consider.</param>
        /// <param name="log">The BindOpen log used for tracking.</param>
        /// <returns></returns>
        void Repair(string[] areas = null, UpdateModes[] updateModes = null, IBdoLog log = null);
    }
}