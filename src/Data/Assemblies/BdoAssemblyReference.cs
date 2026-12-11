using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using System;

namespace BindOpen.Data.Assemblies;

/// <summary>
/// This class represents the BindOpen library reference.
/// </summary>
public class BdoAssemblyReference : BdoObject, IBdoAssemblyReference
{
    /// <summary>
    /// Instantiates a new instance of the BdoAssemblyReference class.
    /// </summary>
    public BdoAssemblyReference() : base()
    {
    }

    /// <summary>
    /// Instantiates a new instance of the BdoAssemblyReference class.
    /// </summary>
    /// <param name="name">The library name to consider.</param>
    /// <param name="version">The library version to consider.</param>
    public BdoAssemblyReference(
        string name,
        Version version = null) : this()
    {
        AssemblyName = name;
        AssemblyVersion = version;
    }

    /// <summary>
    /// The identifier of this instance.
    /// </summary>
    public string Identifier { get; set; }

    /// <summary>
    /// The library name of this instance.
    /// </summary>
    public string AssemblyName { get; set; }

    /// <summary>
    /// The library version of this instance.
    /// </summary>
    public Version AssemblyVersion { get; set; }

    /// <summary>
    /// The file name of this instance.
    /// </summary>
    public string AssemblyFileName { get; set; }

    /// <summary>
    /// The alias of this instance.
    /// </summary>
    public string Alias { get; set; }

    /// <summary>
    /// Gets the key that uniquely identifies this assembly reference.
    /// </summary>
    /// <returns>The assembly key, or the wildcard key if the name matches all assemblies.</returns>
    public virtual string Key()
        => AssemblyName == StringTokens.__Star ?
        StringTokens.__Star :
        AssemblyName + (AssemblyVersion == null ? null : ", Version=" + AssemblyVersion);

    /// <summary>
    /// Determines whether the specified object is equal to this assembly reference.
    /// </summary>
    /// <param name="obj">The object to compare with.</param>
    /// <returns>True if the objects are equal; otherwise, false.</returns>
    public override bool Equals(object obj)
    {
        if (obj is IBdoAssemblyReference reference)
        {
            return this == reference;
        }

        return false;
    }

    /// <summary>
    /// Serves as the hash function for this assembly reference.
    /// </summary>
    /// <returns>The hash code of this instance.</returns>
    public override int GetHashCode()
    {
        return HashCode.Combine(
            AssemblyName?.ToUpperInvariant(),
            AssemblyVersion);
    }

    /// <summary>
    /// Determines whether two assembly references are equal.
    /// </summary>
    /// <param name="left">The left assembly reference.</param>
    /// <param name="right">The right assembly reference.</param>
    /// <returns>True if the references are equal; otherwise, false.</returns>
    public static bool operator ==(BdoAssemblyReference left, IBdoAssemblyReference right)
    {
        if (left is null || right is null)
        {
            return ReferenceEquals(left, right);
        }

        return
            EqualsNullable(left.AssemblyName, right.AssemblyName, StringComparison.OrdinalIgnoreCase)
            && EqualsVersion(left.AssemblyVersion, right.AssemblyVersion);
    }

    /// <summary>
    /// Determines whether two assembly references are not equal.
    /// </summary>
    /// <param name="left">The left assembly reference.</param>
    /// <param name="right">The right assembly reference.</param>
    /// <returns>True if the references are not equal; otherwise, false.</returns>
    public static bool operator !=(BdoAssemblyReference left, IBdoAssemblyReference right)
    {
        return !(left == right);
    }

    private static bool EqualsNullable(string left, string right, StringComparison comparison)
    {
        if (left is null || right is null)
        {
            return left is null && right is null;
        }

        return left.Equals(right, comparison);
    }

    private static bool EqualsVersion(Version left, Version right)
    {
        if (left is null || right is null)
        {
            return left is null && right is null;
        }

        return left.Equals(right);
    }

    /// <summary>
    /// Determines whether the left assembly reference is greater than or equal to the right one.
    /// </summary>
    /// <param name="left">The left assembly reference.</param>
    /// <param name="right">The right assembly reference.</param>
    /// <returns>True if the left reference is greater than or equal to the right one; otherwise, false.</returns>
    public static bool operator >=(BdoAssemblyReference left, IBdoAssemblyReference right)
    {
        return
            left != null && right != null
            && left.AssemblyName?.Equals(right.AssemblyName, StringComparison.OrdinalIgnoreCase) == true
            && (
                left.AssemblyVersion == null
                || right.AssemblyVersion == null
                || left.AssemblyVersion >= right.AssemblyVersion
            );
    }

    /// <summary>
    /// Determines whether the left assembly reference is less than or equal to the right one.
    /// </summary>
    /// <param name="left">The left assembly reference.</param>
    /// <param name="right">The right assembly reference.</param>
    /// <returns>True if the left reference is less than or equal to the right one; otherwise, false.</returns>
    public static bool operator <=(BdoAssemblyReference left, IBdoAssemblyReference right)
    {
        return
            left != null && right != null
            && left.AssemblyName?.Equals(right.AssemblyName, StringComparison.OrdinalIgnoreCase) == true
            && (
                left.AssemblyVersion == null
                || right.AssemblyVersion == null
                || left.AssemblyVersion <= right.AssemblyVersion
            );
    }

    /// <summary>
    /// Returns the string representation of this assembly reference.
    /// </summary>
    /// <returns>The key of this assembly reference.</returns>
    public override string ToString()
    {
        return Key();
    }

    /// <summary>
    /// Indicates whether this assembly reference is empty.
    /// </summary>
    /// <returns>True if this reference is empty; otherwise, false.</returns>
    public virtual bool IsEmpty()
    {
        return string.IsNullOrEmpty(AssemblyName);
    }
}
