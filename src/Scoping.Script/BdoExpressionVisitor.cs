using BindOpen.Data.Meta;
using BindOpen.Scoping.Functions;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace BindOpen.Scoping.Script;

/// <summary>
/// Translates strongly-typed C# <see cref="Expression"/> trees into serializable <see cref="IBdoScriptword"/> AST chains.
/// </summary>
public sealed class BdoExpressionVisitor
{
    private static readonly ConcurrentDictionary<MethodInfo, string> FunctionNameCache = new();
    private static readonly ConcurrentDictionary<MemberInfo, string> PropertyNameCache = new();
    private static readonly ConcurrentDictionary<MethodInfo, BdoMethodTranslator> CustomMethodTranslators = new();

    /// <summary>
    /// Registers a custom translation rule for a specific .NET method (e.g., <c>string.StartsWith</c>).
    /// </summary>
    /// <param name="method">The <see cref="MethodInfo"/> to register.</param>
    /// <param name="translator">The translator delegate that builds the corresponding <see cref="IBdoScriptword"/>.</param>
    public static void RegisterMethod(MethodInfo method, BdoMethodTranslator translator)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(translator);

        CustomMethodTranslators[method] = translator;
    }

    /// <summary>
    /// Converts a strongly-typed lambda expression into an <see cref="IBdoScriptword"/> AST.
    /// </summary>
    /// <typeparam name="T">The root context type of the expression.</typeparam>
    /// <typeparam name="TResult">The return type of the expression.</typeparam>
    /// <param name="expression">The expression to translate.</param>
    /// <returns>Returns the root <see cref="IBdoScriptword"/> representing the expression.</returns>
    public static IBdoScriptword ToScriptword<T, TResult>(Expression<Func<T, TResult>> expression)
    {
        ArgumentNullException.ThrowIfNull(expression);

        var visitor = new BdoExpressionVisitor();
        return visitor.Translate(expression.Body);
    }

    /// <summary>
    /// Converts a strongly-typed lambda expression into a typed <see cref="IBdoScriptword{TResult}"/> AST.
    /// </summary>
    /// <typeparam name="T">The root context type of the expression.</typeparam>
    /// <typeparam name="TResult">The return type of the expression.</typeparam>
    /// <param name="expression">The expression to translate.</param>
    /// <returns>Returns the translated scriptword cast as <see cref="IBdoScriptword{TResult}"/> if applicable.</returns>
    public static IBdoScriptword<TResult> ToTypedScriptword<T, TResult>(Expression<Func<T, TResult>> expression)
    {
        var word = ToScriptword(expression);
        return word as IBdoScriptword<TResult> ?? word.To<TBdoScriptword<TResult>>();
    }

    private IBdoScriptword Translate(Expression node) => node switch
    {
        null => null,

        // Root parameter: x => ...
        ParameterExpression => BdoScript.This<object>(),

        // Unwrap casts/boxing (e.g., (object)x.Port)
        UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } unary
            => Translate(unary.Operand),

        // Logical negation: !x.IsEnabled
        UnaryExpression { NodeType: ExpressionType.Not } unary
            => BdoScript.Not(TranslateValue(unary.Operand)),

        // Member access: x.Port -> $this.('port')
        MemberExpression member => TranslateMember(member),

        // Binary operators: ==, !=, >, >=, <, <=, &&, ||
        BinaryExpression binary => TranslateBinary(binary),

        // Method calls: custom [BdoFunction], registered BCL methods, or camelCase fallback
        MethodCallExpression call => TranslateMethodCall(call),

        _ => throw new NotSupportedException(
            $"Expression node '{node.NodeType}' ('{node}') is not supported by BindOpen.Script.")
    };

    private IBdoScriptword TranslateMember(MemberExpression member)
    {
        if (member.Expression == null)
        {
            throw new NotSupportedException(
                $"Static member access '{member.Member.DeclaringType?.Name}.{member.Member.Name}' is not supported.");
        }

        var parent = Translate(member.Expression);
        var name = ResolvePropertyName(member.Member);
        return parent.Var(name);
    }

    private IBdoScriptword TranslateBinary(BinaryExpression binary)
    {
        var left = TranslateValue(binary.Left);
        var right = TranslateValue(binary.Right);

        return binary.NodeType switch
        {
            ExpressionType.Equal => BdoScript.Func<bool>("eq", left, right),
            ExpressionType.NotEqual => BdoScript.Func<bool>("ne", left, right),
            ExpressionType.GreaterThan => BdoScript.Func<bool>("gt", left, right),
            ExpressionType.GreaterThanOrEqual => BdoScript.Func<bool>("gte", left, right),
            ExpressionType.LessThan => BdoScript.Func<bool>("lt", left, right),
            ExpressionType.LessThanOrEqual => BdoScript.Func<bool>("lte", left, right),
            ExpressionType.AndAlso => BdoScript.And(left, right),
            ExpressionType.OrElse => BdoScript.Or(left, right),
            _ => throw new NotSupportedException(
                $"Binary operator '{binary.NodeType}' is not supported by BindOpen.Script.")
        };
    }

    private IBdoScriptword TranslateMethodCall(MethodCallExpression call)
    {
        // 1. Check explicitly registered translators (e.g. BCL methods)
        if (CustomMethodTranslators.TryGetValue(call.Method, out var customTranslator))
        {
            return customTranslator(call, TranslateValue);
        }

        // 2. Build argument list, skipping optional IBdoScriptDomain infrastructure parameters
        var parameters = call.Method.GetParameters();
        var args = new List<object>(call.Arguments.Count);

        for (int i = 0; i < call.Arguments.Count; i++)
        {
            if (i < parameters.Length && typeof(IBdoScriptContext).IsAssignableFrom(parameters[i].ParameterType))
                continue;

            args.Add(TranslateValue(call.Arguments[i]));
        }

        // 3. Resolve function name from [BdoFunction] attribute or camelCase fallback
        var funcName = ResolveFunctionName(call.Method);
        var argArray = args.Count > 0 ? args.ToArray() : [];

        return call.Object != null
            ? Translate(call.Object).Func(funcName, argArray)
            : BdoScript.Func(funcName, argArray);
    }

    private object TranslateValue(Expression expr)
    {
        if (expr == null) return null;

        // Unwrap Convert/Boxing around constants or member accesses
        while (expr is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } unary)
        {
            expr = unary.Operand;
        }

        // Direct literal constant
        if (expr is ConstantExpression constant)
            return constant.Value;

        // Captured closure variable (e.g. local variable inside lambda)
        if (expr is MemberExpression member && IsClosureExpression(member))
            return EvaluateClosure(member);

        return Translate(expr);
    }

    private static bool IsClosureExpression(Expression expr)
    {
        while (expr is MemberExpression m)
        {
            expr = m.Expression;
        }

        return expr is ConstantExpression;
    }

    private static object EvaluateClosure(Expression expr)
    {
        return Expression.Lambda(expr).Compile().DynamicInvoke();
    }

    private static string ResolveFunctionName(MethodInfo method)
    {
        return FunctionNameCache.GetOrAdd(method, static m =>
        {
            var attr = m.GetCustomAttribute<BdoFunctionAttribute>();
            if (!string.IsNullOrEmpty(attr?.Name))
                return attr.Name;

            return ToCamelCase(m.Name);
        });
    }

    private static string ResolvePropertyName(MemberInfo member)
    {
        return PropertyNameCache.GetOrAdd(member, static m =>
        {
            var attr = m.GetCustomAttribute<BdoPropertyAttribute>(inherit: true);
            if (!string.IsNullOrWhiteSpace(attr?.Name))
                return attr.Name;

            return ToCamelCase(m.Name);
        });
    }

    private static string ToCamelCase(string value)
    {
        if (string.IsNullOrEmpty(value)) return value;
        if (char.IsLower(value[0])) return value;

        return char.ToLowerInvariant(value[0]) + value[1..];
    }
}