using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;

namespace BindOpen.Data;

/// <summary>
/// This class represents a data exp that can contain a literal and script texts.
/// </summary>
public class BdoReference : BdoObject, IBdoReference
{
    public BdoReferenceKind Kind { get; set; } = BdoReferenceKind.Expression;

    /// <summary>
    /// The script word of this instance.
    /// </summary>
    public IBdoExpression Expression { get; set; }

    public IBdoMetaData MetaData { get; set; }

    /// <summary>
    /// Instantiates a new instance of BdoReference class.
    /// </summary>
    public BdoReference()
    {
    }

    /// <summary>
    /// Converts from string.
    /// </summary>
    /// <param name="reference">The reference parameter.</param>
    /// <param name="st">The string to consider.</param>
    public static explicit operator string(BdoReference reference)
    {
        return reference?.ToString();
    }

    /// <summary>
    /// Converts from string.
    /// </summary>
    /// <param name="exp">The exp parameter.</param>
    /// <param name="st">The string to consider.</param>
    public static explicit operator BdoReference(BdoExpression exp)
    {
        return BdoData.NewRef(exp);
    }

    /// <summary>
    /// 
    /// </summary>
    public virtual string Key() => Kind switch
    {
        BdoReferenceKind.Identifier => Identifier,
        BdoReferenceKind.MetaData => MetaData?.Name,
        _ => null
    };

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
        return Kind switch
        {
            BdoReferenceKind.Expression => Expression?.ToString(),
            BdoReferenceKind.Identifier => "{{id=" + Identifier + "}}",
            BdoReferenceKind.MetaData => MetaData?.ToString(),
            _ => null
        };
    }

    /// <summary>
    /// Clones this instance.
    /// </summary>
    /// <returns>Returns a cloned instance.</returns>
    public override object Clone()
    {
        var obj = base.Clone().As<BdoReference>();

        obj.Expression = Expression?.Clone<BdoExpression>();
        obj.MetaData = MetaData?.Clone<BdoMetaData>();

        return obj;
    }
}
