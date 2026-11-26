using BindOpen.Logging;

namespace BindOpen.Data
{
    /// <summary>
    /// This interface defines an object that be checked.
    /// </summary>
    public interface ICheckable
    {
        /// <summary>
        /// Cheks this object.
        /// </summary>
        /// <param name="isExistenceChecked">Indicates whether the existence of the object must be checked.</param>
        /// <param name="areas">The areas of checking.</param>
        /// <param name="log">The BindOpen log used for tracking.</param>
        /// <returns></returns>
        void Check(bool isExistenceChecked = true, string[] areas = null, IBdoLog log = null);
    }
}