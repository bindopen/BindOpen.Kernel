using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;

namespace BindOpen.Data.Schema;

/// <summary>
/// This class represents a catalog el that is an el whose els are entities.
/// </summary>
public partial class BdoSchemaSet : BdoSet<IBdoSchema>, IBdoSchemaSet
{
    /// <summary>
    /// Converts from data element array.
    /// </summary>
    /// <param name="elems">The elems to consider.</param>
    public static explicit operator BdoSchemaSet(IBdoSchema[] elems)
    {
        return BdoData.NewSchemaSet(elems);
    }

    /// <summary>
    /// Converts from data element array.
    /// </summary>
    /// <param name="metaSet">The metaSet parameter.</param>
    /// <param name="elems">The elems to consider.</param>
    public static explicit operator IBdoSchema[](BdoSchemaSet metaSet)
    {
        return metaSet?.ToArray();
    }

    /// <summary>
    /// Initializes a new instance of the BdoSchemaSet class.
    /// </summary>
    public BdoSchemaSet() : base()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    [BdoProperty("name")]
    public string Name { get; set; }

    /// <summary>
    /// Returns a text node representing this instance.
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        return string.Empty;
    }

    /// <summary>
    /// Clones this instance.
    /// </summary>
    /// <returns>Returns a cloned instance.</returns>
    public override object Clone()
    {
        var el = base.Clone().As<BdoSchemaSet>();

        return el;
    }
}
