using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace BindOpen.Data.Helpers;

/// <summary>
/// Provides utility and extension methods for string manipulation.
/// </summary>
public static partial class StringHelper
{
    private const string PasswordAlphabet = "abcdefghijkmnpqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private const string DefaultRandomAlphabet = "abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ0123456789!@$?_-";

    [GeneratedRegex("[/+=]")]
    private static partial Regex Base64PaddingRegex();

    [GeneratedRegex(@"\d+")]
    private static partial Regex DigitsRegex();

    [GeneratedRegex("^[a-zA-Z0-9_]+$")]
    private static partial Regex ValidNameRegex();

    /// <summary>
    /// Generates a cryptographically secure random password of the exact requested length,
    /// excluding visually ambiguous characters (0, O, 1, l, I).
    /// </summary>
    /// <param name="charNumber">The character count of the generated password.</param>
    /// <returns>The generated password.</returns>
    public static string GeneratePassword(int charNumber)
    {
        if (charNumber <= 0) return string.Empty;

        return string.Create(charNumber, PasswordAlphabet, static (span, alphabet) =>
        {
            RandomNumberGenerator.GetItems(alphabet.AsSpan(), span);
        });
    }

    /// <summary>
    /// Gets the number of non-overlapping occurrences of a specified substring in the specified string.
    /// </summary>
    public static int CountOccurences(this string st, string subString)
    {
        ArgumentNullException.ThrowIfNull(st);
        if (string.IsNullOrEmpty(subString))
            throw new ArgumentException("subString cannot be null or empty", nameof(subString));

        int count = 0;
        int i = 0;
        while ((i = st.IndexOf(subString, i, StringComparison.Ordinal)) != -1)
        {
            i += subString.Length;
            count++;
        }

        return count;
    }

    /// <summary>
    /// Validates that the string contains only alphanumeric characters or underscores within the specified length limit.
    /// </summary>
    public static bool CheckNameFormat(this string stringValue, int limitSize)
    {
        if (stringValue == null || limitSize < 0 || stringValue.Length > limitSize)
            return false;

        return stringValue.Length == 0 || ValidNameRegex().IsMatch(stringValue);
    }

    /// <summary>
    /// Hashes the string using the specified hash algorithm name (e.g., SHA256, SHA384, SHA512).
    /// </summary>
    public static string HashString(this string st, string hashName)
    {
        ArgumentNullException.ThrowIfNull(hashName);

        byte[] input = System.Text.Encoding.UTF8.GetBytes(st ?? string.Empty);
        byte[] bytes = hashName.ToUpperInvariant() switch
        {
            "SHA256" => SHA256.HashData(input),
            "SHA384" => SHA384.HashData(input),
            "SHA512" => SHA512.HashData(input),
            "SHA1" => SHA1.HashData(input),
            "MD5" => MD5.HashData(input),
            _ => throw new ArgumentException("Unrecognized hash name", nameof(hashName))
        };

        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// Sanitizes the specified string by removing carriage return and line feed characters.
    /// </summary>
    public static string Sanitize(this string st)
    {
        return st?.Replace("\r", string.Empty).Replace("\n", string.Empty);
    }

    /// <summary>
    /// Generates a new lowercase GUID string.
    /// </summary>
    public static string NewGuid()
    {
        return Guid.NewGuid().ToString("D", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Generates a new URL-safe short ID.
    /// </summary>
    public static string NewShortId()
    {
        return Base64PaddingRegex().Replace(Convert.ToBase64String(Guid.NewGuid().ToByteArray()), string.Empty);
    }

    /// <summary>
    /// Concatenates the two specified strings only if the second one starts with the specified character(s). Returns the second string otherwise.
    /// </summary>
    public static string Concatenate(this string st1, string st2, string charString = null)
    {
        st1 ??= string.Empty;
        st2 ??= string.Empty;

        if (charString == null)
        {
            return string.Concat(st1, st2);
        }

        if (st2.StartsWith(charString, StringComparison.Ordinal))
        {
            return string.Concat(st1, st2.AsSpan(charString.Length));
        }

        return st2;
    }

    /// <summary>
    /// Sets the first string as the second one if the specified condition is satisfied.
    /// </summary>
    public static string If(this string st1, bool condition, string st2)
    {
        return condition ? st2 : st1;
    }

    /// <summary>
    /// Concatenates the first string with the second one if the specified condition is satisfied.
    /// </summary>
    public static string ConcatenateIf(this string st1, bool condition, string st2)
    {
        return condition ? string.Concat(st1, st2) : st1;
    }

    /// <summary>
    /// Concatenates the first string with the second only if the first one is not empty.
    /// </summary>
    public static string ConcatenateIfFirstNotEmpty(this string st1, string st2)
    {
        return !string.IsNullOrEmpty(st1) ? string.Concat(st1, st2) : st1;
    }

    /// <summary>
    /// Concatenates the first string with the second only if the second one is not empty.
    /// </summary>
    public static string ConcatenateIfSecondNotEmpty(this string st1, string st2)
    {
        return !string.IsNullOrEmpty(st2) ? string.Concat(st1, st2) : st1;
    }

    /// <summary>
    /// Gets a random string from the specified character list with the specified length pattern.
    /// </summary>
    public static string GetRandomString(
        string pattern = "{{char1,8}}",
        params string[] charLists)
    {
        var currentCharList = (charLists is { Length: > 0 } && !string.IsNullOrEmpty(charLists[0]))
            ? charLists[0]
            : DefaultRandomAlphabet;

        int currentLength = 8;
        if (!string.IsNullOrEmpty(pattern))
        {
            var m = DigitsRegex().Match(pattern);
            if (m.Success && int.TryParse(m.Value, CultureInfo.InvariantCulture, out var parsed) && parsed >= 0)
            {
                currentLength = parsed;
            }
        }

        if (currentLength == 0 || currentCharList.Length == 0)
            return string.Empty;

        return string.Create(currentLength, currentCharList, static (span, chars) =>
        {
            RandomNumberGenerator.GetItems(chars.AsSpan(), span);
        });
    }
}