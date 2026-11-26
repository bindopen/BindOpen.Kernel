using BindOpen.Data.Assemblies;
using BindOpen.Scoping;
using System;

namespace BindOpen.Data;

/// <summary>
/// Provides extension methods for <see cref="IBdoDataTyped"/> to assign data types fluently.
/// </summary>
public static partial class BdoDataTypedExtensions
{
    /// <summary>
    /// Sets the data type of the specified object to the given value type.
    /// </summary>
    /// <typeparam name="T">The type implementing <see cref="IBdoDataTyped"/>.</typeparam>
    /// <param name="dataTyped">The object to update.</param>
    /// <param name="valueType">The value type to assign.</param>
    /// <returns>The original instance for fluent chaining.</returns>
    public static T WithDataType<T>(
        this T dataTyped,
        DataValueTypes valueType)
        where T : IBdoDataTyped
    {
        if (dataTyped != null)
        {
            dataTyped.DataType = BdoData.NewDataType(valueType);
        }

        return dataTyped;
    }

    /// <summary>
    /// Sets the data type of the specified object to the given runtime type.
    /// </summary>
    /// <typeparam name="T">The type implementing <see cref="IBdoDataTyped"/>.</typeparam>
    /// <param name="dataTyped">The object to update.</param>
    /// <param name="type">The runtime type to assign.</param>
    /// <returns>The original instance for fluent chaining.</returns>
    public static T WithDataType<T>(
        this T dataTyped,
        Type type)
        where T : IBdoDataTyped
    {
        if (dataTyped != null)
        {
            dataTyped.DataType = BdoData.NewDataType(type);
        }

        return dataTyped;
    }

    /// <summary>
    /// Sets the data type of the specified object to the type of the generic argument.
    /// </summary>
    /// <typeparam name="T">The type to assign.</typeparam>
    /// <param name="dataTyped">The object to update.</param>
    /// <returns>The original instance for fluent chaining.</returns>
    public static T WithDataType<T>(
        this T dataTyped)
        where T : IBdoDataTyped
    {
        if (dataTyped != null)
        {
            dataTyped.DataType = BdoData.NewDataType<T>();
        }

        return dataTyped;
    }

    /// <summary>
    /// Sets the data type of the specified object based on a definition reference.
    /// </summary>
    /// <typeparam name="T">The type implementing <see cref="IBdoDataTyped"/>.</typeparam>
    /// <param name="dataTyped">The object to update.</param>
    /// <param name="definitionExtensionKind">The extension kind of the definition.</param>
    /// <param name="definitionUniqueName">The unique name of the definition.</param>
    /// <returns>The original instance for fluent chaining.</returns>
    public static T WithDataType<T>(
        this T dataTyped,
        BdoExtensionKinds definitionExtensionKind,
        string definitionUniqueName = null)
        where T : IBdoDataTyped
    {
        if (dataTyped != null)
        {
            dataTyped.DataType = BdoData.NewDataType(definitionExtensionKind, definitionUniqueName);
        }

        return dataTyped;
    }

    /// <summary>
    /// Verifies if the object's data type is compatible with the specified runtime type.
    /// </summary>
    /// <param name="dataTyped">The typed object to check.</param>
    /// <param name="type">The runtime type to compare against.</param>
    /// <returns>True if the types are compatible; otherwise, false.</returns>
    public static bool IsCompatibleWithType(
        this IBdoDataTyped dataTyped,
        Type type)
    {
        return dataTyped?.DataType.IsCompatibleWithType(type) ?? false;
    }

    /// <summary>
    /// Sets the data type of the specified object to null.
    /// </summary>
    /// <typeparam name="T">The type implementing <see cref="IBdoDataTyped"/>.</typeparam>
    /// <param name="dataTyped">The object to update.</param>
    /// <returns>The original instance for fluent chaining.</returns>
    public static T AsNullValue<T>(
        this T dataTyped)
        where T : IBdoDataTyped
    {
        if (dataTyped != null)
        {
            dataTyped.DataType = BdoData.NewDataType(DataValueTypes.Null);
        }

        return dataTyped;
    }

    /// <summary>
    /// Sets the data type of the specified object to text.
    /// </summary>
    /// <typeparam name="T">The type implementing <see cref="IBdoDataTyped"/>.</typeparam>
    /// <param name="dataTyped">The object to update.</param>
    /// <returns>The original instance for fluent chaining.</returns>
    public static T AsText<T>(
        this T dataTyped)
        where T : IBdoDataTyped
    {
        if (dataTyped != null)
        {
            dataTyped.DataType = BdoData.NewDataType(DataValueTypes.Text);
        }

        return dataTyped;
    }

    /// <summary>
    /// Sets the data type of the specified object to binary.
    /// </summary>
    /// <typeparam name="T">The type implementing <see cref="IBdoDataTyped"/>.</typeparam>
    /// <param name="dataTyped">The object to update.</param>
    /// <returns>The original instance for fluent chaining.</returns>
    public static T AsBinary<T>(
        this T dataTyped)
        where T : IBdoDataTyped
    {
        if (dataTyped != null)
        {
            dataTyped.DataType = BdoData.NewDataType(DataValueTypes.Binary);
        }

        return dataTyped;
    }

    /// <summary>
    /// Sets the data type of the specified object to boolean.
    /// </summary>
    /// <typeparam name="T">The type implementing <see cref="IBdoDataTyped"/>.</typeparam>
    /// <param name="dataTyped">The object to update.</param>
    /// <returns>The original instance for fluent chaining.</returns>
    public static T AsBoolean<T>(
        this T dataTyped)
        where T : IBdoDataTyped
    {
        if (dataTyped != null)
        {
            dataTyped.DataType = BdoData.NewDataType(DataValueTypes.Boolean);
        }

        return dataTyped;
    }

    /// <summary>
    /// Sets the data type of the specified object to integer.
    /// </summary>
    /// <typeparam name="T">The type implementing <see cref="IBdoDataTyped"/>.</typeparam>
    /// <param name="dataTyped">The object to update.</param>
    /// <returns>The original instance for fluent chaining.</returns>
    public static T AsInteger<T>(
        this T dataTyped)
        where T : IBdoDataTyped
    {
        if (dataTyped != null)
        {
            dataTyped.DataType = BdoData.NewDataType(DataValueTypes.Integer);
        }

        return dataTyped;
    }

    /// <summary>
    /// Sets the data type of the specified object to number.
    /// </summary>
    /// <typeparam name="T">The type implementing <see cref="IBdoDataTyped"/>.</typeparam>
    /// <param name="dataTyped">The object to update.</param>
    /// <returns>The original instance for fluent chaining.</returns>
    public static T AsNumber<T>(
        this T dataTyped)
        where T : IBdoDataTyped
    {
        if (dataTyped != null)
        {
            dataTyped.DataType = BdoData.NewDataType(DataValueTypes.Number);
        }

        return dataTyped;
    }
}
