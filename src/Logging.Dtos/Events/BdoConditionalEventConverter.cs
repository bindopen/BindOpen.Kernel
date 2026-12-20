namespace BindOpen.Logging.Events;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoConditionalEvent"/> domain instances
/// and <see cref="ConditionalEventDto"/> data transfer objects.
/// </summary>
public static class BdoConditionalEventConverter
{
    /// <summary>
    /// Converts a conditional event domain object into a DTO.
    /// </summary>
    /// <param name="poco">The <see cref="IBdoConditionalEvent"/> instance to convert.</param>
    /// <returns>The converted <see cref="ConditionalEventDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static ConditionalEventDto ToDto(this IBdoConditionalEvent poco)
    {
        if (poco is null)
        {
            return null;
        }

        ConditionalEventDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified conditional event DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The target <see cref="ConditionalEventDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoConditionalEvent"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoConditionalEvent poco)
        where T : ConditionalEventDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        return dto;
    }

    /// <summary>
    /// Converts a conditional event DTO into a domain object.
    /// </summary>
    /// <param name="dto">The <see cref="ConditionalEventDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoConditionalEvent"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoConditionalEvent ToPoco(this ConditionalEventDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoConditionalEvent poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified conditional event domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The target <see cref="IBdoConditionalEvent"/> to update.</param>
    /// <param name="dto">The source <see cref="ConditionalEventDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        ConditionalEventDto dto)
        where T : class, IBdoConditionalEvent
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        return poco;
    }
}