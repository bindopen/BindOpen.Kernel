using BindOpen.Data.Fluent;
using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using System.Linq;

namespace BindOpen.Data.Schema;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoDefinition"/> domain instances
/// and <see cref="DefinitionDto"/> data transfer objects.
/// </summary>
public static class DefinitionIOConverter
{
    /// <summary>
    /// Converts a definition domain object into a DTO.
    /// </summary>
    /// <param name="poco">The <see cref="IBdoDefinition"/> instance to convert.</param>
    /// <returns>The converted <see cref="DefinitionDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static DefinitionDto ToDto(this IBdoDefinition poco)
    {
        if (poco is null)
        {
            return null;
        }

        DefinitionDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified definition DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The target <see cref="DefinitionDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoDefinition"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoDefinition poco)
        where T : DefinitionDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.Children = poco._Children is null ? null : [.. poco._Children.Select(q => q.ToDto())];
        dto.CreationDate = StringHelper.ToString(poco.CreationDate);
        dto.Description = poco.Description.ToDto();
        dto.Identifier = poco.Identifier;
        dto.Items = poco.Items is null ? null : [.. poco.Items.Select(q => q.ToDto())];
        dto.LastModificationDate = StringHelper.ToString(poco.LastModificationDate);
        dto.Name = poco.Name;
        dto.Title = poco.Title.ToDto();
        dto.UsedItemIds = poco.UsedItemIds is null ? null : [.. poco.UsedItemIds];

        return dto;
    }

    /// <summary>
    /// Converts a definition DTO into a domain object.
    /// </summary>
    /// <param name="dto">The <see cref="DefinitionDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoDefinition"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoDefinition ToPoco(this DefinitionDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoDefinition poco = [];
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified definition domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The target <see cref="IBdoDefinition"/> to update.</param>
    /// <param name="dto">The source <see cref="DefinitionDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        DefinitionDto dto)
        where T : class, IBdoDefinition
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.CreationDate = StringHelper.ToDateTime(dto.CreationDate);
        poco.Description = dto.Description.ToPoco<string>();
        poco.Identifier = dto.Identifier;
        poco.LastModificationDate = StringHelper.ToDateTime(dto.LastModificationDate);
        poco.Name = dto.Name;
        poco.Title = dto.Title.ToPoco<string>();
        poco.UsedItemIds = dto.UsedItemIds is null ? null : [.. dto.UsedItemIds];
        poco.WithChildren(dto.Children?.Select(q => q.ToPoco()).ToArray());
        BdoSetExtensions.AddItems(poco, dto.Items?.Select(q => q.ToPoco()).ToArray());

        return poco;
    }
}