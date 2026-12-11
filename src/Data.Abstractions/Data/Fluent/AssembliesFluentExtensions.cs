using BindOpen.Data.Assemblies;
using BindOpen.Scoping;
using System;

namespace BindOpen.Data.Fluent;

/// <summary>
/// Provides extension methods for IBdoAssemblyReference to facilitate fluent configuration 
/// of assembly metadata.
/// </summary>
public static partial class AssembliesFluentExtensions
{
    /// <summary>
    /// Sets the alias for the specified assembly reference.
    /// </summary>
    /// <typeparam name="T">The type implementing IBdoAssemblyReference.</typeparam>
    /// <param name="reference">The assembly reference instance.</param>
    /// <param name="alias">The simplified name or alias to assign.</param>
    /// <returns>Returns the reference instance for fluent chaining.</returns>
    public static T WithAlias<T>(
        this T reference,
        string alias)
        where T : IBdoAssemblyReference
    {
        ArgumentNullException.ThrowIfNull(reference);
        reference.Alias = alias;
        return reference;
    }

    /// <summary>
    /// Sets the version for the specified assembly reference.
    /// </summary>
    /// <typeparam name="T">The type implementing IBdoAssemblyReference.</typeparam>
    /// <param name="reference">The assembly reference instance.</param>
    /// <param name="assemblyVersion">The specific version to target.</param>
    /// <returns>Returns the reference instance for fluent chaining.</returns>
    public static T WithAssemblyVersion<T>(
        this T reference,
        Version assemblyVersion)
        where T : IBdoAssemblyReference
    {
        ArgumentNullException.ThrowIfNull(reference);
        reference.AssemblyVersion = assemblyVersion;
        return reference;
    }

    /// <summary>
    /// Sets the physical file name or path for the specified assembly reference.
    /// </summary>
    /// <typeparam name="T">The type implementing IBdoAssemblyReference.</typeparam>
    /// <param name="reference">The assembly reference instance.</param>
    /// <param name="assemblyFileName">The file path or name (e.g., "MyPlugin.dll").</param>
    /// <returns>Returns the reference instance for fluent chaining.</returns>
    public static T WithAssemblyFileName<T>(
        this T reference,
        string assemblyFileName)
        where T : IBdoAssemblyReference
    {
        ArgumentNullException.ThrowIfNull(reference);
        reference.AssemblyFileName = assemblyFileName;
        return reference;
    }

    /// <summary>
    /// Sets the fundamental value type for this data type and returns the instance for chaining.
    /// </summary>
    /// <typeparam name="T">The type implementing IBdoDataType.</typeparam>
    /// <param name="dataType">The data type instance to update.</param>
    /// <param name="valueType">The target value type (e.g., Number, Text, Boolean).</param>
    /// <returns>Returns the updated instance.</returns>
    public static T WithValueType<T>(
        this T dataType,
        DataValueTypes valueType)
        where T : IBdoDataType
    {
        ArgumentNullException.ThrowIfNull(dataType);
        dataType.ValueType = valueType;

        return dataType;
    }

    /// <summary>
    /// Configures the data type based on a specific extension kind and unique name.
    /// </summary>
    /// <typeparam name="T">The type implementing IBdoDataType.</typeparam>
    /// <param name="dataType">The data type instance to update.</param>
    /// <param name="definitionExtensionKind">The extension kind used to infer the value type.</param>
    /// <param name="definitionUniqueName">The unique name of the definition to reference.</param>
    /// <returns>Returns the updated instance.</returns>
    public static T WithDefinition<T>(
        this T dataType,
        BdoExtensionKinds definitionExtensionKind,
        string definitionUniqueName = null)
        where T : IBdoDataType
    {
        ArgumentNullException.ThrowIfNull(dataType);
        dataType.ValueType = definitionExtensionKind.GetValueType();

        if (definitionUniqueName != null)
        {
            dataType.WithDefinition(definitionUniqueName);
        }
        return dataType;
    }

    /// <summary>
    /// Checks if the data type represents a scalar value (e.g., Text, Number, Date) 
    /// rather than a set or a complex object.
    /// </summary>
    /// <param name="dataType">The data type to evaluate.</param>
    /// <returns>True if the type is a scalar; otherwise, false.</returns>
    public static bool IsScalar(this IBdoDataType dataType)
    {
        return dataType?.ValueType.IsScalar() ?? false;
    }

    /// <summary>
    /// Sets the data type for the specified object and returns the instance for fluent chaining.
    /// </summary>
    /// <typeparam name="T">The type implementing IBdoDataTyped.</typeparam>
    /// <param name="dataTyped">The object to update.</param>
    /// <param name="dataType">The data type to assign.</param>
    /// <returns>Returns the original instance with the data type applied.</returns>
    public static T WithDataType<T>(
        this T dataTyped,
        IBdoDataType dataType)
        where T : IBdoDataTyped
    {
        ArgumentNullException.ThrowIfNull(dataTyped);
        dataTyped.DataType = dataType;

        return dataTyped;
    }

    /// <summary>
    /// Verifies if the object's data type is compatible with the specified data type.
    /// </summary>
    /// <param name="dataTyped">The typed object to check.</param>
    /// <param name="dataType">The target data type to compare against.</param>
    /// <returns>True if the types are compatible; otherwise, false.</returns>
    public static bool IsCompatibleWithType(
        this IBdoDataTyped dataTyped,
        IBdoDataType dataType)
    {
        return dataTyped?.DataType?.IsCompatibleWithType(dataType) ?? false;
    }

    /// <summary>
    /// Verifies if the object's data type is compatible with a specific data value.
    /// </summary>
    /// <param name="dataTyped">The typed object providing the validation rules.</param>
    /// <param name="data">The raw data to validate.</param>
    /// <returns>True if the data matches the type requirements; otherwise, false.</returns>
    public static bool IsCompatibleWithData(
        this IBdoDataTyped dataTyped,
        object data)
    {
        if (dataTyped == null) return false;

        return dataTyped.DataType?.IsCompatibleWithData(data) ?? true;
    }

    /// <summary>
    /// Sets the class name of the specified class reference.
    /// </summary>
    /// <typeparam name="T">The type implementing IBdoClassReference.</typeparam>
    /// <param name="obj">The class reference instance to update.</param>
    /// <param name="className">The full name of the class (e.g., "Namespace.ClassName").</param>
    /// <returns>Returns the updated class reference instance for fluent chaining.</returns>
    public static T WithClassName<T>(
        this T obj,
        string className)
        where T : IBdoClassReference
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.ClassName = className;
        return obj;
    }

    /// <summary>
    /// Sets the class name based on the specified .NET type.
    /// </summary>
    /// <typeparam name="T">The type implementing IBdoClassReference.</typeparam>
    /// <param name="obj">The class reference instance.</param>
    /// <param name="type">The .NET type to extract the class name from.</param>
    /// <returns>Returns the updated class reference instance.</returns>
    public static T WithClassName<T>(
        this T obj,
        System.Type type)
        where T : IBdoClassReference
    {
        ArgumentNullException.ThrowIfNull(obj);
        if (type != null)
        {
            obj.ClassName = type.FullName;
        }
        return obj;
    }
}
