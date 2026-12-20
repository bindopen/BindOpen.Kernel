using BindOpen.Data.Meta;

namespace BindOpen.Data.Conditions;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoBasicCondition"/> domain objects and <see cref="BasicConditionDto"/> instances.
/// </summary>
public static class BasicConditionIOConverter
{
    /// <summary>
    /// Converts a basic condition domain object into a DTO.
    /// </summary>
    /// <param name="poco">The basic condition to convert.</param>
    /// <returns>The converted <see cref="BasicConditionDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static BasicConditionDto ToDto(this IBdoBasicCondition poco)
    {
        if (poco is null)
        {
            return null;
        }

        BasicConditionDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified basic condition DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The DTO to update.</param>
    /// <param name="poco">The source basic condition.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoBasicCondition poco)
        where T : BasicConditionDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.ArgumentMetaData1 = poco.Argument1.ToDto();
        dto.ArgumentMetaData2 = poco.Argument2.ToDto();
        dto.Identifier = poco.Identifier;
        dto.Name = poco.Name;
        dto.Operator = poco.Operator;
        dto.ParentId = poco.Parent?.Identifier;

        return dto;
    }

    /// <summary>
    /// Converts a basic condition DTO into a domain object.
    /// </summary>
    /// <param name="dto">The DTO to convert.</param>
    /// <returns>The converted <see cref="IBdoBasicCondition"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoBasicCondition ToPoco(this BasicConditionDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoBasicCondition poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified basic condition domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The basic condition to update.</param>
    /// <param name="dto">The source DTO.</param>
    /// <returns>The updated basic condition instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        BasicConditionDto dto)
        where T : class, IBdoBasicCondition
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.Argument1 = dto.ArgumentMetaData1.ToPoco();
        poco.Argument2 = dto.ArgumentMetaData2.ToPoco();
        poco.Identifier = dto.Identifier;
        poco.Name = dto.Name;
        poco.Operator = dto.Operator;
        poco.Parent = null;

        return poco;
    }
}