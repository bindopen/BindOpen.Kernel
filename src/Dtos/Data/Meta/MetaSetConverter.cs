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

        dto.MapBaseToDto(poco, isSpecifiedOnly: true);
        dto.MetaItems = MetaDataConverter.ToDtoList(poco.Items);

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

        poco.MapBaseToPoco(dto, nullDataTypeIfNoClassRef: true);

        var items = MetaDataConverter.ToPocoArray(dto.MetaItems);
        if (items is not null)
        {
            poco.AddItems(items);
        }

        return poco;
    }
}