using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;

namespace BindOpen.Data.Schema;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoSchemaRule"/> domain instances
/// and <see cref="SchemaRuleDto"/> data transfer objects.
/// </summary>
public static class SchemaRuleIOConverter
{
    /// <summary>
    /// Converts a schema rule domain object into a DTO.
    /// </summary>
    /// <param name="poco">The <see cref="IBdoSchemaRule"/> instance to convert.</param>
    /// <returns>The converted <see cref="SchemaRuleDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static SchemaRuleDto ToDto(this IBdoSchemaRule poco)
    {
        if (poco is null)
        {
            return null;
        }

        SchemaRuleDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified schema rule DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The target <see cref="SchemaRuleDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoSchemaRule"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoSchemaRule poco)
        where T : SchemaRuleDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.Condition = poco.Condition.ToDto();
        dto.GroupId = poco.GroupId;
        dto.Identifier = poco.Identifier;
        dto.Kind = poco.Kind;
        dto.Reference = poco.Reference.ToDto();
        dto.ResultCode = poco.ResultCode;
        dto.ResultDescription = poco.ResultDescription;
        dto.ResultEventLevel = poco.ResultEventLevel;
        dto.ResultTitle = poco.ResultTitle;
        dto.Value = BdoData.NewScalar(poco.Value).ToDto();

        return dto;
    }

    /// <summary>
    /// Converts a schema rule DTO into a domain object.
    /// </summary>
    /// <param name="dto">The <see cref="SchemaRuleDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoSchemaRule"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoSchemaRule ToPoco(this SchemaRuleDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoSchemaRule poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified schema rule domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The target <see cref="IBdoSchemaRule"/> to update.</param>
    /// <param name="dto">The source <see cref="SchemaRuleDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        SchemaRuleDto dto)
        where T : class, IBdoSchemaRule
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.Condition = dto.Condition.ToPoco();
        poco.GroupId = dto.GroupId;
        poco.Identifier = dto.Identifier;
        poco.Kind = dto.Kind;
        poco.Reference = dto.Reference.ToPoco();
        poco.ResultCode = dto.ResultCode;
        poco.ResultDescription = dto.ResultDescription;
        poco.ResultEventLevel = dto.ResultEventLevel;
        poco.ResultTitle = dto.ResultTitle;
        poco.Value = dto.Value?.ToPoco();

        return poco;
    }
}