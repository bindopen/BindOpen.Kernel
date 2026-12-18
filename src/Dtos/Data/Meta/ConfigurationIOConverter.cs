using BindOpen.Data.Fluent;
using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using System.Linq;

namespace BindOpen.Data.Meta;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoConfiguration"/> domain objects and <see cref="ConfigurationDto"/> instances.
/// </summary>
public static class ConfigurationIOConverter
{
    /// <summary>
    /// Converts a configuration domain object into a DTO.
    /// </summary>
    /// <param name="poco">The configuration to convert.</param>
    /// <returns>The converted <see cref="ConfigurationDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static ConfigurationDto ToDto(this IBdoConfiguration poco)
    {
        if (poco is null)
        {
            return null;
        }

        ConfigurationDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified configuration DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The DTO to update.</param>
    /// <param name="poco">The source configuration.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoConfiguration poco)
        where T : ConfigurationDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.Children = poco._Children is null ? null : [.. poco._Children.Select(q => q.ToDto())];
        dto.CreationDate = StringHelper.ToString(poco.CreationDate);
        dto.Description = poco.Description.ToDto();
        dto.Identifier = poco.Identifier;
        dto.Index = poco.Index ?? -1;
        dto.MetaItems = poco.Items is null ? null : [.. poco.Items.Select(q => q.ToDto())];
        dto.LastModificationDate = StringHelper.ToString(poco.LastModificationDate);
        dto.Name = poco.Name;
        dto.Title = poco.Title.ToDto();
        dto.UsedItemIds = poco.UsedItemIds is null ? null : [.. poco.UsedItemIds];

        return dto;
    }

    /// <summary>
    /// Converts a configuration DTO into a domain object.
    /// </summary>
    /// <param name="dto">The DTO to convert.</param>
    /// <returns>The converted <see cref="IBdoConfiguration"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoConfiguration ToPoco(this ConfigurationDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoConfiguration poco = [];
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified configuration domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The configuration to update.</param>
    /// <param name="dto">The source DTO.</param>
    /// <returns>The updated configuration instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        ConfigurationDto dto)
        where T : class, IBdoConfiguration
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.CreationDate = StringHelper.ToDateTime(dto.CreationDate);
        poco.Description = dto.Description.ToPoco<string>();
        poco.Identifier = dto.Identifier;
        poco.Index = dto.Index;
        poco.LastModificationDate = StringHelper.ToDateTime(dto.LastModificationDate);
        poco.Name = dto.Name;
        poco.Title = dto.Title.ToPoco<string>();
        poco.UsedItemIds = dto.UsedItemIds is null ? null : [.. dto.UsedItemIds];
        poco.WithChildren(dto.Children?.Select(q => q.ToPoco()).ToArray());
        poco.AddItems(dto.MetaItems?.Select(q => q.ToPoco()).ToArray());

        return poco;
    }
}