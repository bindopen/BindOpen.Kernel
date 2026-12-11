using BindOpen.Data.Helpers;
using BindOpen.Data.Meta.Reflection;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Meta;

/// <summary>
/// 
/// </summary>
public static partial class BdoMetaSetExtensions
{
    /// <summary>
    /// Sets the specified single item of this instance.
    /// </summary>
    /// <param name="set">The set parameter.</param>
    /// <param name="items">The items to apply to this instance.</param>
    /// <remarks>Items of this instance must be allowed and must not be forbidden. Otherwise, the values will be the default ones..</remarks>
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
                set.AddItems(meta);
            }
        }
        return set;
    }

    /// <summary>
    /// Adds the specified item.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="key">The key parameter.</param>
    /// <param name="set">The set parameter.</param>
    /// <param name="items">The items of the item to add.</param>
    /// <returns>Returns the new item that has been added.
    /// Returns null if the new item is null or else its name is null.</returns>
    /// <remarks>The new item must have a name.</remarks>
    public static T AddItems<T>(
       this T set,
       string key,
       object value)
       where T : IBdoMetaSet
    {
        set.AddItems((key, value));

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance.
    /// </summary>
    /// <param name="list">The list parameter.</param>
    /// <param name="pairs">The value to add.</param>
    public static T AddItems<T>(
        this T list,
        params KeyValuePair<string, object>[] pairs)
        where T : IBdoMetaSet
    {
        list.AddItems(pairs.Select(q => (q.Key, q.Value)).ToArray());

        return list;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="pairs">The pairs parameter.</param>
    /// <param name="list">The list parameter.</param>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T AddItems<T>(
        this T list,
        params (string Name, object Value)[] pairs)
        where T : IBdoMetaSet
    {
        if (list != null)
        {
            foreach (var (Name, Value) in pairs)
            {
                list.AddItems(BdoData.NewMeta(Name, Value));
            }
        }

        return list;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="pairs">The pairs parameter.</param>
    /// <param name="list">The list parameter.</param>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T AddItems<T>(
        this T list,
        params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : IBdoMetaSet
    {
        if (list != null)
        {
            foreach (var (Name, ValueType, Value) in pairs)
            {
                list.AddItems(BdoData.NewMeta(Name, ValueType, Value));
            }
        }

        return list;
    }

    // Tokens

    /// <summary>
    /// Gets the quoted string.
    /// </summary>
    /// <param name="quote">The quote parameter.</param>
    /// <param name="pattern">The pattern parameter.</param>
    /// <param name="st">The string to normalize.</param>
    /// <returns>Returns the quoted string.</returns>
    public static IBdoMetaSet ExtractTokenMetas(this string st, string pattern, char quote = '\'')
    {
        if (st == null || pattern == null) return null;

        var set = BdoData.NewSet();
        int tokenCount = 0;

        if (!string.IsNullOrEmpty(st) && pattern != null)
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
    /// Gets the quoted string.
    /// </summary>
    /// <param name="quote">The quote parameter.</param>
    /// <param name="pattern">The pattern parameter.</param>
    /// <param name="st">The string to normalize.</param>
    /// <returns>Returns the quoted string.</returns>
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
    /// Formats the specified string replacing the specified index by the specified string.
    /// </summary>
    /// <param name="quote">The quote parameter.</param>
    /// <param name="metaSet">The metaSet parameter.</param>
    /// <param name="pattern">The pattern parameter.</param>
    /// <param name="st">The string to consider.</param>
    /// <param name="index">The index to consider.</param>
    /// <param name="replaceString">The replacement string to consider.</param>
    /// <param name="wholeReplaceString">The whole replacement string to consider.</param>
    /// <example>The string should be formated this way: {0} {1} or { .. {0} .. } { .. {1} .. } and so on.</example>
    /// <returns>The formated string.</returns>
    public static string FormatFromTokens(this string pattern, IBdoMetaSet metaSet, char quote = '\'')
    {
        if (string.IsNullOrEmpty(pattern) || metaSet == null || metaSet.Count == 0)
            return pattern;

        var sb = new System.Text.StringBuilder(pattern.Length);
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
