using BindOpen.Data.Meta;

namespace BindOpen.Data.Fluent;

/// <summary>
/// This class provides extension methods for IBdoMetaData to facilitate 
/// fluent data population and schema-based group validation.
/// </summary>
public static partial class MetaFluentExtensions
{
    /// <summary>
    /// Sets the data of the specified metadata element and returns it.
    /// </summary>
    /// <typeparam name="T">The type of metadata.</typeparam>
    /// <param name="meta">The metadata element to update.</param>
    /// <param name="obj">The data object to assign.</param>
    /// <returns>Returns the metadata instance for fluent chaining.</returns>
    public static T WithData<T>(
        this T meta,
        object obj)
        where T : IBdoMetaData
    {
        meta?.SetData(obj);

        return meta;
    }
}