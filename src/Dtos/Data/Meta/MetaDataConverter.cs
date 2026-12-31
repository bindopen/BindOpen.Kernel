using BindOpen.Data.Assemblies;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using BindOpen.Scoping.Script;
using System.Collections.Generic;

namespace BindOpen.Data.Meta;

/// <summary>
/// Provides polymorphic conversion extensions and shared mapping helpers between
/// <see cref="IBdoMetaData"/> domain objects and <see cref="MetaDataDto"/> instances.
/// </summary>
public static class MetaDataConverter
{
    /// <summary>
    /// Converts a metadata domain object into its corresponding DTO.
    /// </summary>
    /// <param name="poco">The metadata object to convert.</param>
    /// <returns>The converted <see cref="MetaDataDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/> or unsupported.</returns>
    public static MetaDataDto ToDto(this IBdoMetaData poco) => poco switch
    {
        IBdoScriptword script => ScriptwordIOConverter.ToDto(script),
        IBdoMetaObject obj => obj.ToDto(),
        IBdoMetaScalar scalar => scalar.ToDto(),
        IBdoMetaSet set => set.ToDto(),
        _ => null
    };

    /// <summary>
    /// Updates the specified metadata DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The DTO to update.</param>
    /// <param name="poco">The source metadata object.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoMetaData poco)
        where T : MetaDataDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        switch (dto, poco)
        {
            case (ScriptwordDto scriptDto, IBdoScriptword script):
                ScriptwordIOConverter.UpdateFromPoco(scriptDto, script);
                break;
            case (MetaObjectDto metaObjectDto, IBdoMetaObject obj):
                metaObjectDto.UpdateFromPoco(obj);
                break;
            case (MetaScalarDto scalarDto, IBdoMetaScalar scalar):
                scalarDto.UpdateFromPoco(scalar);
                break;
            case (MetaSetDto metaSetDto, IBdoMetaSet set):
                metaSetDto.UpdateFromPoco(set);
                break;
        }

        return dto;
    }

    /// <summary>
    /// Converts a metadata DTO into its corresponding domain object.
    /// </summary>
    /// <param name="dto">The DTO to convert.</param>
    /// <returns>The converted <see cref="IBdoMetaData"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/> or unsupported.</returns>
    public static IBdoMetaData ToPoco(this MetaDataDto dto) => dto switch
    {
        ScriptwordDto script => ScriptwordIOConverter.ToPoco(script),
        MetaObjectDto obj => obj.ToPoco(),
        MetaScalarDto scalar => scalar.ToPoco(),
        MetaSetDto set => set.ToPoco(),
        _ => null
    };

    /// <summary>
    /// Updates the specified metadata domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The metadata object to update.</param>
    /// <param name="dto">The source DTO.</param>
    /// <returns>The updated metadata object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        MetaDataDto dto)
        where T : class, IBdoMetaData
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        switch (poco, dto)
        {
            case (IBdoScriptword script, ScriptwordDto scriptDto):
                ScriptwordIOConverter.UpdateFromDto(script, scriptDto);
                break;
            case (IBdoMetaObject obj, MetaObjectDto metaObjectDto):
                obj.UpdateFromDto(metaObjectDto);
                break;
            case (IBdoMetaScalar scalar, MetaScalarDto scalarDto):
                scalar.UpdateFromDto(scalarDto);
                break;
            case (IBdoMetaSet set, MetaSetDto metaSetDto):
                set.UpdateFromDto(metaSetDto);
                break;
        }

        return poco;
    }

    /// <summary>
    /// Maps common metadata properties from a domain object to a DTO.
    /// </summary>
    internal static void MapBaseToDto(
        this MetaDataDto dto,
        IBdoMetaData poco,
        bool isSpecifiedOnly = false)
    {
        dto.ClassReference = (isSpecifiedOnly
            ? poco.DataType?.IsSpecified() == true
            : poco.DataType.IsSpecified())
            ? poco.DataType.ToDto()
            : null;
        dto.DefinitionUniqueName = poco.DataType?.DefinitionUniqueName;
        dto.Index = poco.Index;
        dto.Identifier = poco.Identifier;
        dto.Name = poco.Name;
        dto.Reference = poco.Reference.ToDto();
        dto.Schema = poco.Schema.ToDto();

        var valueType = poco.DataType?.ValueType ?? DataValueTypes.Any;
        dto.ValueType = poco.Schema?.DataType?.ValueType == poco.DataType?.ValueType
            ? DataValueTypes.Any
            : valueType;
    }

    /// <summary>
    /// Maps common metadata properties from a DTO to a domain object.
    /// </summary>
    internal static void MapBaseToPoco(
        this IBdoMetaData poco,
        MetaDataDto dto,
        DataValueTypes? forcedValueType = null,
        bool nullDataTypeIfNoClassRef = false)
    {
        if (nullDataTypeIfNoClassRef && dto.ClassReference is null)
        {
            poco.DataType = null;
        }
        else
        {
            poco.DataType = new BdoDataType(dto.ClassReference?.ToPoco())
            {
                DefinitionUniqueName = dto.DefinitionUniqueName,
                Identifier = dto.Identifier,
                ValueType = forcedValueType ?? dto.ValueType
            };
        }

        poco.Index = dto.Index;
        poco.Identifier = dto.Identifier;
        poco.Name = dto.Name;
        poco.Reference = dto.Reference.ToPoco();
        poco.Schema = dto.Schema.ToPoco();
    }

    /// <summary>
    /// Converts a collection of <see cref="IBdoMetaData"/> items to a pre-allocated list of DTOs.
    /// </summary>
    internal static List<MetaDataDto> ToDtoList(ICollection<IBdoMetaData> items)
    {
        if (items is not { Count: > 0 })
        {
            return null;
        }

        List<MetaDataDto> dtos = [with(items.Count)];
        foreach (var item in items)
        {
            dtos.Add(item.ToDto());
        }

        return dtos;
    }

    /// <summary>
    /// Converts a list of <see cref="MetaDataDto"/> items to a pre-allocated array of domain objects.
    /// </summary>
    internal static IBdoMetaData[] ToPocoArray(IList<MetaDataDto> dtoItems)
    {
        if (dtoItems is not { Count: > 0 })
        {
            return null;
        }

        var items = new IBdoMetaData[dtoItems.Count];
        for (var i = 0; i < dtoItems.Count; i++)
        {
            items[i] = dtoItems[i].ToPoco();
        }

        return items;
    }
}