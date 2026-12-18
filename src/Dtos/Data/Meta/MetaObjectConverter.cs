namespace BindOpen.Data.Meta;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoMetaObject"/> domain instances
/// and <see cref="MetaObjectDto"/> data transfer objects.
/// </summary>
public static class MetaObjectConverter
{
    /// <summary>
    /// Converts an <see cref="IBdoMetaObject"/> domain object into a <see cref="MetaObjectDto"/>.
    /// </summary>
    /// <param name="poco">The <see cref="IBdoMetaObject"/> instance to convert.</param>
    /// <returns>The converted <see cref="MetaObjectDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static MetaObjectDto ToDto(this IBdoMetaObject poco)
    {
        if (poco is null)
        {
            return null;
        }

        MetaObjectDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates an existing <see cref="MetaObjectDto"/> from an <see cref="IBdoMetaObject"/> instance,
    /// ensuring underlying object data is synchronized into its meta items before mapping.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The target <see cref="MetaObjectDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoMetaObject"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoMetaObject poco)
        where T : MetaObjectDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.MapBaseToDto(poco);
        dto.MetaItems = MetaDataConverter.ToDtoList(poco.Detail?.Items);

        return dto;
    }

    /// <summary>
    /// Converts a <see cref="MetaObjectDto"/> into an <see cref="IBdoMetaObject"/> domain object.
    /// </summary>
    /// <param name="dto">The <see cref="MetaObjectDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoMetaObject"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoMetaObject ToPoco(this MetaObjectDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoMetaObject poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates an existing <see cref="IBdoMetaObject"/> from a <see cref="MetaObjectDto"/> instance,
    /// restoring its meta items and synchronizing its underlying object data.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The target <see cref="IBdoMetaObject"/> to update.</param>
    /// <param name="dto">The source <see cref="MetaObjectDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        MetaObjectDto dto)
        where T : class, IBdoMetaObject
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.MapBaseToPoco(dto);

        var items = MetaDataConverter.ToPocoArray(dto.MetaItems);
        if (items is not null)
        {
            poco.AddItems(items);
        }

        poco.UpdateObjectData();

        return poco;
    }
}