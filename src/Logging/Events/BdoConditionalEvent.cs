using BindOpen.Data;
using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Logging.Logs;
using BindOpen.Scoping;
using BindOpen.Scoping.Script;
using System;

namespace BindOpen.Logging.Events;

/// <summary>
/// This class represents a conditional event.
/// </summary>
public class BdoConditionalEvent() : BdoEvent(), IBdoConditionalEvent
{
    private bool _isDisposed;

    // ------------------------------------------
    // PROPERTIES
    // ------------------------------------------

    /// <summary>
    /// Condition script of this instance.
    /// </summary>
    public IBdoCondition Condition { get; set; }

    // ------------------------------------------
    // METHODS
    // ------------------------------------------

    /// <summary>
    /// Evaluates the <see cref="Condition"/> of this instance and returns its resulting value.
    /// </summary>
    /// <param name="scope">The scope used to evaluate the condition. May be <see langword="null"/>.</param>
    /// <param name="varSet">The variable set to consider during the evaluation. May be <see langword="null"/>.</param>
    /// <param name="log">The log to consider during the evaluation. May be <see langword="null"/>.</param>
    /// <returns>The value of the evaluated condition; <see langword="true"/> when no condition is defined.</returns>
    public bool GetConditionValue(
        IBdoScope scope = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (Condition == null)
        {
            return true;
        }

        var interpreter = scope?.Interpreter;
        if (interpreter == null)
        {
            return false;
        }

        using var localVarSet = BdoData.NewSet()
            .AddItems(BdoData.__VarName_This, this);

        localVarSet.AddItems(varSet?.ToArray());

        return interpreter.Evaluate(Condition, localVarSet, log) == true;
    }

    /// <summary>
    /// Releases the managed resources used by this instance.
    /// </summary>
    /// <param name="isDisposing"><see langword="true"/> when called from <see cref="IDisposable.Dispose"/>.</param>
    protected override void Dispose(bool isDisposing)
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;

        if (isDisposing)
        {
            Condition?.Dispose();
            Condition = null;
        }

        base.Dispose(isDisposing);
    }
}