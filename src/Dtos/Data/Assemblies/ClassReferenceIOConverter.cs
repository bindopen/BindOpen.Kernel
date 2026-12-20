namespace BindOpen.Data.Assemblies;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoClassReference"/> domain objects and <see cref="ClassReferenceDto"/> instances.
/// </summary>
public static class ClassReferenceIOConverter
{
    /// <summary>
    /// Converts a class reference domain object into a DTO.
    /// </summary>
    /// <param name="poco">The class reference to convert.</param>
    /// <returns>The converted <see cref="ClassReferenceDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static ClassReferenceDto ToDto(this IBdoClassReference poco)
    {
        if (poco is null)
        {
            return null;
        }

        ClassReferenceDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified class reference DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The DTO to update.</param>
    /// <param name="poco">The source class reference.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoClassReference poco)
        where T : ClassReferenceDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        AssemblyReferenceIOConverter.UpdateFromPoco(dto, poco);
        dto.ClassName = poco.ClassName;

        return dto;
    }

    /// <summary>
    /// Converts a class reference DTO into a domain object.
    /// </summary>
    /// <param name="dto">The DTO to convert.</param>
    /// <returns>The converted <see cref="IBdoClassReference"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoClassReference ToPoco(this ClassReferenceDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoClassReference poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified class reference domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The class reference to update.</param>
    /// <param name="dto">The source DTO.</param>
    /// <returns>The updated class reference instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        ClassReferenceDto dto)
        where T : class, IBdoClassReference
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        AssemblyReferenceIOConverter.UpdateFromDto(poco, dto);
        poco.ClassName = dto.ClassName;

        return poco;
    }
}