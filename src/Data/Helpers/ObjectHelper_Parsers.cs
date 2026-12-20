using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq;
using System.Reflection;

namespace BindOpen.Data.Helpers;

/// <summary>
/// This class represents a helper for objects.
/// </summary>
public static partial class ObjectHelper
{
    private static readonly ConcurrentDictionary<Type, Func<string, IFormatProvider, object>> ParsableTryParseMethods = new();
    private static readonly ConcurrentDictionary<Type, Func<ReadOnlySpan<char>, IFormatProvider, object>> SpanParsableTryParseMethods = new();

    /// <summary>
    /// Converts the specified value to the specified type.
    /// </summary>
    /// <param name="value">The value to convert.</param>
    /// <param name="targetType">The type to convert the value to.</param>
    /// <param name="formatProvider">The format provider to use, or null to let the target type decide.</param>
    /// <returns>Returns the converted value if successful; otherwise, null.</returns>
    /// <remarks>
    /// Values already assignable to the target type are returned unchanged.
    /// String values are converted through the target's <see cref="System.IParsable{T}"/>
    /// implementation when one is available; all other cases fall back to
    /// <see cref="System.Convert.ChangeType(System.Object, System.Type, System.IFormatProvider)"/>.
    /// </remarks>
    public static object ConvertValue(
        object value,
        Type targetType,
        IFormatProvider formatProvider = null)
    {
        if (value == null) return null;
        if (targetType == null) throw new ArgumentNullException(nameof(targetType));

        if (targetType.IsAssignableFrom(value.GetType())) return value;

        if (value is string text)
        {
            var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (underlyingType.IsEnum)
                return Enum.Parse(underlyingType, text, ignoreCase: true);

            var parser = GetParsableTryParse(underlyingType);
            if (parser != null)
                return parser(text, formatProvider);
        }

        return Convert.ChangeType(value, targetType, formatProvider);
    }

    /// <summary>
    /// Parses the specified text into a value of the specified type.
    /// </summary>
    /// <typeparam name="Q">The type of the value to parse.</typeparam>
    /// <param name="text">The text to parse.</param>
    /// <param name="result">The parsed value on success; otherwise, the default value.</param>
    /// <param name="formatProvider">The format provider to use, or null to let the target type decide.</param>
    /// <returns>True if the text was parsed successfully; otherwise, false.</returns>
    public static bool TryParseValue<Q>(
        string text,
        out Q result,
        IFormatProvider formatProvider = null)
    {
        result = default;
        if (text is null)
        {
            return false;
        }

        var targetType = typeof(Q);
        if (targetType == typeof(string))
        {
            result = (Q)(object)text;
            return true;
        }

        formatProvider ??= CultureInfo.InvariantCulture;

        var parser = GetParsableTryParse(targetType);
        if (parser is not null)
        {
            try
            {
                var parsed = parser(text, formatProvider);
                if (parsed is not null)
                {
                    result = (Q)parsed;
                    return true;
                }
            }
            catch
            {
                // Fall back to the generic conversion below.
            }
        }

        try
        {
            result = (Q)Convert.ChangeType(text, targetType, formatProvider);
            return true;
        }
        catch
        {
            return false;
        }
    }
    /// <summary>
    /// Parses the specified character span into a value of the specified type.
    /// </summary>
    /// <typeparam name="Q">The type of the value to parse.</typeparam>
    /// <param name="span">The span of characters to parse.</param>
    /// <param name="result">The parsed value on success; otherwise, the default value.</param>
    /// <param name="formatProvider">The format provider to use, or null to let the target type decide.</param>
    /// <returns>True if the span was parsed successfully; otherwise, false.</returns>
    /// <remarks>
    /// Spans are converted through the target's <see cref="System.ISpanParsable{T}"/>
    /// implementation when one is available; otherwise, the span is materialized as a string
    /// and parsed via <see cref="TryParseValue{T}(string, out T, IFormatProvider)"/>.
    /// </remarks>
    public static bool TryParseSpan<Q>(
        ReadOnlySpan<char> span,
        out Q result,
        IFormatProvider formatProvider = null)
    {
        result = default;

        var targetType = typeof(Q);

        if (targetType == typeof(string))
        {
            result = (Q)(object)span.ToString();
            return true;
        }

        var parser = GetSpanParsableTryParse(targetType);
        if (parser != null)
        {
            try
            {
                var parsed = parser(span, formatProvider);
                if (parsed != null)
                {
                    result = (Q)parsed;
                    return true;
                }
            }
            catch
            {
                // fall back to the string-based parser below
            }
        }

        return TryParseValue(span.ToString(), out result, formatProvider);
    }

    /// <summary>
    /// Gets the <c>TryParse(string, IFormatProvider, out T)</c> method implemented via
    /// <see cref="System.IParsable{T}"/> on the specified type.
    /// </summary>
    /// <param name="targetType">The type to inspect.</param>
    /// <returns>Returns the <c>TryParse</c> delegate if available; otherwise, null.</returns>
    private static Func<string, IFormatProvider, object> GetParsableTryParse(Type targetType)
        => ParsableTryParseMethods.GetOrAdd(targetType, static type =>
        {
            var parsable = type.GetInterfaces().FirstOrDefault(
                i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(System.IParsable<>));

            if (parsable == null) return null;

            var parse = typeof(ObjectHelper).GetMethod(nameof(ParsableTryParse), BindingFlags.NonPublic | BindingFlags.Static)
                .MakeGenericMethod(type);

            return (Func<string, IFormatProvider, object>)Delegate.CreateDelegate(typeof(Func<string, IFormatProvider, object>), parse);
        });

    /// <summary>
    /// Gets the <c>TryParse(ReadOnlySpan&lt;char&gt;, IFormatProvider, out T)</c> method implemented via
    /// <see cref="System.ISpanParsable{T}"/> on the specified type.
    /// </summary>
    /// <param name="targetType">The type to inspect.</param>
    /// <returns>Returns the <c>TryParse</c> delegate if available; otherwise, null.</returns>
    private static Func<ReadOnlySpan<char>, IFormatProvider, object> GetSpanParsableTryParse(Type targetType)
        => SpanParsableTryParseMethods.GetOrAdd(targetType, static type =>
        {
            var parsable = type.GetInterfaces().FirstOrDefault(
                i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(System.ISpanParsable<>));

            if (parsable == null) return null;

            var parse = typeof(ObjectHelper).GetMethod(nameof(SpanParsableTryParse), BindingFlags.NonPublic | BindingFlags.Static)
                .MakeGenericMethod(type);

            return (Func<ReadOnlySpan<char>, IFormatProvider, object>)Delegate.CreateDelegate(typeof(Func<ReadOnlySpan<char>, IFormatProvider, object>), parse);
        });

    private static object ParsableTryParse<T>(string text, IFormatProvider formatProvider) where T : System.IParsable<T>
        => T.TryParse(text, formatProvider, out var value) ? value : null;

    private static object SpanParsableTryParse<T>(ReadOnlySpan<char> span, IFormatProvider formatProvider) where T : System.ISpanParsable<T>
        => T.TryParse(span, formatProvider, out var value) ? value : null;
}

