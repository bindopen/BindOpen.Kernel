using BindOpen.Data.Objects;

namespace BindOpen.Data.Conditions;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoExpressionCondition"/> domain objects and <see cref="ExpressionConditionDto"/> instances.
/// </summary>
public static class ExpressionConditionIOConverter
{
    /// <summary>
    /// Converts an expression condition domain object into a DTO.
    /// </summary>
    /// <param name="poco">The expression condition to convert.</param>
    /// <returns>The converted <see cref="ExpressionConditionDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static ExpressionConditionDto ToDto(this IBdoExpressionCondition poco)
    {
        if (poco is null)
        {
            return null;
        }

        ExpressionConditionDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified expression condition DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The DTO to update.</param>
    /// <param name="poco">The source expression condition.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoExpressionCondition poco)
        where T : ExpressionConditionDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.ExpressionItem = poco.Expression.ToDto();
        dto.Identifier = poco.Identifier;
        dto.Name = poco.Name;
        dto.ParentId = poco.Parent?.Identifier;

        return dto;
    }

    /// <summary>
    /// Converts an expression condition DTO into a domain object.
    /// </summary>
    /// <param name="dto">The DTO to convert.</param>
    /// <returns>The converted <see cref="IBdoExpressionCondition"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoExpressionCondition ToPoco(this ExpressionConditionDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoExpressionCondition poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified expression condition domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The expression condition to update.</param>
    /// <param name="dto">The source DTO.</param>
    /// <returns>The updated expression condition instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        ExpressionConditionDto dto)
        where T : class, IBdoExpressionCondition
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.Expression = dto.ExpressionItem.ToPoco();
        poco.Identifier = dto.Identifier;
        poco.Name = dto.Name;
        poco.Parent = null;

        return poco;
    }
}