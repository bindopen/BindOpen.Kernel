using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;

namespace BindOpen.Data;

/// <summary>
/// This class represents a data exp that can contain a literal and script texts.
/// </summary>
public static partial class BdoData
{
    /// <summary>
    /// Creates the exp.
    /// </summary>
    /// <param name="conditions">The conditions parameter.</param>
    /// <param name="kind">The kind of exp to consider.</param>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the created exp.</returns>
    public static BdoCompositeCondition NewCondition(
        BdoCompositeConditionKind kind,
        params IBdoCondition[] conditions) => new(kind, conditions);

    /// <summary>
    /// Creates a basic condition between two data items.
    /// </summary>
    /// <param name="arg1">The first argument of the condition.</param>
    /// <param name="ope">The operator of the condition.</param>
    /// <param name="arg2">The second argument of the condition, if any.</param>
    /// <returns>Returns the created condition.</returns>
    public static BdoBasicCondition NewCondition(
        IBdoMetaData arg1,
        DataOperators ope,
        IBdoMetaData arg2 = null) => new(arg1, ope, arg2);

    /// <summary>
    /// Creates a condition from an expression.
    /// </summary>
    /// <param name="exp">The expression to consider.</param>
    /// <returns>Returns the created condition.</returns>
    public static BdoExpressionCondition NewCondition(IBdoExpression exp) => new(exp);

    /// <summary>
    /// Creates a condition from a script.
    /// </summary>
    /// <param name="script">The script to consider.</param>
    /// <returns>Returns the created condition.</returns>
    public static BdoExpressionCondition NewCondition(string script) => new(NewExp(script));
}
