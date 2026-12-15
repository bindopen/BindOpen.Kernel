using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Scoping;
using BindOpen.Scoping.Connectors;
using BindOpen.Scoping.Entities;
using BindOpen.Scoping.Script;
using BindOpen.Scoping.Tasks;
using System;
using System.Collections;

namespace BindOpen.Data;

/// <summary>
/// This static class provides extension methods to handle data value types.
/// </summary>
public static class DataValueTypesExtensions
{
    /// <summary>
    /// Indicates whether the specified value type is a scalar.
    /// </summary>
    /// <param name="valueType">The value type to consider.</param>
    /// <returns>True if the specified value type is a scalar.</returns>
    public static bool IsScalar(this DataValueTypes valueType)
    {
        return valueType switch
        {
            DataValueTypes.Boolean or DataValueTypes.Date or DataValueTypes.Integer or DataValueTypes.Number or DataValueTypes.Text or DataValueTypes.Binary or DataValueTypes.Time or DataValueTypes.Long or DataValueTypes.ULong => true,
            _ => false,
        };
    }

    /// <summary>
    /// Indicates whether the specified value type is a BindOpen extension.
    /// </summary>
    /// <param name="valueType">The value type to consider.</param>
    /// <returns>True if the specified value type is a BindOpen extension.</returns>
    public static bool IsBdoExtension(this DataValueTypes valueType)
    {
        return valueType switch
        {
            DataValueTypes.Connector or DataValueTypes.Entity or DataValueTypes.Task => true,
            _ => false,
        };
    }

    /// <summary>
    /// Indicates whether the specified object is a scalar.
    /// </summary>
    /// <param name="obj">The object to consider.</param>
    /// <returns>True if the specified object is a scalar.</returns>
    public static bool IsScalar(this object obj)
    {
        return obj.GetValueType().IsScalar();
    }

    /// <summary>
    /// Indicates whether the specified type is a scalar.
    /// </summary>
    /// <param name="type">The type parameter.</param>
    /// <returns>True if the specified type is a scalar.</returns>
    public static bool IsScalar(this Type type)
    {
        var valueType = type?.GetValueType() ?? DataValueTypes.None;
        return valueType.IsScalar();
    }

    /// <summary>
    /// Indicates whether the specified value type is compatible with the reference value type.
    /// </summary>
    /// <param name="valueType">The value type to consider.</param>
    /// <param name="refValueType">The reference value type to compare against.</param>
    /// <returns>True if the specified value type is compatible with the reference value type.</returns>
    public static bool IsCompatibleWith(this DataValueTypes valueType, DataValueTypes refValueType)
    {
        if (valueType == refValueType)
        {
            return true;
        }
        else if (refValueType == DataValueTypes.Number
            && (valueType == DataValueTypes.Integer
            || valueType == DataValueTypes.Long))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Returns the value type of the specified extension kind.
    /// </summary>
    /// <param name="extensionKind">The extension kind to consider.</param>
    /// <returns>The corresponding value type.</returns>
    public static DataValueTypes GetValueType(
        this BdoExtensionKinds extensionKind)
    {
        return extensionKind
            switch
        {
            BdoExtensionKinds.Connector => DataValueTypes.Connector,
            BdoExtensionKinds.Entity => DataValueTypes.Entity,
            BdoExtensionKinds.Scriptword => DataValueTypes.Scriptword,
            BdoExtensionKinds.Task => DataValueTypes.Task,
            _ => DataValueTypes.None
        };
    }

    /// <summary>
    /// Returns the value type of the specified object.
    /// </summary>
    /// <param name="type">The type to consider.</param>
    /// <returns>The result object.</returns>
    public static DataValueTypes GetValueType(this Type type)
    {
        if (type == null) return DataValueTypes.Any;

        if (type == typeof(byte) || type == typeof(byte?) || type == typeof(byte[]))
            return DataValueTypes.Binary;
        else if (type.IsArray)
            type = type.GetElementType();

        if (type == typeof(bool) || type == typeof(bool?))
            return DataValueTypes.Boolean;
        else if (type == typeof(DateTime) || type == typeof(DateTime?))
            return DataValueTypes.Date;
        else if (type == typeof(int) || type == typeof(int?))
            return DataValueTypes.Integer;
        else if (type == typeof(float) || type == typeof(float?) || type == typeof(double) || type == typeof(double?))
            return DataValueTypes.Number;
        else if (type.IsEnum)
            return DataValueTypes.Text;
        else if (type == typeof(TimeSpan) || type == typeof(TimeSpan?))
            return DataValueTypes.Time;
        else if (type == typeof(string))
            return DataValueTypes.Text;
        else if (typeof(IBdoReference).IsAssignableFrom(type))
            return DataValueTypes.Reference;
        else if (typeof(IBdoScriptword).IsAssignableFrom(type))
            return DataValueTypes.Scriptword;
        else if (typeof(IBdoMetaData).IsAssignableFrom(type))
            return DataValueTypes.MetaData;
        else if (typeof(IBdoEntity).IsAssignableFrom(type))
            return DataValueTypes.Entity;
        else if (typeof(IBdoTask).IsAssignableFrom(type))
            return DataValueTypes.Task;
        else if (typeof(IBdoConnector).IsAssignableFrom(type))
            return DataValueTypes.Connector;
        else if (type == typeof(long) || type == typeof(long?))
            return DataValueTypes.Long;
        else if (type == typeof(ulong) || type == typeof(ulong?))
            return DataValueTypes.ULong;
        else if (type == typeof(object))
            return DataValueTypes.Any;
        else
            return DataValueTypes.Object;
    }

    /// <summary>
    /// Returns the value type of the specified object.
    /// </summary>
    /// <param name="obj">The object to consider.</param>
    /// <param name="guessRowCount">The number of items used to guess the object's value type if it is a list.</param>
    /// <returns>The result object.</returns>
    public static DataValueTypes GetValueType(
        this object obj,
        int guessRowCount = 20)
    {
        // 1. Handle null case immediately
        if (obj == null) return DataValueTypes.Null;

        // 2. Handle strings separately 
        // Strings are IEnumerable, but in our context, they are Scalars (Text).
        if (obj is string)
        {
            return DataValueTypes.Text;
        }

        // 3. Handle Collections (excluding string)
        if (obj is IEnumerable arr)
        {
            var detectedType = DataValueTypes.Any;
            bool firstElement = true;

            int i = 0;
            foreach (var o in arr)
            {
                if (i >= guessRowCount) break;

                // Get the type of the current element
                var currValueType = o.GetValueType(); // Recursive call for the element

                if (firstElement)
                {
                    detectedType = currValueType;
                    firstElement = false;
                }
                else if (currValueType != detectedType)
                {
                    // If types within the collection differ, we fall back to Any
                    return DataValueTypes.Any;
                }

                i++;
            }

            return detectedType;
        }

        // 4. Handle standard Scalar objects
        // Using obj.GetType().GetValueType() assuming you have an extension for Type
        return obj.GetType().GetValueType();
    }
}
