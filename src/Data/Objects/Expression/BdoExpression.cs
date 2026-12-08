using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
namespace BindOpen.Data;

/// <summary>
/// This class represents a data exp that can contain a literal and script texts.
/// </summary>
public class BdoExpression : BdoObject, IBdoExpression
{
    /// <summary>
    /// The value of this instance.
    /// </summary>
    public string Text { get; set; }

    /// <summary>
    /// The kind of this instance.
    /// </summary>
    public BdoExpressionKind ExpressionKind { get; set; } = BdoExpressionKind.Auto;

    /// <summary>
    /// Instantiates a new instance of DataExpression class.
    /// </summary>
    public BdoExpression()
    {
    }

    /// <summary>
    /// Converts from string.
    /// </summary>
    /// <param name="exp">The exp parameter.</param>
    /// <param name="st">The string to consider.</param>
    public static explicit operator string(BdoExpression exp)
    {
        return exp?.ToString();
    }

    /// <summary>
    /// 
    /// </summary>
    public string Key() => Identifier;

    /// <summary>
    /// 
    /// </summary>
    public string Identifier { get; set; }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        return Text;
    }

    /// <summary>
    /// Clones this instance.
    /// </summary>
    /// <returns>Returns a cloned instance.</returns>
    public override object Clone()
    {
        var obj = base.Clone().As<BdoExpression>();

        return obj;
    }
}
