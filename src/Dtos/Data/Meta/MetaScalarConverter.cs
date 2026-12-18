using BindOpen.Data.Assemblies;
using BindOpen.Data.Fluent;
using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using System.Linq;

namespace BindOpen.Data.Meta;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoMetaScalar"/> domain instances
/// and <see cref="MetaScalarDto"/> data transfer objects.
/// </summary>
public static class MetaScalarConverter
{
    /// <summary>
    /// Converts a meta scalar domain object into a DTO.
    /// </summary>
    /// <param name="poco">The <see cref="IBdoMetaScalar"/> instance to convert.</param>
    /// <returns>The converted <see cref="MetaScalarDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static MetaScalarDto ToDto(this IBdoMetaScalar poco)
    {
        if (poco is null)
        {
            return null;
        }

        MetaScalarDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified meta scalar DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The target <see cref="MetaScalarDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoMetaScalar"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoMetaScalar poco)
        where T : MetaScalarDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        var valueType = poco.DataType?.ValueType ?? DataValueTypes.Any;

        dto.ClassReference = poco.DataType.IsSpecified() ? poco.DataType.ToDto() : null;
        dto.DefinitionUniqueName = poco.DataType?.DefinitionUniqueName;
        dto.Index = poco.Index;
        dto.Identifier = poco.Identifier;
        dto.Name = poco.Name;
        dto.Reference = poco.Reference.ToDto();
        dto.Schema = poco.Schema.ToDto();
        dto.ValueType = poco.Schema?.DataType?.ValueType == poco.DataType?.ValueType
            ? DataValueTypes.Any
            : valueType;

        var dataList = poco.GetDataList<object>()?.Select(q => q.ToBdoString(valueType)).ToList();
        if (dataList?.Count > 1)
        {
            dto.Items = dataList;
        }
        else
        {
            dto.Item = dataList?.FirstOrDefault();
        }

        return dto;
    }

    /// <summary>
    /// Converts a meta scalar DTO into a domain object.
    /// </summary>
    /// <param name="dto">The <see cref="MetaScalarDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoMetaScalar"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoMetaScalar ToPoco(this MetaScalarDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoMetaScalar poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified meta scalar domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The target <see cref="IBdoMetaScalar"/> to update.</param>
    /// <param name="dto">The source <see cref="MetaScalarDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        MetaScalarDto dto)
        where T : class, IBdoMetaScalar
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.DataType = new BdoDataType(dto.ClassReference?.ToPoco())
        {
            DefinitionUniqueName = dto.DefinitionUniqueName,
            Identifier = dto.Identifier,
            ValueType = dto.ValueType
        };
        poco.Index = dto.Index;
        poco.Identifier = dto.Identifier;
        poco.Name = dto.Name;
        poco.Reference = dto.Reference.ToPoco();
        poco.Schema = dto.Schema.ToPoco();

        if (!string.IsNullOrEmpty(dto.Item))
        {
            poco.WithData(dto.Item.ToObject(poco.DataType.ValueType));
        }
        else
        {
            var objects = dto.Items?.Select(q => q.ToObject(poco.DataType.ValueType)).ToList();
            poco.WithData(objects);
        }

        return poco;
    }
}