using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;

namespace BindOpen.Logging.Events;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoEvent"/> domain instances
/// and <see cref="EventDto"/> data transfer objects.
/// </summary>
public static class BdoEventConverter
{
    /// <summary>
    /// Converts an event domain object into a DTO.
    /// </summary>
    /// <param name="poco">The <see cref="IBdoEvent"/> instance to convert.</param>
    /// <returns>The converted <see cref="EventDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static EventDto ToDto(this IBdoEvent poco)
    {
        if (poco is null)
        {
            return null;
        }

        EventDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified event DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The target <see cref="EventDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoEvent"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoEvent poco)
        where T : EventDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.Criticality = poco.Criticality;
        dto.Date = poco.Date.ToString();
        dto.Description = poco.Description;
        dto.Detail = poco.Detail.ToDto();
        dto.Kind = poco.Kind;
        dto.LongDescription = poco.LongDescription;
        dto.Title = poco.Title;

        return dto;
    }

    /// <summary>
    /// Converts an event DTO into a domain object.
    /// </summary>
    /// <param name="dto">The <see cref="EventDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoEvent"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoEvent ToPoco(this EventDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoEvent poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified event domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The target <see cref="IBdoEvent"/> to update.</param>
    /// <param name="dto">The source <see cref="EventDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        EventDto dto)
        where T : class, IBdoEvent
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.Criticality = dto.Criticality;
        poco.Date = dto.Date.ToDateTime();
        poco.Description = dto.Description;
        poco.Detail = dto.Detail.ToPoco();
        poco.Kind = dto.Kind;
        poco.LongDescription = dto.LongDescription;
        poco.Title = dto.Title;

        return poco;
    }
}