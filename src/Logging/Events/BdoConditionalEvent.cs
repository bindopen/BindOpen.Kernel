using BindOpen.Data;
using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Scoping;

namespace BindOpen.Logging.Events;

/// <summary>
/// This class represents a conditional event.
/// </summary>
public class BdoConditionalEvent : BdoEvent, IBdoConditionalEvent
{
    // ------------------------------------------
    // PROPERTIES
    // ------------------------------------------

    #region Properties

    /// <summary>
    /// Condition script of this instance.
    /// </summary>
    public IBdoCondition Condition { get; set; }

    #endregion

    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the BdoConditionalEvent class.
    /// </summary>
    public BdoConditionalEvent()
    {
    }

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
        if (Condition != null)
        {
            var localVarSet = BdoData.NewSet().AddItems(BdoData.__VarName_This, this);
            localVarSet.AddItems(varSet?.ToArray());

            var b = scope?.Interpreter?.Evaluate(Condition, localVarSet, log) == true;

            return b;
        }

        return true;
    }

    #endregion
}
