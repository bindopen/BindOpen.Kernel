using BindOpen.Data.Helpers;
using BindOpen.Logging.Logs;
using BindOpen.Scoping;
using System;

namespace BindOpen.Data.Assemblies;

/// <summary>
/// This class represents a reference to a class within an assembly.
/// </summary>
public class BdoClassReference : BdoAssemblyReference, IBdoClassReference, IEquatable<BdoClassReference>
{
    /// <summary>
    /// Instantiates a new instance of the <see cref="BdoClassReference"/> class.
    /// </summary>
    public BdoClassReference()
    {
    }

    /// <summary>
    /// Instantiates a new instance of the <see cref="BdoClassReference"/> class.
    /// </summary>
    /// <param name="assemblyName">The assembly name to consider.</param>
    /// <param name="assemblyVersion">The assembly version to consider.</param>
    /// <param name="className">The class name to consider.</param>
    public BdoClassReference(
        string assemblyName,
        Version assemblyVersion,
        string className)
        : base(assemblyName, assemblyVersion)
    {
        ClassName = className;
    }

    /// <summary>
    /// The class name of this instance.
    /// </summary>
    public string ClassName { get; set; }

    /// <summary>
    /// Gets the key that uniquely identifies this class reference.
    /// </summary>
    /// <returns>The class key, or the wildcard key if the assembly name matches all assemblies.</returns>
    public override string Key()
        => AssemblyName == StringTokens.__Star ?
        StringTokens.__Star :
        (ClassName == null ? null : (ClassName + ", " + base.Key()));

    /// <summary>
    /// Serves as the hash function for this class reference, consistent with case-insensitive equality.
    /// </summary>
    /// <returns>The hash code of this instance.</returns>
    public override int GetHashCode()
    {
        return Key()?.ToUpperInvariant().GetHashCode() ?? 0;
    }

    /// <summary>
    /// Determines whether this class reference is equal to another <see cref="BdoClassReference"/>.
    /// </summary>
    /// <param name="other">The class reference to compare with.</param>
    /// <returns><see langword="true"/> if the references are equal; otherwise, <see langword="false"/>.</returns>
    public bool Equals(BdoClassReference other)
    {
        return this == other;
    }

    /// <summary>
    /// Determines whether the specified object is equal to this class reference.
    /// </summary>
    /// <param name="obj">The object to compare with.</param>
    /// <returns><see langword="true"/> if the objects are equal; otherwise, <see langword="false"/>.</returns>
    public override bool Equals(object obj)
    {
        if (obj is IBdoClassReference reference)
        {
            return this == reference;
        }
        else if (obj is Type type)
        {
            return this == BdoData.Class(type);
        }

        return false;
    }

    /// <summary>
    /// Resolves the runtime type described by this class reference.
    /// </summary>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="log">Optional log used to track errors.</param>
    /// <returns>The resolved type, or <see langword="null"/> if it could not be found.</returns>
    public virtual Type GetRuntimeType(IBdoScope scope = null, IBdoLog log = null)
    {
        var fullName = Key();
        var type = fullName == null ? null : Type.GetType(fullName);

        return type;
    }

    /// <summary>
    /// Determines whether two class references are equal (case-insensitive).
    /// </summary>
    /// <param name="left">The left class reference.</param>
    /// <param name="right">The right class reference.</param>
    /// <returns><see langword="true"/> if the references are equal; otherwise, <see langword="false"/>.</returns>
    public static bool operator ==(BdoClassReference left, IBdoClassReference right)
    {
        if (left is null || right is null)
        {
            return ReferenceEquals(left, right);
        }

        return string.Equals(left.Key(), right.Key(), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Determines whether two class references are not equal.
    /// </summary>
    /// <param name="left">The left class reference.</param>
    /// <param name="right">The right class reference.</param>
    /// <returns><see langword="true"/> if the references are not equal; otherwise, <see langword="false"/>.</returns>
    public static bool operator !=(BdoClassReference left, IBdoClassReference right)
    {
        return !(left == right);
    }

    /// <summary>
    /// Determines whether a class reference is greater than or equal to another class reference.
    /// </summary>
    /// <param name="left">The left class reference.</param>
    /// <param name="right">The right class reference.</param>
    /// <returns><see langword="true"/> if the left reference is greater than or equal to the right one; otherwise, <see langword="false"/>.</returns>
    public static bool operator >=(BdoClassReference left, IBdoClassReference right)
    {
        return
            left is not null && right is not null
            && left.AssemblyName?.Equals(right.AssemblyName, StringComparison.OrdinalIgnoreCase) == true
            && left.ClassName?.Equals(right.ClassName, StringComparison.OrdinalIgnoreCase) == true
            && (
                left.AssemblyVersion == null
                || right.AssemblyVersion == null
                || left.AssemblyVersion >= right.AssemblyVersion
            );
    }

    /// <summary>
    /// Determines whether a class reference is less than or equal to another class reference.
    /// </summary>
    /// <param name="left">The left class reference.</param>
    /// <param name="right">The right class reference.</param>
    /// <returns><see langword="true"/> if the left reference is less than or equal to the right one; otherwise, <see langword="false"/>.</returns>
    public static bool operator <=(BdoClassReference left, IBdoClassReference right)
    {
        return
            left is not null && right is not null
            && left.AssemblyName?.Equals(right.AssemblyName, StringComparison.OrdinalIgnoreCase) == true
            && left.ClassName?.Equals(right.ClassName, StringComparison.OrdinalIgnoreCase) == true
            && (
                left.AssemblyVersion == null
                || right.AssemblyVersion == null
                || left.AssemblyVersion <= right.AssemblyVersion
            );
    }

    /// <summary>
    /// Returns the string representation of this class reference.
    /// </summary>
    /// <returns>The fully qualified name of the referenced class.</returns>
    public override string ToString()
    {
        return Key();
    }

    /// <summary>
    /// Indicates whether this class reference is empty.
    /// </summary>
    /// <returns><see langword="true"/> if this reference is empty; otherwise, <see langword="false"/>.</returns>
    public override bool IsEmpty()
    {
        return base.IsEmpty()
            || string.IsNullOrEmpty(ClassName);
    }

    /// <summary>
    /// Indicates whether this class reference has been specified.
    /// </summary>
    /// <returns><see langword="true"/> if this reference has been specified; otherwise, <see langword="false"/>.</returns>
    public virtual bool IsSpecified() =>
        AssemblyFileName != null
        || AssemblyName != null
        || AssemblyVersion != null
        || ClassName != null;
}