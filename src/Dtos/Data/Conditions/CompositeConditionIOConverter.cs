using BindOpen.Data.Objects;
using System.Collections.Generic;

namespace BindOpen.Data.Conditions;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoCompositeCondition"/> domain objects and <see cref="CompositeConditionDto"/> instances.
/// </summary>
public static class CompositeConditionIOConverter
{
    /// <summary>
    /// Converts a composite condition domain object into a DTO.
    /// </summary>
    /// <param name="poco">The composite condition to convert.</param>
    /// <returns>The converted <see cref="CompositeConditionDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static CompositeConditionDto ToDto(this IBdoCompositeCondition poco)
    {
        if (poco is null)
        {
            return null;
        }

        CompositeConditionDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified composite condition DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The DTO to update.</param>
    /// <param name="poco">The source composite condition.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoCompositeCondition poco)
        where T : CompositeConditionDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.CompositionKind = poco.CompositionKind;

        if (poco._Children is { Count: > 0 } children)
        {
            List<ConditionDto> items = new(children.Count);
            foreach (var child in children)
            {
                items.Add(child.ToDto());
            }

            dto.Children = items;
        }
        else
        {
            dto.Children = null;
        }

        dto.Identifier = poco.Identifier;
        dto.Name = poco.Name;
        dto.ParentId = poco.Parent?.Identifier;

        return dto;
    }

    /// <summary>
    /// Converts a composite condition DTO into a domain object.
    /// </summary>
    /// <param name="dto">The DTO to convert.</param>
    /// <returns>The converted <see cref="IBdoCompositeCondition"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoCompositeCondition ToPoco(this CompositeConditionDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoCompositeCondition poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified composite condition domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The composite condition to update.</param>
    /// <param name="dto">The source DTO.</param>
    /// <returns>The updated composite condition instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        CompositeConditionDto dto)
        where T : class, IBdoCompositeCondition
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.CompositionKind = dto.CompositionKind;

        if (dto.Children is { Count: > 0 } children)
        {
            var items = new IBdoCondition[children.Count];
            for (var i = 0; i < children.Count; i++)
            {
                items[i] = children[i].ToPoco();
            }

            poco._Children = new BdoSet<IBdoCondition>(items);
        }
        else
        {
            poco._Children = new BdoSet<IBdoCondition>();
        }

        poco.Identifier = dto.Identifier;
        poco.Name = dto.Name;
        poco.Parent = null;

        return poco;
    }
}