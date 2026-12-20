using BindOpen.Data.Helpers;
using BindOpen.Logging.Logs;
using BindOpen.Logging.Process;

namespace BindOpen.Logging.Execution;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoProcessExecution"/> domain instances
/// and <see cref="ProcessExecutionDto"/> data transfer objects.
/// </summary>
public static class ProcessExecutionConverter
{
    /// <summary>
    /// Converts a process execution domain object into a DTO.
    /// </summary>
    /// <param name="poco">The <see cref="IBdoProcessExecution"/> instance to convert.</param>
    /// <returns>The converted <see cref="ProcessExecutionDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static ProcessExecutionDto ToDto(this IBdoProcessExecution poco)
    {
        if (poco is null)
        {
            return null;
        }

        ProcessExecutionDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified process execution DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The target <see cref="ProcessExecutionDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoProcessExecution"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoProcessExecution poco)
        where T : ProcessExecutionDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.CustomStatus = poco.CustomStatus;
        dto.EndDate = StringHelper.ToString(poco.EndDate);
        dto.Location = poco.Location;
        dto.ProgressIndex = poco.ProgressIndex;
        dto.ProgressMax = poco.ProgressMax;
        dto.RestartDate = StringHelper.ToString(poco.RestartDate);
        dto.ResultLevel = poco.ResultLevel;
        dto.StartDate = StringHelper.ToString(poco.StartDate);
        dto.State = poco.State;
        dto.Status = poco.Status;

        return dto;
    }

    /// <summary>
    /// Converts a process execution DTO into a domain object.
    /// </summary>
    /// <param name="dto">The <see cref="ProcessExecutionDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoProcessExecution"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoProcessExecution ToPoco(this ProcessExecutionDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoProcessExecution poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified process execution domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The target <see cref="IBdoProcessExecution"/> to update.</param>
    /// <param name="dto">The source <see cref="ProcessExecutionDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        ProcessExecutionDto dto)
        where T : class, IBdoProcessExecution
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.CustomStatus = dto.CustomStatus;
        poco.EndDate = dto.EndDate.ToDateTime();
        poco.Location = dto.Location;
        poco.ProgressIndex = dto.ProgressIndex;
        poco.ProgressMax = dto.ProgressMax;
        poco.RestartDate = dto.RestartDate.ToDateTime();
        poco.ResultLevel = dto.ResultLevel;
        poco.StartDate = dto.StartDate.ToDateTime();
        poco.State = dto.State;
        poco.Status = dto.Status;

        return poco;
    }
}