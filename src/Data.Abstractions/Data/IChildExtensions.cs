using BindOpen.Data.Helpers;

namespace BindOpen.Data;

/// <summary>
/// This static class provides extension methods for the IChild interface.
/// </summary>
public static class IChildExtensions
{
    /// <summary>
    /// Returns the root of the specified child by climbing up the parent chain.
    /// </summary>
    /// <typeparam name="T">The type of the referenced object.</typeparam>
    /// <param name="child">The child to consider.</param>
    /// <param name="levelMax">The maximum recursion level to prevent infinite loops.</param>
    /// <returns>Returns the highest parent in the tree, or the child itself if no parent exists.</returns>
    public static T Root<T>(
        this IChild<T> child,
        int levelMax = 50)
        where T : IReferenced
    {
        if (child != null && levelMax > 0)
        {
            if (child.Parent == null)
            {
                return child.As<T>();
            }
            else if (child.Parent is IChild<T> tree)
            {
                return tree.Root(--levelMax);
            }
        }

        return default;
    }

    /// <summary>
    /// Calculates the depth level of the specified child within its tree.
    /// </summary>
    /// <typeparam name="T">The type of the referenced object.</typeparam>
    /// <param name="child">The child to analyze.</param>
    /// <returns>Returns 0 if the child is at the root level, otherwise returns the distance from the root.</returns>
    public static int Level<T>(this IChild<T> child)
        where T : IReferenced
    {
        if (child != null)
        {
            // If the parent is a child node, add 1 to its level
            if (child.Parent is IChild<T> parentChild)
            {
                return parentChild.Level() + 1;
            }

            // If parent exists but is the root (not a IChild), level is 1
            return 1;
        }

        return 0;
    }
}