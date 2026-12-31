using BindOpen.Data.Meta;
using BindOpen.Logging.Logs;

namespace BindOpen.Scoping.Script;

/// <summary>
/// This class represents the execution domain for a script.
/// </summary>
/// <remarks>
/// The script domain provides the necessary environment—including scope, 
/// variables, and logging—to evaluate a specific <see cref="IBdoScriptword"/>.
/// </remarks>
/// <remarks>
/// Initializes a new instance of the <see cref="BdoScriptContext"/> class.
/// </remarks>
/// <param name="scope">The scope to utilize for function lookups.</param>
/// <param name="metaSet">The set of variables available for resolution.</param>
/// <param name="scriptword">The scriptword to be evaluated.</param>
/// <param name="log">The optional log for capturing execution events.</param>
public class BdoScriptContext(
    IBdoScope scope,
    IBdoMetaSet metaSet,
    IBdoScriptword scriptword,
    IBdoLog log = null) : IBdoScriptContext
{
    // ------------------------------------------
    // PROPERTIES
    // ------------------------------------------

    #region Properties

    /// <summary>
    /// Gets or sets the scope associated with this domain.
    /// </summary>
    /// <value>The scope providing access to function dictionaries and extensions.</value>
    public IBdoScope Scope { get; set; } = scope;

    /// <summary>
    /// Gets or sets the set of variables available within this domain.
    /// </summary>
    /// <value>The metadata set containing variable definitions used during evaluation.</value>
    public IBdoMetaSet VariableSet { get; set; } = metaSet;

    /// <summary>
    /// Gets or sets the log used to track events during script evaluation.
    /// </summary>
    public IBdoLog Log { get; set; } = log;

    /// <summary>
    /// Gets or sets the scriptword currently being evaluated within this domain.
    /// </summary>
    public IBdoScriptword Scriptword { get; set; } = scriptword;

    #endregion
    #region Constructors

    #endregion
}