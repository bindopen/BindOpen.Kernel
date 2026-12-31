using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Logging.Events;
using BindOpen.Logging.Execution;
using BindOpen.Logging.Fluent;
using System.Collections.Generic;

namespace BindOpen.Logging.Logs;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoCompleteLog"/> domain instances
/// and <see cref="LogDto"/> data transfer objects.
/// </summary>
public static class BdoLogConverter
{
    /// <summary>
    /// Converts a log domain object into a DTO.
    /// </summary>
    /// <param name="poco">The <see cref="IBdoCompleteLog"/> instance to convert.</param>
    /// <returns>The converted <see cref="LogDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static LogDto ToDto(this IBdoCompleteLog poco)
    {
        if (poco is null)
        {
            return null;
        }

        LogDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified log DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The target <see cref="LogDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoCompleteLog"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoCompleteLog poco)
        where T : LogDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.Description = poco.Description;
        dto.Detail = poco.Detail.ToDto();
        dto.Title = poco.Title;
        dto.Execution = poco.Execution.ToDto();
        dto.Task = poco.TaskConfig.ToDto();

        if (poco.Events is { Count: > 0 } events)
        {
            List<LogEventDto> eventDtos = [with(events.Count)];
            foreach (var ev in events)
            {
                eventDtos.Add(ev.ToDto());
            }

            dto.Events = eventDtos;
        }
        else
        {
            dto.Events = null;
        }

        return dto;
    }

    /// <summary>
    /// Converts a log DTO into a domain object.
    /// </summary>
    /// <param name="dto">The <see cref="LogDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoCompleteLog"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoCompleteLog ToPoco(this LogDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoLog poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified log domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The target <see cref="IBdoCompleteLog"/> to update.</param>
    /// <param name="dto">The source <see cref="LogDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        LogDto dto)
        where T : class, IBdoCompleteLog
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        if (dto.Events is { Count: > 0 } dtoEvents)
        {
            var events = new IBdoLogEvent[dtoEvents.Count];
            for (var i = 0; i < dtoEvents.Count; i++)
            {
                events[i] = dtoEvents[i].ToPoco();
            }

            poco.WithEvents(events);
        }

        poco
            .WithExecution(dto.Execution.ToPoco())
            .WithTask(dto.Task.ToPoco())
            .WithDescription(dto.Description)
            .WithDetail(dto.Detail.ToPoco())
            .WithTitle(dto.Title);

        return poco;
    }
}