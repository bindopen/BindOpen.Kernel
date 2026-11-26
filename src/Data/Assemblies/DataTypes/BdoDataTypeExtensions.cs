using BindOpen.Data.Assemblies;
using System;

namespace BindOpen.Data;

/// <summary>
/// Provides extension methods for <see cref="IBdoDataType"/>.
/// </summary>
public static partial class BdoDataTypeExtensions
{
    /// <summary>
    /// Indicates whether the specified data type is compatible with the given runtime type.
    /// </summary>
    /// <param name="dataType">The data type to consider.</param>
    /// <param name="type">The runtime type to compare against.</param>
    /// <returns>True if the types are compatible.</returns>
    public static bool IsCompatibleWithType(
        this IBdoDataType dataType,
        Type type)
    {
        return dataType.IsCompatibleWithType(BdoData.NewDataType(type));
    }
}
