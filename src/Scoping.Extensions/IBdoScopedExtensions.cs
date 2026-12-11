namespace BindOpen.Scoping;

/// <summary>
/// This static class provides methods to create extension items.
/// </summary>
public static class IBdoScopedExtensions
{
    /// <summary>
    /// Creates a new scoped instance in the specified scope.
    /// </summary>
    /// <typeparam name="T">The type of the scoped instance to create.</typeparam>
    /// <param name="scope">The scope in which the instance is created.</param>
    /// <returns>Returns the newly created scoped instance.</returns>
    public static T CreateScoped<T>(
        this IBdoScope scope)
        where T : IBdoScoped, new()
    {
        T scoped = default;

        if (scope != null)
        {
            scoped = new()
            {
                Scope = scope
            };
        }

        return scoped;
    }
}
