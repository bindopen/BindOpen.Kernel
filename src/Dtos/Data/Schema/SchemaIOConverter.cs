using BindOpen.Data.Assemblies;
using BindOpen.Data.Fluent;
using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Meta.Reflection;
using BindOpen.Data.Objects;
using System.Collections.Generic;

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

        dto.Aliases = poco.Aliases is { Count: > 0 } aliases ? new List<string>(aliases) : null;
        dto.AvailableDataModes = poco.AvailableDataModes is { Count: > 0 } modes ? new List<DataMode>(modes) : null;

        if (poco._Children is { Count: > 0 } children)
        {
            List<SchemaDto> childDtos = new(children.Count);
            foreach (var child in children)
            {
                childDtos.Add(child.ToDto());
            }

            dto.Children = childDtos;
        }
        else
        {
            dto.Children = null;
        }

        dto.ClassReference = poco.DataType.IsSpecified() ? poco.DataType.ToDto() : null;
        dto.DefinitionUniqueName = poco.DataType?.DefinitionUniqueName;
        dto.Description = poco.Description.ToDto();

        if (poco.DefaultData?.ToObjectList() is { Count: > 0 } defaultList)
        {
            List<MetaDataDto> defaultItems = new(defaultList.Count);
            for (var i = 0; i < defaultList.Count; i++)
            {
                defaultItems.Add(defaultList[i]?.ToMeta().ToDto());
            }

            dto.DefaultItems = defaultItems;
        }
        else
        {
            dto.DefaultItems = null;
        }

        dto.Index = poco.Index == -1 ? null : poco.Index;
        dto.Identifier = poco.Identifier;
        dto.MaxDataItemNumber = poco.MaxDataItemNumber == -1 ? null : (int?)poco.MaxDataItemNumber;
        dto.MinDataItemNumber = poco.MinDataItemNumber == 0 ? null : (int?)poco.MinDataItemNumber; dto.Name = poco.Name;
        dto.Reference = poco.Reference.ToDto();

        if (poco.RuleSet is { Count: > 0 } ruleSet)
        {
            List<SchemaRuleDto> ruleDtos = new(ruleSet.Count);
            foreach (var rule in ruleSet)
            {
                ruleDtos.Add(rule.ToDto());
            }

            dto.Rules = ruleDtos;
        }
        else
        {
            dto.Rules = null;
        }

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

        IBdoSchema[] children = null;
        if (dto.Children is { Count: > 0 } dtoChildren)
        {
            children = new IBdoSchema[dtoChildren.Count];
            for (var i = 0; i < dtoChildren.Count; i++)
            {
                children[i] = dtoChildren[i].ToPoco();
            }
        }

        IBdoSchema[] items = null;
        if (dto.Items is { Count: > 0 } dtoItems)
        {
            items = new IBdoSchema[dtoItems.Count];
            for (var i = 0; i < dtoItems.Count; i++)
            {
                items[i] = dtoItems[i].ToPoco();
            }
        }

        IBdoSchemaRule[] rules = null;
        if (dto.Rules is { Count: > 0 } dtoRules)
        {
            rules = new IBdoSchemaRule[dtoRules.Count];
            for (var i = 0; i < dtoRules.Count; i++)
            {
                rules[i] = dtoRules[i].ToPoco();
            }
        }

        poco.Aliases = dto.Aliases is { Count: > 0 } dtoAliases ? dtoAliases.ToArray() : null;
        poco.AvailableDataModes = dto.AvailableDataModes is { Count: > 0 } dtoModes ? dtoModes.ToArray() : null;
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