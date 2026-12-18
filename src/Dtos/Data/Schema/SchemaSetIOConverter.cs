using BindOpen.Data.Objects;
using System.Linq;

namespace BindOpen.Data.Schema;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoSchemaSet"/> domain instances
/// and <see cref="SchemaSetDto"/> data transfer objects.
/// </summary>
public static class SchemaSetIOConverter
{
    /// <summary>
    /// Converts a schema set domain object into a DTO.
    /// </summary>
    /// <param name="poco">The <see cref="IBdoSchemaSet"/> instance to convert.</param>
    /// <returns>The converted <see cref="SchemaSetDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static SchemaSetDto ToDto(this IBdoSchemaSet poco)
    {
        if (poco is null)
        {
            return null;
        }

        SchemaSetDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified schema set DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The target <see cref="SchemaSetDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoSchemaSet"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoSchemaSet poco)
        where T : SchemaSetDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.Name = poco.Name;
        dto.Identifier = poco.Identifier;
        dto.Items = poco.Items is null ? null : [.. poco.Items.Select(q => q.ToDto())];

        return dto;
    }

    /// <summary>
    /// Converts a schema set DTO into a domain object.
    /// </summary>
    /// <param name="dto">The <see cref="SchemaSetDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoSchemaSet"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoSchemaSet ToPoco(this SchemaSetDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoSchemaSet poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified schema set domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The target <see cref="IBdoSchemaSet"/> to update.</param>
    /// <param name="dto">The source <see cref="SchemaSetDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        SchemaSetDto dto)
        where T : class, IBdoSchemaSet
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.Name = dto.Name;
        poco.Identifier = dto.Identifier;
        BdoSetExtensions.AddItems(poco, dto.Items?.Select(q => q.ToPoco()).ToArray());

        return poco;
    }
}