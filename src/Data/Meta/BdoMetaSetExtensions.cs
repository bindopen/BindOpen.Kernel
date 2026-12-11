using BindOpen.Data.Helpers;
using BindOpen.Data.Meta.Reflection;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BindOpen.Data.Meta;

/// <summary>
/// Provides extension methods for <see cref="IBdoMetaSet"/> manipulation and token formatting.
/// </summary>
public static partial class BdoMetaSetExtensions
{
    // --- Add & Insert -----------------------------------

    /// <summary>
    /// Converts and adds the specified items to the metadata set.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set.</typeparam>
    /// <param name="set">The target metadata set.</param>
    /// <param name="items">The items (metadata elements or tuples) to convert and add.</param>
    /// <returns>The updated metadata set for fluent chaining.</returns>
    public static T AddItems<T>(
        this T set,
        params object[] items)
        where T : class, IBdoMetaSet
    {
        if (set != null && items != null)
        {
            foreach (var item in items)
            {
                var meta = BdoMetaReflectionExtension.ConvertToMeta(item);
                if (meta != null)
                {
                    set.Insert(meta);
                }
            }
        }

        return set;
    }

    /// <summary>
    /// Adds a metadata item with the specified key and value to the metadata set.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set.</typeparam>
    /// <param name="set">The target metadata set.</param>
    /// <param name="key">The key of the metadata item.</param>
    /// <param name="value">The value of the metadata item.</param>
    /// <returns>The updated metadata set for fluent chaining.</returns>
    public static T AddItems<T>(
        this T set,
        string key,
        object value)
        where T : IBdoMetaSet
    {
        set?.AddItems((key, value));

        return set;
    }

    /// <summary>
    /// Adds the specified key-value pairs to the metadata set.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set.</typeparam>
    /// <param name="set">The target metadata set.</param>
    /// <param name="pairs">The key-value pairs to add.</param>
    /// <returns>The updated metadata set for fluent chaining.</returns>
    public static T AddItems<T>(
        this T set,
        params KeyValuePair<string, object>[] pairs)
        where T : IBdoMetaSet
    {
        if (set != null && pairs != null)
        {
            set.AddItems(pairs.Select(q => (q.Key, q.Value)).ToArray());
        }

        return set;
    }

    /// <summary>
    /// Adds the specified name-value tuples to the metadata set.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set.</typeparam>
    /// <param name="set">The target metadata set.</param>
    /// <param name="pairs">The name-value pairs to add.</param>
    /// <returns>The updated metadata set for fluent chaining.</returns>
    public static T AddItems<T>(
        this T set,
        params (string Name, object Value)[] pairs)
        where T : IBdoMetaSet
    {
        if (set != null && pairs != null)
        {
            foreach (var (name, value) in pairs)
            {
                var meta = BdoData.NewMeta(name, value);
                if (meta != null)
                {
                    set.Insert(meta);
                }
            }
        }

        return set;
    }

    /// <summary>
    /// Adds the specified typed name-value tuples to the metadata set.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set.</typeparam>
    /// <param name="set">The target metadata set.</param>
    /// <param name="pairs">The typed name-value triplets to add.</param>
    /// <returns>The updated metadata set for fluent chaining.</returns>
    public static T AddItems<T>(
        this T set,
        params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : IBdoMetaSet
    {
        if (set != null && pairs != null)
        {
            foreach (var (name, valueType, value) in pairs)
            {
                var meta = BdoData.NewMeta(name, valueType, value);
                if (meta != null)
                {
                    set.Insert(meta);
                }
            }
        }

        return set;
    }

    // --- Tokens -----------------------------------------

    /// <summary>
    /// Extracts token values from <paramref name="st"/> matching the placeholders defined in <paramref name="pattern"/>.
    /// </summary>
    /// <param name="st">The input string to parse.</param>
    /// <param name="pattern">The template pattern containing <c>{{token}}</c> placeholders.</param>
    /// <param name="quote">The quote character used to delimit literal segments.</param>
    /// <returns>A metadata set containing the extracted token values, or <see langword="null"/> if the string does not match the pattern.</returns>
    public static IBdoMetaSet ExtractTokenMetas(this string st, string pattern, char quote = '\'')
    {
        if (st == null || pattern == null) return null;

        var set = BdoData.NewSet();
        int tokenCount = 0;

        if (!string.IsNullOrEmpty(st))
        {
            int i = 0;
            int ii = -1;
            int ji = 0;
            string tokenName = null;

            while (i > -1)
            {
                i = pattern.IndexOfNextString("{{", i);

                if (ii == -1)
                {
                    ji = i;
                }

                if (ii > -1)
                {
                    var word = pattern.ToSubstring(ii, i == -1 ? pattern.Length - 1 : i - 1);
                    var wordst = word.ToUnquoted(quote);
                    var jj = string.IsNullOrEmpty(wordst) ? st.Length : st.IndexOfNextString(wordst, ji, quote: quote);

                    if (jj > -1)
                    {
                        var tokenValue = st.ToSubstring(ji, jj - 1).ToUnquoted(quote);
                        set.AddItems((tokenName, tokenValue));
                    }
                    ji = jj + word.Length;
                }

                if (i > -1)
                {
                    int j = pattern.IndexOfNextString("}}", i + 2, quote: quote);

                    if (j > -1)
                    {
                        tokenCount++;
                        tokenName = pattern.ToSubstring(i + 2, j - 1);
                        ii = j + 2;
                    }
                    i++;
                }
            }
        }

        return set?.Count == tokenCount ? set : null;
    }

    /// <summary>
    /// Extracts the names of all <c>{{token}}</c> placeholders present in <paramref name="pattern"/>.
    /// </summary>
    /// <param name="pattern">The template pattern to inspect.</param>
    /// <param name="quote">The quote character used to skip quoted segments.</param>
    /// <returns>An enumeration of extracted token names.</returns>
    public static IEnumerable<string> ExtractTokens(this string pattern, char quote = '\'')
    {
        var set = new List<string>();

        if (!string.IsNullOrEmpty(pattern))
        {
            int i = 0;
            int ii = -1;
            string tokenName = null;

            while (i > -1)
            {
                i = pattern.IndexOfNextString("{{", i);

                if (ii > -1)
                {
                    set.Add(tokenName);
                }

                if (i > -1)
                {
                    int j = pattern.IndexOfNextString("}}", i + 2, quote: quote);

                    if (j > -1)
                    {
                        tokenName = pattern.ToSubstring(i + 2, j - 1);
                        ii = j + 2;
                    }
                    i = j + 1;
                }
            }
        }

        return set;
    }

    /// <summary>
    /// Replaces <c>{{token}}</c> placeholders in <paramref name="pattern"/> with the corresponding values from <paramref name="metaSet"/>.
    /// </summary>
    /// <param name="pattern">The template pattern containing placeholders.</param>
    /// <param name="metaSet">The metadata set providing replacement values.</param>
    /// <param name="quote">The quote character used to skip quoted segments.</param>
    /// <returns>The formatted string with resolved tokens.</returns>
    public static string FormatFromTokens(this string pattern, IBdoMetaSet metaSet, char quote = '\'')
    {
        if (string.IsNullOrEmpty(pattern) || metaSet == null || metaSet.Count == 0)
            return pattern;

        var sb = new StringBuilder(pattern.Length);
        int cursor = 0;

        while (cursor < pattern.Length)
        {
            int i = pattern.IndexOfNextString("{{", cursor);
            if (i < 0)
            {
                sb.Append(pattern, cursor, pattern.Length - cursor);
                break;
            }

            int j = pattern.IndexOfNextString("}}", i + 2, quote: quote);
            if (j < 0)
            {
                sb.Append(pattern, cursor, pattern.Length - cursor);
                break;
            }

            sb.Append(pattern, cursor, i - cursor);

            string tokenName = pattern.ToSubstring(i + 2, j - 1);
            var meta = metaSet[tokenName];

            if (meta != null)
            {
                sb.Append(meta.GetData<string>());
            }
            else
            {
                sb.Append(pattern, i, j + 2 - i);
            }

            cursor = j + 2;
        }

        return sb.ToString();
    }
}