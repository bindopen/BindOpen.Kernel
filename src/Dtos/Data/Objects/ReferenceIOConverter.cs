using BindOpen.Data.Meta;

namespace BindOpen.Data.Objects;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoReference"/> domain instances
/// and <see cref="ReferenceDto"/> data transfer objects.
/// </summary>
public static class ReferenceIOConverter
{
    /// <summary>
    /// Converts a reference domain object into a DTO.
    /// </summary>
    /// <param name="poco">The <see cref="IBdoReference"/> instance to convert.</param>
    /// <returns>The converted <see cref="ReferenceDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static ReferenceDto ToDto(this IBdoReference poco)
    {
        if (poco is null)
        {
            return null;
        }

        ReferenceDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified reference DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The target <see cref="ReferenceDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoReference"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoReference poco)
        where T : ReferenceDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        if (dto.Expression?.Identifier != poco.Expression?.Identifier)
        {
            dto.Expression = poco.Expression.ToDto();
        }
        else if (poco.Expression is not null)
        {
            dto.Expression ??= new();
            dto.Expression.UpdateFromPoco(poco.Expression);
        }

        dto.Identifier = poco.Identifier;
        dto.Kind = poco.Kind;
        dto.MetaData = poco.MetaData.ToDto();

        return dto;
    }

    /// <summary>
    /// Converts a reference DTO into a domain object.
    /// </summary>
    /// <param name="dto">The <see cref="ReferenceDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoReference"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoReference ToPoco(this ReferenceDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoReference poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified reference domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The target <see cref="IBdoReference"/> to update.</param>
    /// <param name="dto">The source <see cref="ReferenceDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        ReferenceDto dto)
        where T : class, IBdoReference
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.Identifier = dto.Identifier;
        poco.Expression = dto.Expression.ToPoco();
        poco.Kind = dto.Kind;
        poco.MetaData = dto.MetaData.ToPoco();

        return poco;
    }
}