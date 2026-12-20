namespace BindOpen.Data.Conditions;

/// <summary>
/// Provides polymorphic conversion extensions between <see cref="IBdoCondition"/> domain objects and <see cref="ConditionDto"/> instances.
/// </summary>
public static class ConditionIOConverter
{
    /// <summary>
    /// Converts a condition domain object into its corresponding DTO.
    /// </summary>
    /// <param name="poco">The condition to convert.</param>
    /// <returns>The converted <see cref="ConditionDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/> or unsupported.</returns>
    public static ConditionDto ToDto(this IBdoCondition poco) => poco switch
    {
        IBdoBasicCondition basicCondition => BasicConditionIOConverter.ToDto(basicCondition),
        IBdoCompositeCondition compositeCondition => CompositeConditionIOConverter.ToDto(compositeCondition),
        IBdoExpressionCondition expressionCondition => ExpressionConditionIOConverter.ToDto(expressionCondition),
        _ => null
    };

    /// <summary>
    /// Updates the specified condition DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The DTO to update.</param>
    /// <param name="poco">The source condition.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoCondition poco)
        where T : ConditionDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        switch (dto, poco)
        {
            case (BasicConditionDto basicDto, IBdoBasicCondition basicPoco):
                BasicConditionIOConverter.UpdateFromPoco(basicDto, basicPoco);
                break;
            case (CompositeConditionDto compositeDto, IBdoCompositeCondition compositePoco):
                CompositeConditionIOConverter.UpdateFromPoco(compositeDto, compositePoco);
                break;
            case (ExpressionConditionDto expressionDto, IBdoExpressionCondition expressionPoco):
                ExpressionConditionIOConverter.UpdateFromPoco(expressionDto, expressionPoco);
                break;
            default:
                dto.Identifier = poco.Identifier;
                dto.Name = poco.Name;
                dto.ParentId = poco.Parent?.Identifier;
                break;
        }

        return dto;
    }

    /// <summary>
    /// Converts a condition DTO into its corresponding domain object.
    /// </summary>
    /// <param name="dto">The DTO to convert.</param>
    /// <returns>The converted <see cref="IBdoCondition"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/> or unsupported.</returns>
    public static IBdoCondition ToPoco(this ConditionDto dto) => dto switch
    {
        BasicConditionDto basicConditionDto => BasicConditionIOConverter.ToPoco(basicConditionDto),
        CompositeConditionDto compositeConditionDto => CompositeConditionIOConverter.ToPoco(compositeConditionDto),
        ExpressionConditionDto expressionConditionDto => ExpressionConditionIOConverter.ToPoco(expressionConditionDto),
        _ => null
    };

    /// <summary>
    /// Updates the specified condition domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The condition to update.</param>
    /// <param name="dto">The source DTO.</param>
    /// <returns>The updated condition instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        ConditionDto dto)
        where T : class, IBdoCondition
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        switch (poco, dto)
        {
            case (IBdoBasicCondition basicPoco, BasicConditionDto basicDto):
                BasicConditionIOConverter.UpdateFromDto(basicPoco, basicDto);
                break;
            case (IBdoCompositeCondition compositePoco, CompositeConditionDto compositeDto):
                CompositeConditionIOConverter.UpdateFromDto(compositePoco, compositeDto);
                break;
            case (IBdoExpressionCondition expressionPoco, ExpressionConditionDto expressionDto):
                ExpressionConditionIOConverter.UpdateFromDto(expressionPoco, expressionDto);
                break;
            default:
                poco.Identifier = dto.Identifier;
                poco.Name = dto.Name;
                poco.Parent = null;
                break;
        }

        return poco;
    }
}