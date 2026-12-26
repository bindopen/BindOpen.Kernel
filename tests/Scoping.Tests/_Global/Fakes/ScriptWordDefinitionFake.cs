using BindOpen.Data.Meta;
using BindOpen.Scoping.Functions;
using BindOpen.Scoping.Script;
using System;

namespace BindOpen.Scoping.Tests;

/// <summary>
/// Provides script function extensions used to test the BindOpen interpreter's
/// ability to handle script contexts, parent traversal, and chained calls.
/// </summary>
public static class ScriptWordDefinitionFake
{
    /// <summary>
    /// Evaluates 'Func1'. Illustrates direct argument access via the script context.
    /// Usage: <c>$Func1('myValue')</c>
    /// </summary>
    /// <param name="context">The current script execution context.</param>
    /// <returns>The string value of the first argument.</returns>
    [BdoFunction(
        Name = "Func1",
        Description = "Test function 1.",
        CreationDate = "2022-06-24")]
    public static object Fun_Func1(IBdoScriptContext context)
    {
        return context?.Scriptword?.Detail?.GetData<string>(0);
    }

    /// <summary>
    /// Evaluates 'subFun'. Demonstrates a chained (extension) function.
    /// Usage: <c>$FuncX().subFun('suffix')</c>
    /// </summary>
    /// <param name="obj1">The result of the preceding function in the chain.</param>
    /// <param name="st">The suffix string to append.</param>
    /// <returns>The concatenated string separated by hyphens.</returns>
    [BdoFunction(
        Name = "subFun",
        Description = "Test function 2.",
        CreationDate = "2022-06-24")]
    public static object Fun_Func2a(
        this object obj1,
        string st)
    {
        return Concat(obj1, st);
    }

    /// <summary>
    /// Evaluates 'Func2'. Checks for case-insensitive equality between two arguments.
    /// Usage: <c>$Func2('abc', 'ABC')</c> returns <see langword="true"/>.
    /// </summary>
    /// <param name="context">The current script execution context.</param>
    /// <returns><see langword="true"/> if both arguments are equal (ignoring case); otherwise, <see langword="false"/>.</returns>
    [BdoFunction(
        Name = "Func2",
        Description = "Test function 2.",
        CreationDate = "2022-06-24")]
    public static object Fun_Func2b(IBdoScriptContext context)
    {
        string value1 = context?.Scriptword?.Detail?.GetData<string>(0);
        string value2 = context?.Scriptword?.Detail?.GetData<string>(1);

        return value1?.Equals(value2, StringComparison.OrdinalIgnoreCase) ?? false;
    }

    /// <summary>
    /// Evaluates 'Func3'. Demonstrates standard parameter mapping without using the script context.
    /// </summary>
    /// <param name="value1">The first value to compare.</param>
    /// <param name="value2">The second value to compare.</param>
    /// <returns><see langword="true"/> if the string representations of both values are equal; otherwise, <see langword="false"/>.</returns>
    [BdoFunction(
        Name = "Func3",
        CreationDate = "2022-06-24")]
    public static object Fun_Func3(
        [BdoParameter(Name = "Value1")] object value1,
        [BdoParameter(Name = "Value2")] object value2)
    {
        return value1?.ToString() == value2?.ToString();
    }

    /// <summary>
    /// Evaluates 'Fun_Func4'. Demonstrates tree traversal by accessing the parent word's data.
    /// </summary>
    /// <param name="context">The current script execution context.</param>
    /// <returns>The parent value and the first argument separated by a colon.</returns>
    [BdoFunction]
    public static object Fun_Func4(IBdoScriptContext context)
    {
        string value = context?.Scriptword?.Detail?.GetData<string>(0);
        string parentValue = context?.Scriptword?.Parent?.GetData<string>();

        return $"{parentValue}:{value}";
    }

    /// <summary>
    /// Evaluates 'concatTest'. Demonstrates handling of variable argument lengths (<see langword="params"/>).
    /// Declares <see cref="IBdoScriptContext"/> explicitly so it is not injected into <paramref name="values"/>.
    /// </summary>
    /// <param name="context">The current script execution context.</param>
    /// <param name="values">The values to concatenate.</param>
    /// <returns>A hyphen-separated string of the provided values.</returns>
    [BdoFunction(Name = "concatTest")]
    public static object Concat(
        IBdoScriptContext context,
        params object[] values)
    {
        return Concat(values);
    }

    /// <summary>
    /// Joins all provided arguments with a hyphen.
    /// </summary>
    /// <param name="values">The values to concatenate.</param>
    /// <returns>A hyphen-separated string of the provided values.</returns>
    public static object Concat(params object[] values)
    {
        return string.Join('-', values);
    }
}