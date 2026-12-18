using BindOpen.Data.Assemblies;
using BindOpen.Data.Fluent;
using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Meta.Reflection;
using BindOpen.Data.Objects;
using System.Linq;

namespace BindOpen.Data.Schema;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoSchema"/> domain instances
/// and <see cref="SchemaDto"/> data transfer objects.
/// </summary>
public static class SchemaIOConverter
{
    /// <summary>
    /// Converts a schema domain object into a DTO.
    /// </summary>
    /// <param name="poco">The <see cref="IBdoSchema"/> instance to convert.</param>
    /// <returns>The converted <see cref="SchemaDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static SchemaDto ToDto(this IBdoSchema poco)
    {
        if (poco is null)
        {
            return null;
        }

        SchemaDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified schema DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The target <see cref="SchemaDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoSchema"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoSchema poco)
        where T : SchemaDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.Aliases = poco.Aliases is null ? null : [.. poco.Aliases];
        dto.AvailableDataModes = poco.AvailableDataModes is null ? null : [.. poco.AvailableDataModes];
        dto.Children = poco._Children is null ? null : [.. poco._Children.Select(q => q.ToDto())];
        dto.ClassReference = poco.DataType.IsSpecified() ? poco.DataType.ToDto() : null;
        dto.DefinitionUniqueName = poco.DataType?.DefinitionUniqueName;
        dto.Description = poco.Description.ToDto();
        dto.DefaultItems = poco.DefaultData?.ToObjectList()?.Select(q => q?.ToMeta().ToDto()).ToList();
        dto.Index = poco.Index == -1 ? null : poco.Index;
        dto.Identifier = poco.Identifier;
        dto.MaxDataItemNumber = poco.MaxDataItemNumber == -1 ? null : (int?)poco.MaxDataItemNumber;
        dto.MinDataItemNumber = poco.MinDataItemNumber == 0 ? null : (int?)poco.MinDataItemNumber; dto.Name = poco.Name;
        dto.Reference = poco.Reference.ToDto();
        dto.Rules = poco.RuleSet is null ? null : [.. poco.RuleSet.Select(q => q.ToDto())];
        dto.Title = poco.Title.ToDto();
        dto.ValueType = poco.DataType?.ValueType ?? DataValueTypes.Any;

        return dto;
    }

    /// <summary>
    /// Converts a schema DTO into a domain object.
    /// </summary>
    /// <param name="dto">The <see cref="SchemaDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoSchema"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoSchema ToPoco(this SchemaDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoSchema poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified schema domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The target <see cref="IBdoSchema"/> to update.</param>
    /// <param name="dto">The source <see cref="SchemaDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        SchemaDto dto)
        where T : class, IBdoSchema
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        var aliases = dto.Aliases?.Count > 0 ? dto.Aliases.ToArray() : null;
        var availableDataModes = dto.AvailableDataModes?.Count > 0 ? dto.AvailableDataModes.ToArray() : null;
        var children = dto.Children?.Count > 0 ? dto.Children.Select(q => q.ToPoco()).ToArray() : null;
        var items = dto.Items?.Count > 0 ? dto.Items.Select(q => q.ToPoco()).ToArray() : null;
        var rules = dto.Rules?.Count > 0 ? dto.Rules.Select(q => q.ToPoco()).ToArray() : null;

        poco.Aliases = aliases;
        poco.AvailableDataModes = availableDataModes;
        poco.DataType = new BdoDataType(dto.ClassReference?.ToPoco())
        {
            DefinitionUniqueName = dto.DefinitionUniqueName,
            Identifier = dto.Identifier,
            ValueType = dto.ValueType
        };

        poco
            .WithChildren(children)
            .WithDescription(dto.Description.ToPoco<string>())
            .WithDetail(dto.Detail.ToPoco())
            .AddItems(items)
            .WithReference(dto.Reference.ToPoco())
            .WithRules(rules)
            .WithTitle(dto.Title.ToPoco<string>());

        return poco;
    }
}