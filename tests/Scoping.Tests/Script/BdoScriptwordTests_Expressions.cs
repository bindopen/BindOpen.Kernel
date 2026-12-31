using BindOpen.Data;
using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Scoping.Functions;
using BindOpen.Scoping.Script;
using NUnit.Framework;
using System;
using System.Linq.Expressions;

namespace BindOpen.Scoping.Tests.Script;

/// <summary>
/// Contains unit tests verifying the translation of strongly-typed C# <see cref="Expression"/> trees
/// into <see cref="IBdoScriptword"/> ASTs via <see cref="BdoExpressionVisitor"/> and their evaluation
/// by the BindOpen scripting engine.
/// </summary>
[TestFixture]
public class BdoScriptwordTests_Expressions
{
    private sealed class SmtpConfigFake
    {
        [BdoProperty("smtp_port")]
        public int Port { get; set; }

        public bool IsEnabled { get; set; }

        public string Host { get; set; }
    }

    private sealed class AppConfigFake
    {
        public SmtpConfigFake Smtp { get; set; }
    }

    private static class CustomScriptFunctions
    {
        [BdoFunction("text")]
        public static string AsText(object value) => value?.ToString();

        [BdoFunction("eq")]
        public static bool AreEqual(object a, object b) => Equals(a, b);
    }

    /// <summary>
    /// Verifies that a property decorated with <see cref="BdoPropertyAttribute"/> is translated
    /// using its explicit attribute name while undecorated properties fall back to camelCase.
    /// </summary>
    [Test]
    public void TranslateMemberExpression_UsesBdoPropertyOrCamelCaseTest()
    {
        var portWord = BdoScript.NewWord<SmtpConfigFake, int>(x => x.Port);
        var hostWord = BdoScript.NewWord<SmtpConfigFake, string>(x => x.Host);

        Assert.Multiple(() =>
        {
            Assert.That(portWord.Name, Is.EqualTo("smtp_port"));
            Assert.That(hostWord.Name, Is.EqualTo("host"));
            Assert.That(portWord.ToString(), Does.Contain("smtp_port"));
        });
    }

    /// <summary>
    /// Verifies nested member expression translation (e.g., <c>x.Smtp.Port</c>).
    /// </summary>
    [Test]
    public void TranslateNestedMemberExpressionTest()
    {
        var word = BdoScript.NewWord<AppConfigFake, int>(x => x.Smtp.Port);

        Assert.Multiple(() =>
        {
            Assert.That(word.Name, Is.EqualTo("smtp_port"));
            Assert.That(word.Parent, Is.Not.Null);
            Assert.That(word.Parent.Name, Is.EqualTo("smtp"));
        });
    }

    /// <summary>
    /// Verifies the evaluation of a composite boolean expression combining binary comparisons,
    /// logical <c>&amp;&amp;</c>, and a captured local closure variable.
    /// </summary>
    [Test]
    public void EvaluateBinaryAndClosureExpressionTest()
    {
        int minPort = 1024;
        var config = BdoData.NewObject()
            .Add(("smtp_port", 587), ("isEnabled", true));

        var varSet = BdoData.NewSet((BdoData.__VarName_This, config));
        var interpreter = ScopingTestData.Scope.Interpreter;

        var var1 = interpreter.Evaluate<SmtpConfigFake, int>(
            x => x.Port,
            varSet);

        Assert.That(var1, Is.EqualTo(587), "Port should be 587.");

        var result = interpreter.Evaluate<SmtpConfigFake, bool>(
            x => x.Port > minPort && x.IsEnabled,
            varSet);

        Assert.That(result, Is.False, "Port 587 should not be greater than minPort 1024.");

        config.Detail["smtp_port"].SetData(2525);

        result = interpreter.Evaluate<SmtpConfigFake, bool>(
            x => x.Port > minPort && x.IsEnabled,
            varSet);

        Assert.That(result, Is.True, "Port 2525 with IsEnabled=true should evaluate to true.");
    }

    /// <summary>
    /// Verifies evaluation of all comparison operators (<c>gt</c>, <c>gte</c>, <c>lt</c>, <c>lte</c>, <c>ne</c>).
    /// </summary>
    [Test]
    public void EvaluateComparisonOperatorsTest()
    {
        var config = BdoData.NewObject().Add(("smtp_port", 1024));
        var varSet = BdoData.NewSet((BdoData.__VarName_This, config));
        var interpreter = ScopingTestData.Scope.Interpreter;

        Assert.Multiple(() =>
        {
            Assert.That(interpreter.Evaluate<SmtpConfigFake, bool>(x => x.Port > 1024, varSet), Is.False);
            Assert.That(interpreter.Evaluate<SmtpConfigFake, bool>(x => x.Port >= 1024, varSet), Is.True);
            Assert.That(interpreter.Evaluate<SmtpConfigFake, bool>(x => x.Port < 1024, varSet), Is.False);
            Assert.That(interpreter.Evaluate<SmtpConfigFake, bool>(x => x.Port <= 1024, varSet), Is.True);
            Assert.That(interpreter.Evaluate<SmtpConfigFake, bool>(x => x.Port != 587, varSet), Is.True);
        });
    }

    /// <summary>
    /// Verifies that numeric and boolean literals are serialized without surrounding quotes
    /// while string literals remain single-quoted.
    /// </summary>
    [Test]
    public void SerializeLiteralsWithoutUnnecessaryQuotesTest()
    {
        int minPort = 1024;
        var word = BdoScript.NewWord<SmtpConfigFake, bool>(
            x => x.Port >= minPort && x.IsEnabled == true && x.Host == "localhost");

        var script = word.ToString();

        Assert.Multiple(() =>
        {
            Assert.That(script, Does.Contain("1024"));
            Assert.That(script, Does.Not.Contain("'1024'"));
            Assert.That(script, Does.Contain("true"));
            Assert.That(script, Does.Not.Contain("'true'"));
            Assert.That(script, Does.Contain("'localhost'"));
        });
    }

    /// <summary>
    /// Verifies that unary logical negation (<c>!</c>) translates to <c>$not(...)</c> and evaluates properly.
    /// </summary>
    [Test]
    public void EvaluateUnaryNotExpressionTest()
    {
        var config = BdoData.NewObject().Add(("isEnabled", false));
        var varSet = BdoData.NewSet((BdoData.__VarName_This, config));
        var interpreter = ScopingTestData.Scope.Interpreter;

        var word = BdoScript.NewWord<SmtpConfigFake, bool>(x => !x.IsEnabled);
        var result = interpreter.Evaluate<SmtpConfigFake, bool>(x => !x.IsEnabled, varSet);

        Assert.Multiple(() =>
        {
            Assert.That(word.Name, Is.EqualTo("not").IgnoreCase);
            Assert.That(result, Is.True, "Negating IsEnabled=false should evaluate to true.");
        });
    }

    /// <summary>
    /// Verifies that methods decorated with <see cref="BdoFunctionAttribute"/> are automatically
    /// resolved to their declared script function names during expression translation and evaluation.
    /// </summary>
    [Test]
    public void EvaluateCustomBdoFunctionExpressionTest()
    {
        var config = BdoData.NewObject().Add(("host", "smtp.example.com"));
        var varSet = BdoData.NewSet((BdoData.__VarName_This, config));
        var interpreter = ScopingTestData.Scope.Interpreter;

        var result = interpreter.Evaluate<SmtpConfigFake, bool>(
            x => CustomScriptFunctions.AreEqual(CustomScriptFunctions.AsText(x.Host), "smtp.example.com"),
            varSet);

        Assert.That(result, Is.True, "Custom [BdoFunction] expression evaluation failed.");
    }

    /// <summary>
    /// Verifies that a custom <see cref="BdoMethodTranslator"/> registered via
    /// <see cref="BdoExpressionVisitor.RegisterMethod"/> overrides default method translation.
    /// </summary>
    [Test]
    public void RegisterCustomMethodTranslatorTest()
    {
        var startsWithMethod = typeof(string).GetMethod(nameof(string.StartsWith), [typeof(string)]);
        BdoExpressionVisitor.RegisterMethod(
            startsWithMethod,
            (call, visit) => BdoScript.Function("startsWith", visit(call.Object), visit(call.Arguments[0])));

        var word = BdoScript.NewWord<SmtpConfigFake, bool>(x => x.Host.StartsWith("smtp."));

        Assert.Multiple(() =>
        {
            Assert.That(word.Name, Is.EqualTo("startsWith"));
            Assert.That(word.Detail.Count, Is.EqualTo(2));
        });
    }

    /// <summary>
    /// Verifies that <see cref="BdoScript.NewCondition{T}(Expression{Func{T, bool}})"/> builds a valid
    /// <see cref="IBdoCondition"/> backed by the translated <see cref="IBdoScriptword"/> AST.
    /// </summary>
    [Test]
    public void NewConditionFromExpressionTest()
    {
        var condition = BdoScript.NewCondition<SmtpConfigFake>(x => x.Port == 465 || x.Port == 587);

        Assert.Multiple(() =>
        {
            Assert.That(condition, Is.InstanceOf<BdoExpressionCondition>());
            var expCondition = (BdoExpressionCondition)condition;
            Assert.That(expCondition.Expression, Is.Not.Null);
            Assert.That(expCondition.Expression.ToString(), Does.Contain("or").IgnoreCase);
        });
    }
}