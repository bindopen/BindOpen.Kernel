using BindOpen.Data.Helpers;
using System.Collections.Generic;

namespace BindOpen.Data.Objects;

/// <summary>
/// Provides conversion extensions between <see cref="KeyValuePair{TKey, TValue}"/> instances
/// and <see cref="KeyValuePairDto"/> data transfer objects.
/// </summary>
public static class KeyValuePairIOConverter
{
    /// <summary>
    /// Converts a key-value pair into a <see cref="KeyValuePairDto"/>.
    /// </summary>
    /// <typeparam name="TItem">The type of the value.</typeparam>
    /// <param name="poco">The key-value pair to convert.</param>
    /// <returns>The converted <see cref="KeyValuePairDto"/>.</returns>
    public static KeyValuePairDto ToDto<TItem>(this KeyValuePair<string, TItem> poco)
    {
        var valueType = typeof(TItem).GetValueType();

        return new KeyValuePairDto
        {
            Key = poco.Key,
            Value = poco.Value.ToBdoString(valueType)
        };
    }

    /// <summary>
    /// Converts a <see cref="KeyValuePairDto"/> into a key-value pair.
    /// </summary>
    /// <typeparam name="TItem">The target type of the value.</typeparam>
    /// <param name="dto">The DTO to convert.</param>
    /// <returns>The converted <see cref="KeyValuePair{TKey, TValue}"/>.</returns>
    public static KeyValuePair<string, TItem> ToPoco<TItem>(this KeyValuePairDto dto)
    {
        if (dto is null)
        {
            return default;
        }

        var valueType = typeof(TItem).GetValueType();
        var item = dto.Value.ToObject(valueType).As<TItem>();

        return new KeyValuePair<string, TItem>(dto.Key, item);
    }
}