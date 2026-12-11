using BindOpen.Data.Assemblies;

namespace BindOpen.Data.Assemblies;

/// <summary>
/// This class represents a IO converter of class references.
/// </summary>
public static class ClassReferenceIOConverter
{
    /// <summary>
    /// Converts a class reference poco into a DTO one.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The DTO object.</returns>
    public static ClassReferenceDto ToDto(this IBdoClassReference poco)
    {
        if (poco == null) return null;

        ClassReferenceDto dto = new();
        dto.UpdateFromPoco(poco);

        return dto;
    }

    /// <summary>
    /// Updates the specified class reference DTO from the specified poco.
    /// </summary>
    /// <param name="dto">The DTO to update.</param>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>Returns the specified DTO.</returns>
    public static ClassReferenceDto UpdateFromPoco(
        this ClassReferenceDto dto,
        IBdoClassReference poco)
    {
        if (dto == null) return null;

        if (poco == null) return dto;

        dto.UpdateFromPoco(poco as IBdoAssemblyReference);
        dto.ClassName = poco.ClassName;

        return dto;
    }

    /// <summary>
    /// Converts a class reference DTO into a poco one.
    /// </summary>
    /// <param name="dto">The DTO to consider.</param>
    /// <returns>The poco object.</returns>
    public static IBdoClassReference ToPoco(
        this ClassReferenceDto dto)
    {
        if (dto == null) return null;

        BdoClassReference poco = new();
        poco.UpdateFromDto(dto);

        return poco;
    }

    /// <summary>
    /// Updates the specified class reference poco from the specified DTO.
    /// </summary>
    /// <param name="poco">The poco to update.</param>
    /// <param name="dto">The DTO to consider.</param>
    /// <returns>Returns the specified poco.</returns>
    public static IBdoClassReference UpdateFromDto(
        this IBdoClassReference poco,
        ClassReferenceDto dto)
    {
        if (poco == null) return null;

        if (dto == null) return poco;

        poco.UpdateFromDto(dto as AssemblyReferenceDto);
        poco.ClassName = dto.ClassName;

        return poco;
    }
}
