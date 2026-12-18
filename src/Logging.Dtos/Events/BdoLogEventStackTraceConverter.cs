using BindOpen.Logging.Logs;

namespace BindOpen.Logging.Events;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoLogEventStackTrace"/> domain instances
/// and <see cref="LogEventStackTraceDto"/> data transfer objects.
/// </summary>
public static class BdoLogEventStackTraceConverter
{
    /// <summary>
    /// Converts a log event stack trace domain object into a DTO.
    /// </summary>
    /// <param name="poco">The <see cref="IBdoLogEventStackTrace"/> instance to convert.</param>
    /// <returns>The converted <see cref="LogEventStackTraceDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static LogEventStackTraceDto ToDto(this IBdoLogEventStackTrace poco)
    {
        if (poco is null)
        {
            return null;
        }

        LogEventStackTraceDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified log event stack trace DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The target <see cref="LogEventStackTraceDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoLogEventStackTrace"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoLogEventStackTrace poco)
        where T : LogEventStackTraceDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.FilePath = poco.FilePath;
        dto.FullClassName = poco.FullClassName;
        dto.LineNumber = poco.LineNumber;
        dto.MethodName = poco.MethodName;
        dto.MethodParams = poco.MethodParams;

        return dto;
    }

    /// <summary>
    /// Converts a log event stack trace DTO into a domain object.
    /// </summary>
    /// <param name="dto">The <see cref="LogEventStackTraceDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoLogEventStackTrace"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoLogEventStackTrace ToPoco(this LogEventStackTraceDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoLogEventStackTrace poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified log event stack trace domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The target <see cref="IBdoLogEventStackTrace"/> to update.</param>
    /// <param name="dto">The source <see cref="LogEventStackTraceDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        LogEventStackTraceDto dto)
        where T : class, IBdoLogEventStackTrace
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.FilePath = dto.FilePath;
        poco.FullClassName = dto.FullClassName;
        poco.LineNumber = dto.LineNumber;
        poco.MethodName = dto.MethodName;
        poco.MethodParams = dto.MethodParams;

        return poco;
    }
}