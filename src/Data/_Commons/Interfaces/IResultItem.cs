namespace BindOpen.Data
{
    /// <summary>
    /// This interface defines a conditional object.
    /// </summary>
    public interface IResultItem
    {
        /// <summary>
        /// Gets or sets the key of the result item.
        /// </summary>
        string Key { get; set; }

        /// <summary>
        /// Gets or sets the status of the result item.
        /// </summary>
        ResourceStatus Status { get; set; }
    }
}