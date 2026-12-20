using BindOpen.Scoping.Script;

namespace BindOpen.Data.Objects;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoExpression"/> domain instances
/// and <see cref="ExpressionDto"/> data transfer objects.
/// </summary>
public static class ExpressionIOConverter
{
    /// <summary>
    /// Converts an expression domain object into a DTO.
    /// </summary>
    /// <param name="poco">The <see cref="IBdoExpression"/> instance to convert.</param>
    /// <returns>The converted <see cref="ExpressionDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static ExpressionDto ToDto(this IBdoExpression poco)
    {
        if (poco is null)
        {
            return null;
        }

        ExpressionDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified expression DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The target <see cref="ExpressionDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoExpression"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoExpression poco)
        where T : ExpressionDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.ExpressionKind = poco.ExpressionKind;
        dto.Identifier = poco.Identifier;
        dto.Text = poco.Text;

        if (poco is IBdoScriptword wordPoco)
        {
            if (dto.Scriptword?.Identifier != wordPoco.Identifier)
            {
                dto.Scriptword = ScriptwordIOConverter.ToDto(wordPoco);
            }
            else
            {
                dto.Scriptword ??= new();
                ScriptwordIOConverter.UpdateFromPoco(dto.Scriptword, wordPoco);
            }
        }

        return dto;
    }

    /// <summary>
    /// Converts an expression DTO into a domain object.
    /// </summary>
    /// <param name="dto">The <see cref="ExpressionDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoExpression"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoExpression ToPoco(this ExpressionDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        if (dto.ExpressionKind == BdoExpressionKind.Word)
        {
            return ScriptwordIOConverter.ToPoco(dto.Scriptword);
        }

        BdoExpression poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified expression domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The target <see cref="IBdoExpression"/> to update.</param>
    /// <param name="dto">The source <see cref="ExpressionDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        ExpressionDto dto)
        where T : class, IBdoExpression
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        if (dto.ExpressionKind == BdoExpressionKind.Word && poco is IBdoScriptword word)
        {
            ScriptwordIOConverter.UpdateFromDto(word, dto.Scriptword);
        }
        else
        {
            poco.Identifier = dto.Identifier;
            poco.ExpressionKind = dto.ExpressionKind;
            poco.Text = dto.Text;
        }

        return poco;
    }
}