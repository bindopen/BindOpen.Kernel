using BindOpen.Data.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data
{
    /// <summary>
    /// This interface defines an described data item.
    /// </summary>
    public static class ITParentExtensions
    {
        /// <summary>
        /// Returns the children of the given parent, optionally filtered and searched recursively.
        /// </summary>
        /// <typeparam name="T">The type of the referenced children.</typeparam>
        /// <param name="parent">The parent object.</param>
        /// <param name="filter">The optional filter to apply to the children.</param>
        /// <param name="isRecursive">Whether to search recursively through the children.</param>
        /// <returns>Returns the matching children.</returns>
        public static IEnumerable<T> Children<T>(
            this ITParent<T> parent,
            Predicate<T> filter = null,
            bool isRecursive = false)
            where T : IReferenced
        {
            var children = new List<T>();

            var parentChildren = parent?._Children;
            if (parentChildren != null)
            {
                foreach (var child in parentChildren)
                {
                    if (filter?.Invoke(child) != false)
                        children.Add(child);

                    if (isRecursive && child is ITParent<T> parentChild)
                    {
                        children.AddRange(parentChild.Children(filter, isRecursive));
                    }
                }
            }

            return children;
        }

        /// <summary>
        /// Returns the first child of the given parent matching the optional filter.
        /// </summary>
        /// <typeparam name="T">The type of the referenced children.</typeparam>
        /// <param name="parent">The parent object.</param>
        /// <param name="filter">The optional filter to apply to the children.</param>
        /// <param name="isRecursive">Whether to search recursively through the children.</param>
        /// <returns>Returns the matching child or default if not found.</returns>
        public static T Child<T>(
            this ITParent<T> parent,
            Predicate<T> filter = null,
            bool isRecursive = false)
            where T : IReferenced
        {
            var parentChildren = parent?._Children;
            if (parentChildren != null)
            {
                foreach (var child in parentChildren)
                {
                    if (filter?.Invoke(child) != false)
                        return child;

                    if (isRecursive && child is ITParent<T> parentChild)
                    {
                        var subChild = parentChild.Child(filter, true);
                        if (subChild != null) return subChild;
                    }
                }
            }

            return default;
        }

        /// <summary>
        /// Determines whether the given parent has at least one child matching the optional filter.
        /// </summary>
        /// <typeparam name="T">The type of the referenced children.</typeparam>
        /// <param name="parent">The parent object.</param>
        /// <param name="filter">The optional filter to apply to the children.</param>
        /// <param name="isRecursive">Whether to search recursively through the children.</param>
        /// <returns>Returns true if the parent has a matching child.</returns>
        public static bool HasChild<T>(
            this ITParent<T> parent,
            Predicate<T> filter = null,
            bool isRecursive = false)
            where T : IReferenced
            => parent?._Children?.Any(q => filter?.Invoke(q) != false || (isRecursive && q is ITParent<T> parentQ && parentQ.HasChild(filter, true))) == true;


        /// <summary>
        /// Returns the children of the given parent, optionally searched recursively.
        /// </summary>
        /// <typeparam name="T">The type of the referenced children.</typeparam>
        /// <param name="parent">The parent object.</param>
        /// <param name="isRecursive">Whether to search recursively through the children.</param>
        /// <returns>Returns the children.</returns>
        public static IEnumerable<T> Children<T>(
            this ITParent<T> parent,
            bool isRecursive)
            where T : IReferenced
            => parent == null ? default : parent.Children(null, isRecursive);

        /// <summary>
        /// Returns the first child of the given parent.
        /// </summary>
        /// <typeparam name="T">The type of the referenced children.</typeparam>
        /// <param name="parent">The parent object.</param>
        /// <returns>Returns the first child or default if not found.</returns>
        public static T FirstChild<T>(
            this ITParent<T> parent)
            where T : IReferenced
            => parent == null ? default : parent.Child(null as Predicate<T>, false);

        /// <summary>
        /// Returns the child of the given parent with the given identifier.
        /// </summary>
        /// <typeparam name="T">The type of the referenced children.</typeparam>
        /// <param name="parent">The parent object.</param>
        /// <param name="id">The identifier of the child to find.</param>
        /// <param name="isRecursive">Whether to search recursively through the children.</param>
        /// <returns>Returns the matching child or default if not found.</returns>
        public static T Child<T>(
            this ITParent<T> parent,
            string id,
            bool isRecursive = false)
            where T : IReferenced
            => parent == null ? default : parent.Child(q => q.BdoKeyEquals(id), isRecursive);

        /// <summary>
        /// Assigns the given children to the parent object.
        /// </summary>
        /// <typeparam name="TParent">The type of the parent.</typeparam>
        /// <typeparam name="TChild">The type of the referenced children.</typeparam>
        /// <param name="parent">The parent object.</param>
        /// <param name="children">The children to assign.</param>
        /// <returns>Returns the parent with the children assigned.</returns>
        public static TParent WithChildren<TParent, TChild>(
            this TParent parent,
            params TChild[] children)
            where TParent : ITParent<TChild>
            where TChild : IReferenced
        {
            if (parent != null)
            {
                if (children==null)
                {
                    parent._Children = null;
                }
                else
                {
                    parent._Children = BdoData.NewItemSet(children?.Length > 0 ? children : null);
                }
            }

            return parent;
        }

        /// <summary>
        /// Adds the given children to the parent object.
        /// </summary>
        /// <typeparam name="TParent">The type of the parent.</typeparam>
        /// <typeparam name="TChild">The type of the referenced children.</typeparam>
        /// <param name="parent">The parent object.</param>
        /// <param name="children">The children to add.</param>
        /// <returns>Returns the parent with the children added.</returns>
        public static TParent AddChildren<TParent, TChild>(
            this TParent parent,
            params TChild[] children)
            where TParent : ITParent<TChild>
            where TChild : IReferenced
        {
            if (parent != null)
            {
                parent._Children ??= BdoData.NewItemSet<TChild>();
                foreach (var child in children)
                {
                    parent._Children.Insert(child);
                }
            }

            return parent;
        }

    }
}
