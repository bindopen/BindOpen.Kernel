using BindOpen.Data;
using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging;

namespace BindOpen.Scoping.Script;

/// <summary>
/// This static class provides methods to create script elements.
/// </summary>
public static partial class BdoScriptInterpreterExtension
{
    /// <summary>
    /// Evaluates the specified script word using the defined script words of this instance
    /// of the specified libraries.
    /// </summary>
    /// <param name="scriptword">The script word to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <param name="log">The log to consider.</param>
    /// <returns>The log of the interpretation task.</returns>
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
