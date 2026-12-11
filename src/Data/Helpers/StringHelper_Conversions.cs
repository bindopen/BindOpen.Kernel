using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace BindOpen.Data.Helpers;

/// <summary>
/// Provides string conversion and parsing extension methods.
/// </summary>
public static partial class StringHelper
{
    [GeneratedRegex("[^0-9a-zA-Z_]")]
    private static partial Regex NonAlphanumericRegex();

    /// <summary>
    /// Formats the date using the invariant ISO 8601 format.
    /// </summary>
    /// <param name="date">The date to format.</param>
    /// <returns>The formatted date string.</returns>
    public static string ToString(this DateTime date)
        => date.ToString(StringTokens.__DateTimeFormat, CultureInfo.InvariantCulture);

    /// <summary>
    /// Formats the nullable date using the invariant ISO 8601 format.
    /// </summary>
    /// <param name="date">The nullable date to format.</param>
    /// <returns>The formatted date string, or null if <paramref name="date"/> is null.</returns>
    public static string ToString(this DateTime? date)
        => date?.ToString(StringTokens.__DateTimeFormat, CultureInfo.InvariantCulture);

    /// <summary>
    /// Truncates the string to <paramref name="charNumber"/> characters, appending <paramref name="addedString"/> if truncated.
    /// </summary>
    /// <param name="st">The string to shorten.</param>
    /// <param name="charNumber">The maximum total length of the resulting string.</param>
    /// <param name="addedString">The suffix appended when truncation occurs.</param>
    /// <returns>The shortened string.</returns>
    public static string ToShortString(this string st, int charNumber, string addedString = "...")
    {
        if (string.IsNullOrEmpty(st) || charNumber <= 0) return string.Empty;
        if (st.Length <= charNumber) return st;

        addedString ??= string.Empty;
        int take = Math.Max(0, charNumber - addedString.Length);

        return take == 0
            ? addedString
            : string.Concat(st.AsSpan(0, take), addedString);
    }

    /// <summary>
    /// Normalizes the string by replacing any non-alphanumeric character (except '_') with '_'.
    /// </summary>
    /// <param name="st">The string to normalize.</param>
    /// <returns>The normalized string, or null if <paramref name="st"/> is null.</returns>
    public static string ToNormalizedName(this string st)
        => st == null ? null : NonAlphanumericRegex().Replace(st, "_");

    /// <summary>
    /// Converts the string to Title Case using the current culture.
    /// </summary>
    /// <param name="st">The string to convert.</param>
    /// <returns>The title-cased string.</returns>
    public static string ToTitleCasedName(this string st)
        => string.IsNullOrEmpty(st) ? st : CultureInfo.CurrentCulture.TextInfo.ToTitleCase(st);

    /// <summary>
    /// Parses the string into a CLR object matching the specified <see cref="DataValueTypes"/>.
    /// </summary>
    /// <param name="st">The string to parse.</param>
    /// <param name="valueType">The target BindOpen value type.</param>
    /// <param name="textFormat">Optional custom format string for dates or times.</param>
    /// <returns>The parsed object, or null if parsing fails or <paramref name="st"/> is null.</returns>
    public static object ToObject(this string st, DataValueTypes valueType = DataValueTypes.Any, string textFormat = null)
    {
        if (st == null) return null;

        switch (valueType)
        {
            case DataValueTypes.Any:
                if (int.TryParse(st, NumberStyles.Integer, CultureInfo.InvariantCulture, out var ai))
                    return ai;
                if (long.TryParse(st, NumberStyles.Integer, CultureInfo.InvariantCulture, out var al))
                    return al;
                if (ulong.TryParse(st, NumberStyles.Integer, CultureInfo.InvariantCulture, out var aul))
                    return aul;
                if (double.TryParse(st, NumberStyles.Any, CultureInfo.InvariantCulture, out var ad))
                    return ad;
                if (DateTime.TryParseExact(st, [StringTokens.__DateTimeFormat, StringTokens.__DateTimeFormatShort], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dt))
                    return dt;
                if (TimeSpan.TryParseExact(st, StringTokens.__TimeFormat, CultureInfo.InvariantCulture, out var ts))
                    return ts;
                if (bool.TryParse(st, out var ab))
                    return ab;
                return st;

            case DataValueTypes.Date:
                textFormat = string.IsNullOrEmpty(textFormat)
                    ? (st.Trim().Length == 10 ? StringTokens.__DateTimeFormatShort : StringTokens.__DateTimeFormat)
                    : textFormat;
                return DateTime.TryParseExact(st, textFormat, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dateTime)
                    ? dateTime
                    : null;

            case DataValueTypes.Time:
                textFormat = string.IsNullOrEmpty(textFormat) ? StringTokens.__TimeFormat : textFormat;
                return TimeSpan.TryParseExact(st, textFormat, CultureInfo.InvariantCulture, out var timeSpan)
                    ? timeSpan
                    : null;

            case DataValueTypes.Boolean:
                if (bool.TryParse(st, out var boolVal)) return boolVal;
                if (st == "1") return true;
                if (st == "0") return false;
                return null;

            case DataValueTypes.Number:
                return double.TryParse(st, NumberStyles.Any, CultureInfo.InvariantCulture, out var aDouble)
                    ? aDouble
                    : null;

            case DataValueTypes.Integer:
                return int.TryParse(st, NumberStyles.Integer, CultureInfo.InvariantCulture, out var aInt)
                    ? aInt
                    : null;

            case DataValueTypes.Long:
                return long.TryParse(st, NumberStyles.Integer, CultureInfo.InvariantCulture, out var aLong)
                    ? aLong
                    : null;

            case DataValueTypes.ULong:
                return ulong.TryParse(st, NumberStyles.Integer, CultureInfo.InvariantCulture, out var aULong)
                    ? aULong
                    : null;

            case DataValueTypes.Binary:
                try
                {
                    return Convert.FromBase64String(st);
                }
                catch (FormatException)
                {
                    return null;
                }

            default:
                return st;
        }
    }

    /// <summary>
    /// Parses the string into a nullable <see cref="DateTime"/>.
    /// </summary>
    /// <param name="st">The string to parse.</param>
    /// <param name="textFormat">Optional custom date format string.</param>
    /// <returns>The parsed <see cref="DateTime"/>, or null if parsing fails.</returns>
    public static DateTime? ToDateTime(this string st, string textFormat = null)
        => st.ToObject(DataValueTypes.Date, textFormat) as DateTime?;

    /// <summary>
    /// Parses the string into an enumeration value of type <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <param name="st">The string to parse.</param>
    /// <param name="defaultEnum">The fallback value returned if parsing fails.</param>
    /// <returns>The parsed enum value, or <paramref name="defaultEnum"/>.</returns>
    public static T ToEnum<T>(this string st, T defaultEnum = default) where T : struct, IConvertible
        => st != null && Enum.TryParse(st, ignoreCase: true, out T result) ? result : defaultEnum;
}