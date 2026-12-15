using System;
using System.Globalization;

using BindOpen.Data.Helpers;

using NUnit.Framework;

namespace BindOpen.Data.Tests.Helpers;

/// <summary>
/// This class represents tests for the <see cref="ObjectHelper"/> value conversion methods.
/// </summary>
public sealed class ObjectHelperConvertValueTests
{
    [Test]
    public void ConvertValue_NumericValue_ReturnsConvertedValue()
    {
        var result = ObjectHelper.ConvertValue(42, typeof(long));

        Assert.That(result, Is.EqualTo(42L));
    }

    [Test]
    public void ConvertValue_StringToNumeric_ReturnsConvertedValue()
    {
        var result = ObjectHelper.ConvertValue("123", typeof(int));

        Assert.That(result, Is.EqualTo(123));
    }

    [Test]
    public void ConvertValue_StringToEnum_ReturnsParsedEnum()
    {
        var result = ObjectHelper.ConvertValue("Wednesday", typeof(DayOfWeek));

        Assert.That(result, Is.EqualTo(DayOfWeek.Wednesday));
    }

    [Test]
    public void ConvertValue_StringToDateOnly_ReturnsParsedValue()
    {
        var result = ObjectHelper.ConvertValue("2024-02-29", typeof(DateOnly));

        Assert.That(result, Is.EqualTo(new DateOnly(2024, 2, 29)));
    }

    [Test]
    public void ConvertValue_SameType_ReturnsSameInstance()
    {
        var value = new object();

        var result = ObjectHelper.ConvertValue(value, typeof(object));

        Assert.That(result, Is.SameAs(value));
    }

    [Test]
    public void ConvertValue_NullValue_ReturnsNull()
    {
        var result = ObjectHelper.ConvertValue(null, typeof(int));

        Assert.That(result, Is.Null);
    }

    [Test]
    public void TryParseValue_ValidText_ReturnsParsedValue()
    {
        var success = ObjectHelper.TryParseValue("3.14", out double result);

        Assert.That(success, Is.True);
        Assert.That(result, Is.EqualTo(3.14));
    }

    [Test]
    public void TryParseValue_InvalidText_ReturnsFalse()
    {
        var success = ObjectHelper.TryParseValue("not-a-number", out double result);

        Assert.That(success, Is.False);
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void TryParseSpan_ValidSpan_ReturnsParsedValue()
    {
        var success = ObjectHelper.TryParseSpan("2024-02-29", out DateOnly result);

        Assert.That(success, Is.True);
        Assert.That(result, Is.EqualTo(new DateOnly(2024, 2, 29)));
    }

    [Test]
    public void TryParseSpan_InvalidSpan_ReturnsFalse()
    {
        var success = ObjectHelper.TryParseSpan("not-a-date", out DateOnly result);

        Assert.That(success, Is.False);
        Assert.That(result, Is.EqualTo(DateOnly.MinValue));
    }
}
