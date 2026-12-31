using BindOpen.Data.Fluent;
using BindOpen.Data.Helpers;
using System.Collections.Generic;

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

        dto.MapBaseToDto(poco);

        var valueType = poco.DataType?.ValueType ?? DataValueTypes.Any;
        if (poco.GetDataList<object>() is { Count: > 0 } rawList)
        {
            if (rawList.Count == 1)
            {
                dto.Item = rawList[0].ToBdoString(valueType);
                dto.Items = null;
            }
            else
            {
                List<string> items = [with(rawList.Count)];
                for (var i = 0; i < rawList.Count; i++)
                {
                    items.Add(rawList[i].ToBdoString(valueType));
                }

                dto.Items = items;
                dto.Item = null;
            }
        }
        else
        {
            dto.Item = null;
            dto.Items = null;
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

        poco.MapBaseToPoco(dto);

        if (!string.IsNullOrEmpty(dto.Item))
        {
            poco.WithData(dto.Item.ToObject(poco.DataType.ValueType));
        }
        else if (dto.Items is { Count: > 0 } dtoItems)
        {
            List<object> objects = [with(dtoItems.Count)];
            for (var i = 0; i < dtoItems.Count; i++)
            {
                objects.Add(dtoItems[i].ToObject(poco.DataType.ValueType));
            }

            poco.WithData(objects);
        }
        else
        {
            poco.WithData((List<object>)null);
        }

        return poco;
    }
}