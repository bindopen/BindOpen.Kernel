using System;

namespace BindOpen.Data.Helpers;

/// <summary>
/// Provides extension methods for string quoting, slicing, and token-aware searching.
/// </summary>
public static partial class StringHelper
{
    /// <summary>
    /// Indicates whether the specified string starts and ends with the given quote character.
    /// </summary>
    /// <param name="st">The string to evaluate.</param>
    /// <param name="quote">The quote character to check.</param>
    /// <returns>True if the string is enclosed in the specified quote character; otherwise, false.</returns>
    public static bool IsQuoted(this string st, char quote = '\'')
        => !string.IsNullOrEmpty(st) && st.Length >= 2 && st[0] == quote && st[^1] == quote;

    /// <summary>
    /// Encloses the specified string in the given quote character, escaping internal occurrences by doubling them.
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
    /// Removes enclosing quote characters from the specified string and unescapes doubled internal quotes.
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
    /// Extracts a substring using inclusive start and end indices.
    /// </summary>
    /// <param name="st">The source string.</param>
    /// <param name="startIndex">The inclusive zero-based starting index.</param>
    /// <param name="endIndex">The inclusive zero-based ending index, or -1 for the end of the string.</param>
    /// <returns>The extracted substring, or null if <paramref name="st"/> is null.</returns>
    public static string ToSubstring(this string st, int startIndex, int endIndex = -1)
    {
        if (st == null) return null;

        if (startIndex < 0) startIndex = 0;
        if (endIndex == -1 || endIndex >= st.Length) endIndex = st.Length - 1;
        if (st.Length == 0 || startIndex >= st.Length || endIndex < startIndex) return string.Empty;

        return st.Substring(startIndex, endIndex - startIndex + 1);
    }

    /// <summary>
    /// Ensures the specified string starts with <paramref name="startingString"/>.
    /// </summary>
    /// <param name="st">The source string.</param>
    /// <param name="startingString">The prefix to ensure.</param>
    /// <returns>The prefixed string, or <see cref="string.Empty"/> if <paramref name="st"/> is null or empty.</returns>
    public static string StartingWith(this string st, string startingString)
    {
        if (string.IsNullOrEmpty(st)) return string.Empty;
        if (string.IsNullOrEmpty(startingString) || st.StartsWith(startingString, StringComparison.Ordinal)) return st;

        return string.Concat(startingString, st);
    }

    /// <summary>
    /// Ensures the specified string ends with <paramref name="endingString"/>.
    /// </summary>
    /// <param name="st">The source string.</param>
    /// <param name="endingString">The suffix to ensure.</param>
    /// <returns>The suffixed string, or <see cref="string.Empty"/> if <paramref name="st"/> is null or empty.</returns>
    public static string EndingWith(this string st, string endingString)
    {
        if (string.IsNullOrEmpty(st)) return string.Empty;
        if (string.IsNullOrEmpty(endingString) || st.EndsWith(endingString, StringComparison.Ordinal)) return st;

        return string.Concat(st, endingString);
    }

    /// <summary>
    /// Searches backward from <paramref name="startIndex"/> for the last occurrence of <paramref name="stv"/>,
    /// skipping quoted and bracketed sections, and updates <paramref name="startIndex"/> with the found position.
    /// </summary>
    public static void IndexOfLastString(this string st, string stv, ref int startIndex)
        => startIndex = st.IndexOfLastString(stv, startIndex);

    /// <summary>
    /// Searches backward from <paramref name="startIndex"/> for the last occurrence of <paramref name="stv"/>,
    /// skipping quoted and nested bracketed sections.
    /// </summary>
    public static int IndexOfLastString(this string st, string stv, int startIndex)
    {
        if (string.IsNullOrEmpty(st) || string.IsNullOrEmpty(stv)) return -1;

        int index = Math.Min(startIndex, st.Length - 1);
        var span = st.AsSpan();
        var target = stv.AsSpan();

        while (index >= 0)
        {
            char c = span[index];

            // Skip double-quoted sections when searching for other tokens
            if (c == '"' && stv != "\"")
            {
                int prev = st.LastIndexOf('"', index - 1);
                if (prev < 0) return -1;
                index = prev - 1;
                continue;
            }

            // Skip single-quoted sections when searching for other tokens
            if (c == '\'' && stv != "'")
            {
                int prev = st.LastIndexOf('\'', index - 1);
                if (prev < 0) return -1;
                index = prev - 1;
                continue;
            }

            // Handle nested parenthesis backward search
            if (c == ')' && stv == "(")
            {
                int depth = 1;
                index--;
                while (index >= 0 && depth > 0)
                {
                    char inner = span[index];
                    if (inner == '"' || inner == '\'')
                    {
                        int prevQuote = st.LastIndexOf(inner, index - 1);
                        if (prevQuote < 0) return -1;
                        index = prevQuote - 1;
                        continue;
                    }
                    if (inner == ')') depth++;
                    else if (inner == '(') depth--;
                    index--;
                }
                if (depth > 0) return -1;
                continue;
            }

            // Handle nested braces backward search
            if (c == '}' && stv == "{")
            {
                int depth = 1;
                index--;
                while (index >= 0 && depth > 0)
                {
                    char inner = span[index];
                    if (inner == '"' || inner == '\'')
                    {
                        int prevQuote = st.LastIndexOf(inner, index - 1);
                        if (prevQuote < 0) return -1;
                        index = prevQuote - 1;
                        continue;
                    }
                    if (inner == '}') depth++;
                    else if (inner == '{') depth--;
                    index--;
                }
                if (depth > 0) return -1;
                continue;
            }

            // Match token
            if (target.Length == 1)
            {
                if (c == target[0]) return index;
            }
            else
            {
                int start = index - target.Length + 1;
                if (start >= 0 && span.Slice(start, target.Length).Equals(target, StringComparison.Ordinal))
                {
                    return start;
                }
            }

            index--;
        }

        return -1;
    }

    /// <summary>
    /// Searches forward from <paramref name="startIndex"/> for the next occurrence of <paramref name="stv"/>,
    /// skipping quoted and nested bracketed sections.
    /// </summary>
    public static int IndexOfNextString(
        this string st,
        string stv,
        int startIndex = 0,
        StringComparison stringComparison = StringComparison.OrdinalIgnoreCase,
        char quote = '\0')
    {
        if (string.IsNullOrEmpty(st) || string.IsNullOrEmpty(stv)) return -1;

        int index = Math.Max(0, startIndex);
        int stLen = st.Length;
        int stvLen = stv.Length;
        var span = st.AsSpan();
        var target = stv.AsSpan();

        while (index < stLen)
        {
            char c = span[index];

            // Handle quoted sections
            if (quote != '\0' && c == quote && target[0] != quote)
            {
                if (index + 1 < stLen && span[index + 1] == quote)
                {
                    index += 2;
                    continue;
                }

                int next = st.IndexOf(quote, index + 1);
                if (next == -1) return -1;
                index = next + 1;
                continue;
            }

            // Nested parenthesis handling
            if (c == '(' && stv == ")")
            {
                int depth = 1;
                index++;
                while (index < stLen && depth > 0)
                {
                    char inner = span[index];
                    if (quote != '\0' && inner == quote)
                    {
                        if (index + 1 < stLen && span[index + 1] == quote)
                        {
                            index += 2;
                            continue;
                        }
                        int nextQuote = st.IndexOf(quote, index + 1);
                        if (nextQuote == -1) return -1;
                        index = nextQuote + 1;
                        continue;
                    }
                    if (inner == '(') depth++;
                    else if (inner == ')') depth--;
                    index++;
                }
                if (depth > 0) return -1;
                continue;
            }

            // Nested double-braces handling {{ ... }}
            if (stv == "}}" && index + 1 < stLen && span[index] == '{' && span[index + 1] == '{')
            {
                int depth = 1;
                index += 2;
                while (index < stLen && depth > 0)
                {
                    if (quote != '\0' && span[index] == quote)
                    {
                        if (index + 1 < stLen && span[index + 1] == quote)
                        {
                            index += 2;
                            continue;
                        }
                        int nextQuote = st.IndexOf(quote, index + 1);
                        if (nextQuote == -1) return -1;
                        index = nextQuote + 1;
                        continue;
                    }
                    if (index + 1 < stLen && span[index] == '{' && span[index + 1] == '{')
                    {
                        depth++;
                        index += 2;
                        continue;
                    }
                    if (index + 1 < stLen && span[index] == '}' && span[index + 1] == '}')
                    {
                        depth--;
                        index += 2;
                        continue;
                    }
                    index++;
                }
                if (depth > 0) return -1;
                continue;
            }

            // Nested single-braces handling { ... }
            if (stv == "}" && c == '{')
            {
                int depth = 1;
                index++;
                while (index < stLen && depth > 0)
                {
                    char inner = span[index];
                    if (quote != '\0' && inner == quote)
                    {
                        if (index + 1 < stLen && span[index + 1] == quote)
                        {
                            index += 2;
                            continue;
                        }
                        int nextQuote = st.IndexOf(quote, index + 1);
                        if (nextQuote == -1) return -1;
                        index = nextQuote + 1;
                        continue;
                    }
                    if (inner == '{') depth++;
                    else if (inner == '}') depth--;
                    index++;
                }
                if (depth > 0) return -1;
                continue;
            }

            // Check for match at current position
            if (index <= stLen - stvLen && span.Slice(index, stvLen).Equals(target, stringComparison))
            {
                return index;
            }

            index++;
        }

        return -1;
    }
}