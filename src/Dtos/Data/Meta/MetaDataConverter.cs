using BindOpen.Scoping.Script;

namespace BindOpen.Data.Meta;

/// <summary>
/// Provides polymorphic conversion extensions between <see cref="IBdoMetaData"/> domain objects and <see cref="MetaDataDto"/> instances.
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
}