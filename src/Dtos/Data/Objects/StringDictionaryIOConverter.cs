using BindOpen.Data.Fluent;
using System.Linq;

namespace BindOpen.Data.Objects;

/// <summary>
/// This class represents a IO converter of dictionaries.
/// </summary>
public static class StringDictionaryIOConverter
{
    /// <summary>
    /// Converts an assembly reference poco into a DTO one.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The DTO object.</returns>
    public static StringDictionaryDto ToDto<TItem>(this IBdoDictionary<TItem> poco)
    {
        if (poco == null) return null;

        StringDictionaryDto dto = new();
        dto.UpdateFromPoco(poco);

        return dto;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="poco"></param>
    /// <returns></returns>
    public static StringDictionaryDto UpdateFromPoco<TItem>(
        this StringDictionaryDto dto,
        IBdoDictionary<TItem> poco)
    {
        if (dto == null) return null;

        if (poco == null) return dto;

        dto.Identifier = poco.Identifier;
        dto.Values = poco?.Select(value => value.ToDto()).ToList();

        return dto;
    }

    /// <summary>
    /// Converts an assembly reference DTO into a poco one.
    /// </summary>
    /// <param name="dto">The DTO to consider.</param>
    /// <returns>The poco object.</returns>
    public static IBdoDictionary<TItem> ToPoco<TItem>(
        this StringDictionaryDto dto)
    {
        if (dto == null) return null;

        var poco = new BdoDictionary<TItem>();
        poco.UpdateFromDto(dto);

        return poco;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="poco"></param>
    /// <param name="dto"></param>
    /// <returns></returns>
    public static IBdoDictionary<TItem> UpdateFromDto<TItem>(
        this IBdoDictionary<TItem> poco,
        StringDictionaryDto dto)
    {
        if (poco == null) return null;

        if (dto == null) return poco;

        poco
            .With(dto.Values?.Select(q => q.ToPoco<TItem>()).ToArray())
            .WithId(dto.Identifier);

        return poco;
    }
}
