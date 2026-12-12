using System;
using System.Collections.Concurrent;
using System.Threading;

namespace BindOpen.Scoping.Script;

/// <summary>
/// Centralizes bounded thread-safe caching for parsed <see cref="IBdoScriptword"/> AST chains
/// and zero-allocation span helpers for lexical parsing.
/// </summary>
internal static class BdoScriptAstCache
{
    private const int MaxEntries = 2048;
    private static readonly ConcurrentDictionary<string, IBdoScriptword> Cache = new(StringComparer.Ordinal);
    private static int _count;

    public static bool TryGet(string script, out IBdoScriptword word)
    {
        if (string.IsNullOrEmpty(script))
        {
            word = null;
            return false;
        }

        return Cache.TryGetValue(script, out word);
    }

    public static void Add(string script, IBdoScriptword word)
    {
        if (string.IsNullOrEmpty(script) || word == null)
            return;

        if (Volatile.Read(ref _count) >= MaxEntries)
        {
            Cache.Clear();
            Interlocked.Exchange(ref _count, 0);
        }

        if (Cache.TryAdd(script, word))
        {
            Interlocked.Increment(ref _count);
        }
    }

    public static void Clear()
    {
        Cache.Clear();
        Interlocked.Exchange(ref _count, 0);
    }

    public static bool IsSingleQuoted(ReadOnlySpan<char> span)
        => span.Length >= 2 && span[0] == '\'' && span[^1] == '\'';

    public static string UnescapeSingleQuotedLiteral(ReadOnlySpan<char> quotedSpan)
    {
        var inner = quotedSpan[1..^1];
        if (inner.IndexOf('\'') < 0)
            return inner.ToString();

        return inner.ToString().Replace("''", "'");
    }
}