using BindOpen.Data.Helpers;
using BindOpen.Logging;
using BindOpen.Scoping;
using System;

namespace BindOpen.Data.Assemblies;

/// <summary>
/// This class represents a reference to a class within an assembly.
/// </summary>
public class BdoClassReference : BdoAssemblyReference, IBdoClassReference
{
    // --------------------------------------------------
    // CONSTRUCTORS
    // --------------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the BdoClassReference class.
    /// </summary>
    public BdoClassReference()
    {
    }

    /// <summary>
    /// Instantiates a new instance of the BdoClassReference class.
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

    #endregion

    // --------------------------------------------------
    // IBdoAssemblyReference Implementation
    // --------------------------------------------------

    #region IBdoAssemblyReference

    /// <summary>
    /// The class name of this instance.
    /// </summary>
    public string ClassName { get; set; }

    /// <summary>
    /// Gets the key that uniquely identifies this class reference.
    /// </summary>
    /// <returns>The class key, or the wildcard key if the assembly name matches all assemblies.</returns>
    public override string Key()
        => AssemblyName == StringHelper.__Star ?
        StringHelper.__Star :
        (ClassName == null ? null : (ClassName + ", " + base.Key()));

    /// <summary>
    /// Serves as the hash function for this class reference.
    /// </summary>
    /// <returns>The hash code of this instance.</returns>
    public override int GetHashCode()
    {
        return Key()?.GetHashCode() ?? 0;
    }

    /// <summary>
    /// Determines whether the specified object is equal to this class reference.
    /// </summary>
    /// <param name="obj">The object to compare with.</param>
    /// <returns>True if the objects are equal; otherwise, false.</returns>
    public override bool Equals(object obj)
    {
        if (obj is IBdoClassReference reference)
        {
            return this == reference;
        }

        return false;
    }

    /// <summary>
    /// Resolves the runtime type described by this class reference.
    /// </summary>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="log">Optional log used to track errors.</param>
    /// <returns>The resolved type, or null if it could not be found.</returns>
    public virtual Type GetRuntimeType(IBdoScope scope = null, IBdoLog log = null)
    {
        var fullName = Key();
        var type = fullName == null ? null : Type.GetType(fullName);

        return type;
    }

    /// <summary>
    /// Determines whether two class references are equal.
    /// </summary>
    /// <param name="left">The left class reference.</param>
    /// <param name="right">The right class reference.</param>
    /// <returns>True if the references are equal; otherwise, false.</returns>
    public static bool operator ==(BdoClassReference left, IBdoClassReference right)
    {
        return left?.Key() == right?.Key();
    }

    /// <summary>
    /// Determines whether two class references are not equal.
    /// </summary>
    /// <param name="left">The left class reference.</param>
    /// <param name="right">The right class reference.</param>
    /// <returns>True if the references are not equal; otherwise, false.</returns>
    public static bool operator !=(BdoClassReference left, IBdoClassReference right)
    {
        return !(left == right);
    }

    /// <summary>
    /// Determines whether a class reference is greater than or equal to another class reference.
    /// </summary>
    /// <param name="left">The left class reference.</param>
    /// <param name="right">The right class reference.</param>
    /// <returns>True if the left reference is greater than or equal to the right one; otherwise, false.</returns>
    public static bool operator >=(BdoClassReference left, IBdoClassReference right)
    {
        return
            left is not null && right != null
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
    /// <returns>True if the left reference is less than or equal to the right one; otherwise, false.</returns>
    public static bool operator <=(BdoClassReference left, IBdoClassReference right)
    {
        return
            left is not null && right != null
            && left.AssemblyName?.Equals(right.AssemblyName, StringComparison.OrdinalIgnoreCase) == true
            && left.ClassName?.Equals(right.ClassName, StringComparison.OrdinalIgnoreCase) == true
            && (
                left.AssemblyVersion == null
                || right.AssemblyVersion == null
                || left.AssemblyVersion <= right.AssemblyVersion
            );
    }

    /// <summary>
    /// Determines whether a class reference is equal to a type.
    /// </summary>
    /// <param name="left">The left class reference.</param>
    /// <param name="right">The right type.</param>
    /// <returns>True if the references are equal; otherwise, false.</returns>
    public static bool operator ==(BdoClassReference left, Type right)
    {
        return left == BdoData.Class(right);
    }

    /// <summary>
    /// Determines whether a class reference is not equal to a type.
    /// </summary>
    /// <param name="left">The left class reference.</param>
    /// <param name="right">The right type.</param>
    /// <returns>True if the references are not equal; otherwise, false.</returns>
    public static bool operator !=(BdoClassReference left, Type right)
    {
        return !(left == right);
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
    /// <returns>True if this reference is empty; otherwise, false.</returns>
    public override bool IsEmpty()
    {
        return base.IsEmpty()
            || string.IsNullOrEmpty(ClassName);
    }

    /// <summary>
    /// Indicates whether this class reference has been specified.
    /// </summary>
    /// <returns>True if this reference has been specified; otherwise, false.</returns>
    public virtual bool IsSpecified() =>
        AssemblyFileName != null
        || AssemblyName != null
        || AssemblyVersion != null
        || ClassName != null;

    #endregion
}
