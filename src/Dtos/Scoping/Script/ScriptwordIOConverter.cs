using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Scoping.Fluent;

namespace BindOpen.Scoping.Script;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoScriptword"/> domain instances
/// and <see cref="ScriptwordDto"/> data transfer objects.
/// </summary>
public static class ScriptwordIOConverter
{
    /// <summary>
    /// Converts a script word domain object into a DTO.
    /// </summary>
    /// <param name="poco">The <see cref="IBdoScriptword"/> instance to convert.</param>
    /// <returns>The converted <see cref="ScriptwordDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static ScriptwordDto ToDto(this IBdoScriptword poco)
    {
        if (poco is null)
        {
            return null;
        }

        ScriptwordDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified script word DTO from the given domain object.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The target <see cref="ScriptwordDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoScriptword"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static T UpdateFromPoco<T>(
        this T dto,
        IBdoScriptword poco)
        where T : ScriptwordDto
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.MapBaseToDto(poco);
        dto.Child = poco.Child.ToDto();
        dto.MetaItems = MetaDataConverter.ToDtoList(poco.Detail?.Items);
        dto.ValueType = DataValueTypes.Any;
        dto.Text = poco.Text;
        dto.TokenKind = poco.TokenKind;

        return dto;
    }

    /// <summary>
    /// Converts a script word DTO into a domain object.
    /// </summary>
    /// <param name="dto">The <see cref="ScriptwordDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoScriptword"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoScriptword ToPoco(this ScriptwordDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoScriptword poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified script word domain object from the given DTO.
    /// </summary>
    /// <typeparam name="T">The domain object type.</typeparam>
    /// <param name="poco">The target <see cref="IBdoScriptword"/> to update.</param>
    /// <param name="dto">The source <see cref="ScriptwordDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static T UpdateFromDto<T>(
        this T poco,
        ScriptwordDto dto)
        where T : class, IBdoScriptword
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        poco.MapBaseToPoco(dto, forcedValueType: DataValueTypes.Scriptword);
        poco.Text = dto.Text;
        poco.TokenKind = dto.TokenKind;
        poco.WithChild(dto.Child.ToPoco());

        var items = MetaDataConverter.ToPocoArray(dto.MetaItems);
        if (items is not null)
        {
            poco.AddItems(items);
        }

        return poco;
    }
}