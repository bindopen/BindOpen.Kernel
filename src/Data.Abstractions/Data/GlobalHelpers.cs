using BindOpen.Data.Meta;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace BindOpen.Data;

/// <summary>
/// Provides public constants and lightweight utility extensions required by
/// the interfaces and extension methods within <c>BindOpen.Data.Abstractions</c>.
/// </summary>
public static class GlobalHelpers
{
    /// <summary>
    /// Safely casts the specified object to the target type.
    /// </summary>
    /// <typeparam name="Q">The target type for the cast.</typeparam>
    /// <param name="obj">The object to cast.</param>
    /// <returns>The cast object if compatible; otherwise, <see langword="default"/>.</returns>
    public static Q As<Q>(this object obj)
    {
        return obj is Q q ? q : default;
    }

    /// <summary>
    /// Returns a normalized BindOpen key for the specified object.
    /// </summary>
    /// <param name="obj">The object to extract a key from.</param>
    /// <returns>The normalized key string, or <see cref="string.Empty"/> when unavailable.</returns>
    public static string ToBdoKey(this object obj)
    {
        if (obj == null || obj is DBNull)
            return string.Empty;

        if (obj is string s)
            return s;

        if (obj is IReferenced referenced)
        {
            var key = referenced.Key();
            if (key == null && obj is IBdoMetaObject meta)
            {
                key = (meta.GetData() as IReferenced)?.Key();
            }

            return key ?? string.Empty;
        }

        if (obj is KeyValuePair<string, string> kvp)
            return kvp.Key;

        var objType = obj.GetType();
        if (objType.IsGenericType && objType.GetGenericTypeDefinition() == typeof(KeyValuePair<,>))
        {
            var keyValue = objType.GetProperty("Key")?.GetValue(obj);
            if (keyValue != null)
                return keyValue.ToString() ?? string.Empty;
        }

        return obj.ToString() ?? string.Empty;
    }

    /// <summary>
    /// Determines whether the BindOpen keys representing two objects are equal (case-insensitive).
    /// </summary>
    /// <param name="object1">The first object to compare.</param>
    /// <param name="object2">The second object to compare.</param>
    /// <returns><see langword="true"/> if both keys are equal; otherwise, <see langword="false"/>.</returns>
    public static bool BdoKeyEquals(this object object1, object object2)
    {
        if (ReferenceEquals(object1, object2))
            return true;

        if (object1 == null || object2 == null)
            return false;

        return string.Equals(
            object1.ToBdoKey(),
            object2.ToBdoKey(),
            StringComparison.OrdinalIgnoreCase);
    }


    /// <summary>
    /// Encloses the specified string in the given quote character, escaping public occurrences by doubling them.
    /// </summary>
    /// <param name="st">The string to quote.</param>
    /// <param name="quote">The quote character to use.</param>
    /// <returns>The quoted string.</returns>
    public static string ToQuoted(this string st, char quote = '\'')
    {
        string qStr = quote.ToString();
        string escaped = (st ?? string.Empty).Replace(qStr, string.Concat(qStr, qStr), StringComparison.Ordinal);
        return string.Concat(qStr, escaped, qStr);
    }

    /// <summary>
    /// Removes enclosing quote characters from the specified string and unescapes doubled public quotes.
    /// </summary>
    /// <param name="st">The string to unquote.</param>
    /// <param name="quote">The quote character to remove.</param>
    /// <returns>The unquoted string, or the original string if not quoted.</returns>
    public static string ToUnquoted(this string st, char quote = '\'')
    {
        if (st == null || !st.IsQuoted(quote)) return st;

        var inner = st.AsSpan(1, st.Length - 2);
        if (inner.IsEmpty) return string.Empty;

        string qStr = quote.ToString();
        return inner.ToString().Replace(string.Concat(qStr, qStr), qStr, StringComparison.Ordinal);
    }

    /// <summary>
    /// Indicates whether the specified string starts and ends with the given quote character.
    /// </summary>
    /// <param name="st">The string to evaluate.</param>
    /// <param name="quote">The quote character to check.</param>
    /// <returns>True if the string is enclosed in the specified quote character; otherwise, false.</returns>
    public static bool IsQuoted(this string st, char quote = '\'')
        => !string.IsNullOrEmpty(st) && st.Length >= 2 && st[0] == quote && st[^1] == quote;

    /// <summary>
    /// Generates a new lowercase GUID string.
    /// </summary>
    public static string NewGuid()
    {
        return Guid.NewGuid().ToString("D", CultureInfo.InvariantCulture);
    }
}