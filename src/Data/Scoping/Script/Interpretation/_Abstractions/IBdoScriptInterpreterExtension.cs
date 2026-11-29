using BindOpen.Data;
using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging;
using BindOpen.Scoping.Script;

namespace BindOpen.Scoping;

/// <summary>
/// This static class provides methods to create script elements.
/// </summary>
public static partial class IBdoScriptInterpreterExtension
{
    /// <summary>
    /// Evaluates the specified script word using the defined script words of this instance
    /// of the specified libraries.
    /// </summary>
    /// <param name="exp">The exp parameter.</param>
    /// <param name="interpreter">The interpreter parameter.</param>
    /// <param name="scriptword">The script word to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <param name="log">The log to consider.</param>
    /// <returns>The log of the interpretation task.</returns>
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
    /// Evaluates the specified script word using the defined script words of this instance
    /// of the specified libraries.
    /// </summary>
    /// <param name="interpreter">The interpreter parameter.</param>
    /// <param name="word">The word parameter.</param>
    /// <param name="scriptword">The script word to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <param name="log">The log to consider.</param>
    /// <returns>The log of the interpretation task.</returns>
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
    /// Evaluates the specified script word using the defined script words of this instance
    /// of the specified libraries.
    /// </summary>
    /// <param name="reference">The reference parameter.</param>
    /// <param name="interpreter">The interpreter parameter.</param>
    /// <param name="scriptword">The script word to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <param name="log">The log to consider.</param>
    /// <returns>The log of the interpretation task.</returns>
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
