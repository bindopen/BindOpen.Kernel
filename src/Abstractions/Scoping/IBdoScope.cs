using BindOpen.Data.Meta;
using BindOpen.Data.Stores;
using System;
using BindOpen.Scoping.Script;
using BindOpen.Scoping.Stores;
using BindOpen.Logging.Logs;

namespace BindOpen.Scoping;

/// <summary>
/// This interface defines an application scope.
/// </summary>
public partial interface IBdoScope : IDisposable
{
    /// <summary>
    /// The application domain.
    /// </summary>
    AppDomain AppDomain { get; }

    /// <summary>
    /// The extension item definition store.
    /// </summary>
    IBdoExtensionStore ExtensionStore { get; }

    /// <summary>
    /// The depot store of this instance.
    /// </summary>
    IBdoDepotStore DepotStore { get; }

    /// <summary>
    /// The data store of this instance.
    /// </summary>
    IBdoMetaSet DataStore { get; }

    /// <summary>
    /// The script interpreter.
    /// </summary>
    IBdoScriptInterpreter Interpreter { get; }

    /// <summary>
    /// Creates a new script domain.
    /// </summary>
    /// <param name="metaSet">The meta set to consider.</param>
    /// <param name="scriptword">The script word to consider, if any.</param>
    /// <param name="log">The log object to consider, if any.</param>
    /// <returns>Returns the created script domain.</returns>
    IBdoScriptContext NewScriptDomain(
        IBdoMetaSet metaSet,
        IBdoScriptword scriptword = null,
        IBdoLog log = null);

    /// <summary>
    /// Clears this instance.
    /// </summary>
    void Clear();

    /// <summary>
    /// Checks the integrity of this scope.
    /// </summary>
    /// <param name="checkExtensionStore">Indicates whether to check the extension store.</param>
    /// <param name="checkDataStore">Indicates whether to check the data store.</param>
    /// <param name="log">The log object to consider, if any.</param>
    /// <returns>True if the scope is valid; otherwise, false.</returns>
    bool Check(
        bool checkExtensionStore = false,
        bool checkDataStore = false,
        IBdoLog log = null);
}
