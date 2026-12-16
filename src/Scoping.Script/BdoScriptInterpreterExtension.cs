using BindOpen.Data;
using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging.Logs;

namespace BindOpen.Scoping.Script;

/// <summary>
/// This static class provides methods to create script elements.
/// </summary>
public static partial class BdoScriptInterpreterExtension
{
    /// <summary>
    /// Evaluates the specified script statement using the defined script words of the
    /// specified interpreter.
    /// </summary>
    /// <typeparam name="T">The expected type of the returned value.</typeparam>
    /// <param name="interpreter">The script interpreter used to perform the evaluation.</param>
    /// <param name="st">The script statement to evaluate.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <param name="log">The log to consider.</param>
    /// <returns>The result of the interpretation task.</returns>
    public static T Evaluate<T>(
        this IBdoScriptInterpreter interpreter,
        string st,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        object obj = interpreter?.Evaluate(st.ToExpression(BdoExpressionKind.Script), varSet, log);

        return obj.As<T>();
    }
}
