using BindOpen.Scoping.Functions;
using System;
using System.Linq.Expressions;

namespace BindOpen.Scoping.Script;

/// <summary>
/// Delegate used to register custom translation rules for .NET methods that are not decorated with <see cref="BdoFunctionAttribute"/>.
/// </summary>
/// <param name="call">The method call expression to translate.</param>
/// <param name="translateValue">A helper delegate to translate argument or target expressions.</param>
/// <returns>The translated <see cref="IBdoScriptword"/> AST node.</returns>
public delegate IBdoScriptword BdoMethodTranslator(
    MethodCallExpression call,
    Func<Expression, object> translateValue);
