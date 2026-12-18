namespace BindOpen.Data.Objects;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoMerger"/> domain instances
/// and <see cref="MergerDto"/> data transfer objects.
/// </summary>
public static class MergerIOConverter
{
    /// <summary>
    /// Converts a merger domain object into a DTO.
    /// </summary>
    /// <param name="poco">The <see cref="IBdoMerger"/> instance to convert.</param>
    /// <returns>The converted <see cref="MergerDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static MergerDto ToDto(this IBdoMerger poco)
    {
        if (poco is null)
        {
            return null;
        }

        MergerDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified merger DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The target <see cref="MergerDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoMerger"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoMerger poco)
        where T : MergerDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.Identifier = poco.Identifier;
        dto.AddedValues = poco.AddedValues is null ? null : [.. poco.AddedValues];
        dto.RemovedValues = poco.RemovedValues is null ? null : [.. poco.RemovedValues];

        return dto;
    }

    /// <summary>
    /// Converts a merger DTO into a domain object.
    /// </summary>
    /// <param name="dto">The <see cref="MergerDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoMerger"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoMerger ToPoco(this MergerDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoMerger poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified merger domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The target <see cref="IBdoMerger"/> to update.</param>
    /// <param name="dto">The source <see cref="MergerDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        MergerDto dto)
        where T : class, IBdoMerger
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.Identifier = dto.Identifier;
        poco.AddedValues = dto.AddedValues is null ? null : [.. dto.AddedValues];
        poco.RemovedValues = dto.RemovedValues is null ? null : [.. dto.RemovedValues];

        return poco;
    }
}