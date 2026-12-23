using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging.Logs;
using System;
using System.Linq.Expressions;

namespace BindOpen.Scoping.Script;

/// <summary>
/// This static class provides methods to create script elements.
/// </summary>
public static partial class IBdoScriptInterpreterExtension
{
    /// <summary>
    /// Evaluates the specified expression using the defined script words of the interpreter.
    /// </summary>
    /// <param name="interpreter">The interpreter to use.</param>
    /// <param name="exp">The expression to evaluate.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to consider.</param>
    /// <returns>The resulting value of the evaluation.</returns>
    public static T Evaluate<T>(
        this IBdoScriptInterpreter interpreter,
        IBdoExpression exp,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        object obj = interpreter?.Evaluate(exp, varSet, log);

        return obj.As<T>();
    }

    /// <summary>
    /// Evaluates the specified script word using the defined script words of the interpreter.
    /// </summary>
    /// <param name="interpreter">The interpreter to use.</param>
    /// <param name="word">The script word to evaluate.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to consider.</param>
    /// <returns>The resulting value of the evaluation.</returns>
    public static T Evaluate<T>(
        this IBdoScriptInterpreter interpreter,
        IBdoScriptword word,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        object obj = interpreter?.Evaluate(word, varSet, log);

        return obj.As<T>();
    }

    /// <summary>
    /// Evaluates the specified reference using the defined script words of the interpreter.
    /// </summary>
    /// <param name="interpreter">The interpreter to use.</param>
    /// <param name="reference">The reference to evaluate.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The log to consider.</param>
    /// <returns>The resulting value of the evaluation.</returns>
    public static T Evaluate<T>(
        this IBdoScriptInterpreter interpreter,
        IBdoReference reference,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        object obj = interpreter?.Evaluate(reference, varSet, log);

        return obj.As<T>();
    }
}
