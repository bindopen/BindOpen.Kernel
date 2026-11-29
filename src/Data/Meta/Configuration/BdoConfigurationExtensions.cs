namespace BindOpen.Data.Meta
{
    /// <summary>
    /// 
    /// </summary>
    public static partial class BdoConfigurationExtensions
    {
        /// <summary>
        /// Sets the children of the specified parent configuration.
        /// </summary>
        /// <param name="parent">The parent configuration to configure.</param>
        /// <param name="children">The children to set.</param>
        /// <typeparam name="T">The type of the parent configuration.</typeparam>
        /// <returns>Returns the specified parent configuration.</returns>
        public static T WithChildren<T>(this T parent, params IBdoConfiguration[] children) where T : IBdoConfiguration
        {
            return parent.WithChildren<T, IBdoConfiguration>(children);
        }

        /// <summary>
        /// Adds the specified children to the specified parent configuration.
        /// </summary>
        /// <param name="parent">The parent configuration to configure.</param>
        /// <param name="children">The children to add.</param>
        /// <typeparam name="T">The type of the parent configuration.</typeparam>
        /// <returns>Returns the specified parent configuration.</returns>
        public static T AddChildren<T>(this T parent, params IBdoConfiguration[] children) where T : IBdoConfiguration
        {
            return parent.AddChildren<T, IBdoConfiguration>(children);
        }
    }
}