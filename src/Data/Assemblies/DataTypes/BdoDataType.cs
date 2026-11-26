using BindOpen.Data.Helpers;
using BindOpen.Logging;
using BindOpen.Scoping;
using Microsoft.Extensions.Hosting;
using System;

namespace BindOpen.Data.Assemblies;

/// <summary>
/// This class represents a data element schema.
/// </summary>
public class BdoDataType : BdoClassReference, IBdoDataType
{
    // --------------------------------------------------
    // Properties
    // --------------------------------------------------

    #region Properties

    /// <summary>
    /// The value type of this instance.
    /// </summary>
    public DataValueTypes ValueType { get; set; } = DataValueTypes.Any;


    /// <summary>
    /// The unique name of the definition that further qualifies this data type.
    /// </summary>
    public string DefinitionUniqueName { get; set; }

    /// <summary>
    /// Returns a key describing this data type.
    /// </summary>
    /// <returns>A string identifying the data type.</returns>
    public override string Key()
        => DefinitionUniqueName == null ?
        base.Key() :
        (
            ValueType.ToString()
            + ", Definition=" + DefinitionUniqueName
            + (AssemblyVersion == null ? null : ", Version=" + AssemblyVersion)
        );

    #endregion

    // --------------------------------------------------
    // Constructors
    // --------------------------------------------------

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="BdoDataType"/> class.
    /// </summary>
    public BdoDataType()
    {

    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BdoDataType"/> class from the specified class reference.
    /// </summary>
    /// <param name="reference">The class reference to copy from.</param>
    public BdoDataType(IBdoClassReference reference)
    {
        AssemblyName = reference?.AssemblyName;
        AssemblyFileName = reference?.AssemblyFileName;
        AssemblyVersion = reference?.AssemblyVersion;
        ClassName = reference?.ClassName;
    }

    #endregion

    /// <summary>
    /// Indicates whether this data type has been specified.
    /// </summary>
    /// <returns>True if this data type has been specified; otherwise, false.</returns>
    public override bool IsSpecified() => base.IsSpecified() || DefinitionUniqueName !=null;

    /// <summary>
    /// Resolves and returns the actual .NET type of this data type.
    /// </summary>
    /// <param name="scope">The scope to use for assembly resolution.</param>
    /// <param name="log">The log to record any resolution errors (e.g., TypeNotFound).</param>
    /// <returns>The resolved type if found; otherwise, null.</returns>
    public override Type GetRuntimeType(IBdoScope scope = null, IBdoLog log = null)
    {
        if (!string.IsNullOrEmpty(DefinitionUniqueName))
        {
            var definition = scope?.ExtensionStore?.GetDefinition(
                ValueType.GetExtensionKind(),
                DefinitionUniqueName);

            if (definition is IBdoRuntimeTyped runtimeTyped)
            {
                return runtimeTyped?.RuntimeType;
            }
        }
        else
        {
            var type = base.GetRuntimeType(scope);

            return type;
        }

        return null;
    }


    /// <summary>
    /// Returns the string representation of this data type.
    /// </summary>
    /// <returns>A string describing the data type.</returns>
    public override string ToString()
    {
        var baseKey = base.Key();

        return ValueType.ToString()
            .ConcatenateIf(!string.IsNullOrEmpty(baseKey), ", " + baseKey)
            .ConcatenateIf(!string.IsNullOrEmpty(DefinitionUniqueName), ", Definition=" + DefinitionUniqueName);
    }

    // --------------------------------------------------
    // Converts
    // --------------------------------------------------

    #region Converts

    /// <summary>
    /// Converts a data type to its fundamental value type.
    /// </summary>
    /// <param name="dataType">The data type to convert.</param>
    /// <returns>The value type of the specified data type.</returns>
    public static explicit operator DataValueTypes(BdoDataType dataType)
    {
        return dataType.ValueType;
    }

    /// <summary>
    /// Converts a value type to a data type.
    /// </summary>
    /// <param name="valueType">The value type to convert.</param>
    /// <returns>A data type with the specified value type.</returns>
    public static explicit operator BdoDataType(DataValueTypes valueType)
    {
        return new BdoDataType() { ValueType = valueType };
    }

    #endregion

    // --------------------------------------------------
    // Operators
    // --------------------------------------------------

    #region Operators

    /// <summary>
    /// Determines whether two data types are equal.
    /// </summary>
    /// <param name="left">The first data type.</param>
    /// <param name="right">The second data type.</param>
    /// <returns>True if the data types are equal; otherwise, false.</returns>
    public static bool operator ==(BdoDataType left, BdoDataType right)
    {
        var leftValueType = left?.ValueType ?? DataValueTypes.Any;
        var rightValueType = right?.ValueType ?? DataValueTypes.Any;

        return
            left is not null && right is not null
            && (
                leftValueType == DataValueTypes.Any
                || rightValueType == DataValueTypes.Any
                || leftValueType == DataValueTypes.Entity
                || leftValueType == DataValueTypes.Object
                || leftValueType == right.ValueType
            )
            && (
                left?.DefinitionUniqueName != null
                && left.DefinitionUniqueName?.BdoKeyEquals(right.DefinitionUniqueName) == true
                && left.AssemblyVersion == right.AssemblyVersion
            )
            && (left?.DefinitionUniqueName == null && (BdoClassReference)left == (BdoClassReference)right);
    }

    /// <summary>
    /// Determines whether two data types are not equal.
    /// </summary>
    /// <param name="left">The first data type.</param>
    /// <param name="right">The second data type.</param>
    /// <returns>True if the data types are not equal; otherwise, false.</returns>
    public static bool operator !=(BdoDataType left, BdoDataType right)
    {
        return !(left == right);
    }

    /// <summary>
    /// Determines whether a data type is equal to a value type.
    /// </summary>
    /// <param name="left">The data type.</param>
    /// <param name="valueType">The value type.</param>
    /// <returns>True if the data type is equal to the value type; otherwise, false.</returns>
    public static bool operator ==(BdoDataType left, DataValueTypes valueType)
    {
        return left.ValueType == DataValueTypes.Any
            || left.ValueType == valueType;
    }

    /// <summary>
    /// Determines whether a data type is not equal to a value type.
    /// </summary>
    /// <param name="left">The data type.</param>
    /// <param name="valueType">The value type.</param>
    /// <returns>True if the data type is not equal to the value type; otherwise, false.</returns>
    public static bool operator !=(BdoDataType left, DataValueTypes valueType)
    {
        return !(left == valueType);
    }

    /// <summary>
    /// Determines whether a data type is equal to a runtime type.
    /// </summary>
    /// <param name="left">The data type.</param>
    /// <param name="type">The runtime type.</param>
    /// <returns>True if the data type is equal to the runtime type; otherwise, false.</returns>
    public static bool operator ==(BdoDataType left, Type type)
    {
        return left == BdoData.NewDataType(type);
    }

    /// <summary>
    /// Determines whether a data type is not equal to a runtime type.
    /// </summary>
    /// <param name="left">The data type.</param>
    /// <param name="type">The runtime type.</param>
    /// <returns>True if the data type is not equal to the runtime type; otherwise, false.</returns>
    public static bool operator !=(BdoDataType left, Type type)
    {
        return !(left == type);
    }

    /// <summary>
    /// Determines whether the left data type is compatible with the right data type.
    /// </summary>
    /// <param name="left">The source data type.</param>
    /// <param name="right">The target data type.</param>
    /// <returns>True if the data types are compatible; otherwise, false.</returns>
    public static bool operator >=(BdoDataType left, BdoDataType right)
    {
        return left.IsCompatibleWithType(right);
    }

    /// <summary>
    /// Determines whether the right data type is compatible with the left data type.
    /// </summary>
    /// <param name="left">The source data type.</param>
    /// <param name="right">The target data type.</param>
    /// <returns>True if the data types are compatible; otherwise, false.</returns>
    public static bool operator <=(BdoDataType left, BdoDataType right)
    {
        return right.IsCompatibleWithType(left);
    }

    /// <summary>
    /// Determines whether the right runtime type is compatible with the left data type.
    /// </summary>
    /// <param name="left">The source data type.</param>
    /// <param name="right">The target runtime type.</param>
    /// <returns>True if the types are compatible; otherwise, false.</returns>
    public static bool operator <=(BdoDataType left, Type right)
    {
        return left <= BdoData.NewDataType(right);
    }

    /// <summary>
    /// Determines whether the left data type is compatible with the right runtime type.
    /// </summary>
    /// <param name="left">The source data type.</param>
    /// <param name="right">The target runtime type.</param>
    /// <returns>True if the types are compatible; otherwise, false.</returns>
    public static bool operator >=(BdoDataType left, Type right)
    {
        return left >= BdoData.NewDataType(right);
    }

    /// <summary>
    /// Determines whether this data type is compatible with another specified data type.
    /// </summary>
    /// <param name="dataType">The data type to compare against.</param>
    /// <returns>True if the types are compatible; otherwise, false.</returns>
    public bool IsCompatibleWithType(IBdoDataType dataType)
    {
        var leftValueType = ValueType;
        var rightValueType = dataType?.ValueType ?? DataValueTypes.Any;

        var b = leftValueType == DataValueTypes.Any
                || rightValueType == DataValueTypes.Any
                || leftValueType == DataValueTypes.Entity
                || leftValueType == DataValueTypes.Object
                || rightValueType == DataValueTypes.Entity
                || rightValueType == DataValueTypes.Object
                || leftValueType == rightValueType;

        if (b && leftValueType != DataValueTypes.Any)
        {
            if (leftValueType == DataValueTypes.Null
                || leftValueType.IsScalar())
            {
                return rightValueType == DataValueTypes.Any
                    || leftValueType == rightValueType;
            }

            var rightRuntimeType = dataType?.GetRuntimeType();
            var leftRuntimeType = GetRuntimeType();

            b = rightValueType == DataValueTypes.Any
                || rightRuntimeType?.IsAssignableFrom(leftRuntimeType) == true;
        }

        return b;
    }

    /// <summary>
    /// Determines whether a specific object instance is compatible with this data type.
    /// </summary>
    /// <param name="data">The data instance to check.</param>
    /// <returns>True if the data matches the type requirements; otherwise, false.</returns>
    public bool IsCompatibleWithData(object data)
    {
        if (ValueType == DataValueTypes.Null)
        {
            return data == null;
        }

        return data == null || IsCompatibleWithType(BdoData.NewDataType(data.GetType()));
    }

    /// <summary>
    /// Determines whether this data type is equal to the specified object.
    /// </summary>
    /// <param name="obj">The object to compare to.</param>
    /// <returns>True if the objects are equal; otherwise, false.</returns>
    public override bool Equals(object obj)
    {
        if (obj is BdoDataType dataType)
        {
            return this == dataType;
        }
        else if (obj is DataValueTypes valueType)
        {
            return this == valueType;
        }
        else if (obj is Type type)
        {
            return this == type;
        }

        return false;
    }

    /// <summary>
    /// Returns the hash code for this data type.
    /// </summary>
    /// <returns>A 32-bit signed integer hash code.</returns>
    public override int GetHashCode()
    {
        return (ValueType + "_" + ToString())?.GetHashCode() ?? 0;
    }

    #endregion
}
