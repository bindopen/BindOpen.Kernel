using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging.Logs;

namespace BindOpen.Scoping.Script;

/// <summary>
/// This interface defines the script interpreter.
/// </summary>
public interface IBdoScriptInterpreter : IBdoObject
{
    /// <summary>
    /// Evaluates the specified expression.
    /// </summary>
    /// <param name="exp">The expression to evaluate.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The BindOpen log used for tracking.</param>
    /// <returns>The resulting value of the evaluation.</returns>
    object Evaluate(
        IBdoExpression exp,
        IBdoMetaSet varSet = null,
        IBdoLog log = null);

    /// <summary>
    /// Evaluates the specified script word.
    /// </summary>
    /// <param name="word">The script word to evaluate.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The BindOpen log used for tracking.</param>
    /// <param name="root">Whether the word is the root of the script.</param>
    /// <returns>The resulting value of the evaluation.</returns>
    object Evaluate(
        IBdoScriptword word,
        IBdoMetaSet varSet = null,
        IBdoLog log = null,
        bool root = true);

    /// <summary>
    /// Evaluates the specified reference.
    /// </summary>
    /// <param name="reference">The reference to evaluate.</param>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="log">The BindOpen log used for tracking.</param>
    /// <returns>The resulting value of the evaluation.</returns>
    object Evaluate(
        IBdoReference reference,
        IBdoMetaSet varSet = null,
        IBdoLog log = null);

    /// <summary>
    /// Finds the next script word of the specified script.
    /// </summary>
    /// <param name="script">The script to parse.</param>
    /// <param name="log">The BindOpen log used for tracking.</param>
    /// <returns>The next script word found.</returns>
    IBdoScriptword FindNextWord(
        string script,
        IBdoLog log = null);
}
