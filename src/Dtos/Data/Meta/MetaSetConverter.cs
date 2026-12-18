using BindOpen.Data.Assemblies;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using System.Linq;

namespace BindOpen.Data.Meta;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoMetaSet"/> domain instances
/// and <see cref="MetaSetDto"/> data transfer objects.
/// </summary>
public static class MetaSetConverter
{
    /// <summary>
    /// Converts a meta set domain object into a DTO.
    /// </summary>
    /// <param name="poco">The <see cref="IBdoMetaSet"/> instance to convert.</param>
    /// <returns>The converted <see cref="MetaSetDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static MetaSetDto ToDto(this IBdoMetaSet poco)
    {
        if (poco is null)
        {
            return null;
        }

        MetaSetDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified meta set DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The target <see cref="MetaSetDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoMetaSet"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoMetaSet poco)
        where T : MetaSetDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.ClassReference = poco.DataType?.IsSpecified() == true ? poco.DataType.ToDto() : null;
        dto.DefinitionUniqueName = poco.DataType?.DefinitionUniqueName;
        dto.Index = poco.Index;
        dto.Identifier = poco.Identifier;
        dto.MetaItems = poco.Items is null ? null : [.. poco.Items.Select(q => q.ToDto())];
        dto.Name = poco.Name;
        dto.Reference = poco.Reference.ToDto();
        dto.Schema = poco.Schema.ToDto();
        dto.ValueType = poco.DataType?.ValueType ?? DataValueTypes.Any;

        if (poco.Schema?.DataType?.ValueType == poco.DataType?.ValueType)
        {
            dto.ValueType = DataValueTypes.Any;
        }

        return dto;
    }

    /// <summary>
    /// Converts a meta set DTO into a domain object.
    /// </summary>
    /// <param name="dto">The <see cref="MetaSetDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoMetaSet"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoMetaSet ToPoco(this MetaSetDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoMetaSet poco = [];
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified meta set domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The target <see cref="IBdoMetaSet"/> to update.</param>
    /// <param name="dto">The source <see cref="MetaSetDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        MetaSetDto dto)
        where T : class, IBdoMetaSet
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.DataType = dto.ClassReference is null
            ? null
            : new BdoDataType(dto.ClassReference.ToPoco())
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
        poco.AddItems(dto.MetaItems?.Select(q => q.ToPoco()).ToArray());

        return poco;
    }
}