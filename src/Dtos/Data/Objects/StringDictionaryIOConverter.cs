using BindOpen.Data.Fluent;
using System.Collections.Generic;

namespace BindOpen.Data.Objects;

/// <summary>
/// Provides conversion extensions between <see cref="IBdoDictionary{TItem}"/> domain instances
/// and <see cref="StringDictionaryDto"/> data transfer objects.
/// </summary>
public static class StringDictionaryIOConverter
{
    /// <summary>
    /// Converts a dictionary domain object into a DTO.
    /// </summary>
    /// <typeparam name="TItem">The type of the dictionary values.</typeparam>
    /// <param name="poco">The <see cref="IBdoDictionary{TItem}"/> instance to convert.</param>
    /// <returns>The converted <see cref="StringDictionaryDto"/>, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static StringDictionaryDto ToDto<TItem>(this IBdoDictionary<TItem> poco)
    {
        if (poco is null)
        {
            return null;
        }

        StringDictionaryDto dto = new();
        return dto.UpdateFromPoco(poco);
    }

    /// <summary>
    /// Updates the specified dictionary DTO from the given domain object.
    /// </summary>
    /// <typeparam name="TItem">The type of the dictionary values.</typeparam>
    /// <param name="dto">The target <see cref="StringDictionaryDto"/> to update.</param>
    /// <param name="poco">The source <see cref="IBdoDictionary{TItem}"/> instance.</param>
    /// <returns>The updated DTO instance, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static StringDictionaryDto UpdateFromPoco<TItem>(
        this StringDictionaryDto dto,
        IBdoDictionary<TItem> poco)
    {
        if (dto is null || poco is null)
        {
            return dto;
        }

        dto.Identifier = poco.Identifier;

        if (poco.Count > 0)
        {
            List<KeyValuePairDto> values = new(poco.Count);
            foreach (var value in poco)
            {
                values.Add(value.ToDto());
            }

            dto.Values = values;
        }
        else
        {
            dto.Values = null;
        }

        return dto;
    }

    /// <summary>
    /// Converts a dictionary DTO into a domain object.
    /// </summary>
    /// <typeparam name="TItem">The type of the dictionary values.</typeparam>
    /// <param name="dto">The <see cref="StringDictionaryDto"/> instance to convert.</param>
    /// <returns>The converted <see cref="IBdoDictionary{TItem}"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static IBdoDictionary<TItem> ToPoco<TItem>(this StringDictionaryDto dto)
    {
        if (dto is null)
        {
            return null;
        }

        BdoDictionary<TItem> poco = new();
        return poco.UpdateFromDto(dto);
    }

    /// <summary>
    /// Updates the specified dictionary domain object from the given DTO.
    /// </summary>
    /// <typeparam name="TItem">The type of the dictionary values.</typeparam>
    /// <param name="poco">The target <see cref="IBdoDictionary{TItem}"/> to update.</param>
    /// <param name="dto">The source <see cref="StringDictionaryDto"/> instance.</param>
    /// <returns>The updated domain object instance, or <see langword="null"/> if <paramref name="poco"/> is <see langword="null"/>.</returns>
    public static IBdoDictionary<TItem> UpdateFromDto<TItem>(
        this IBdoDictionary<TItem> poco,
        StringDictionaryDto dto)
    {
        if (poco is null || dto is null)
        {
            return poco;
        }

        if (dto.Values is { Count: > 0 } dtoValues)
        {
            var items = new KeyValuePair<string, TItem>[dtoValues.Count];
            for (var i = 0; i < dtoValues.Count; i++)
            {
                items[i] = dtoValues[i].ToPoco<TItem>();
            }

            poco.With(items);
        }

        poco.WithId(dto.Identifier);

        return poco;
    }
}