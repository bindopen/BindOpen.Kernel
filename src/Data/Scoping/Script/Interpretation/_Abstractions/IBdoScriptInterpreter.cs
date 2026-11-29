using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging;

namespace BindOpen.Scoping.Script;

/// <summary>
/// This interface defines the script interpreter.
/// </summary>
public interface IBdoScriptInterpreter : IBdoObject
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="exp"></param>
    /// <param name="metaSet">The variable element set to consider.</param>
    /// <param name="log">The BindOpen log used for tracking.</param>
    /// <returns></returns>
    object Evaluate(
        IBdoExpression exp,
        IBdoMetaSet varSet = null,
        IBdoLog log = null);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="word">The word parameter.</param>
    /// <param name="root">The root parameter.</param>
    /// <param name="exp"></param>
    /// <param name="metaSet">The variable element set to consider.</param>
    /// <param name="log">The BindOpen log used for tracking.</param>
    /// <returns></returns>
    object Evaluate(
        IBdoScriptword word,
        IBdoMetaSet varSet = null,
        IBdoLog log = null,
        bool root = true);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="varSet">The variable set used for rule evaluation.</param>
    /// <param name="reference">The reference parameter.</param>
    /// <param name="exp"></param>
    /// <param name="metaSet">The variable element set to consider.</param>
    /// <param name="log">The BindOpen log used for tracking.</param>
    /// <returns></returns>
    object Evaluate(
        IBdoReference reference,
        IBdoMetaSet varSet = null,
        IBdoLog log = null);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="script"></param>
    /// <param name="parentScriptword"></param>
    /// <param name="index"></param>
    /// <param name="offsetIndex"></param>
    /// <param name="metaSet">The variable element set to consider.</param>
    /// <param name="isSimulationModeOn"></param>
    /// <param name="log">The BindOpen log used for tracking.</param>
    /// <returns></returns>
    IBdoScriptword FindNextWord(
        string script,
        IBdoLog log = null);
}
