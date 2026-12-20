using System;

namespace BindOpen.Data.Assemblies;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoAssemblyReference"/> domain objects and <see cref="AssemblyReferenceDto"/> instances.
/// </summary>
public static class AssemblyReferenceIOConverter
{
    /// <summary>
    /// Converts an assembly reference domain object into a DTO.
    /// </summary>
    /// <param name="poco">The assembly reference to convert.</param>
    /// <returns>The converted <see cref="AssemblyReferenceDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static AssemblyReferenceDto ToDto(this IBdoAssemblyReference poco)
    {
        if (poco is null)
        {
            return null;
        }

        AssemblyReferenceDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified assembly reference DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The DTO to update.</param>
    /// <param name="poco">The source assembly reference.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoAssemblyReference poco)
        where T : AssemblyReferenceDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.Alias = poco.Alias;
        dto.AssemblyFileName = poco.AssemblyFileName;
        dto.AssemblyName = poco.AssemblyName;
        dto.AssemblyVersion = poco.AssemblyVersion?.ToString();
        dto.Identifier = poco.Identifier;

        return dto;
    }

    /// <summary>
    /// Converts an assembly reference DTO into a domain object.
    /// </summary>
    /// <param name="dto">The DTO to convert.</param>
    /// <returns>The converted <see cref="IBdoAssemblyReference"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoAssemblyReference ToPoco(this AssemblyReferenceDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoAssemblyReference poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified assembly reference domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The assembly reference to update.</param>
    /// <param name="dto">The source DTO.</param>
    /// <returns>The updated assembly reference instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        AssemblyReferenceDto dto)
        where T : class, IBdoAssemblyReference
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.Alias = dto.Alias;
        poco.AssemblyFileName = dto.AssemblyFileName;
        poco.AssemblyName = dto.AssemblyName;
        poco.AssemblyVersion = Version.TryParse(dto.AssemblyVersion, out var version)
            ? version
            : null;
        poco.Identifier = dto.Identifier;

        return poco;
    }
}