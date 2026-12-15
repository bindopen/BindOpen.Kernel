using BindOpen.Data.Objects;

namespace BindOpen.Data.Conditions;

/// <summary>
/// This class represents a condition.
/// </summary>
public abstract class BdoCondition : BdoObject, IBdoCondition
{
    /// <summary>
    /// The value that expresses that the condition is satisfied.
    /// </summary>
    public IBdoCompositeCondition Parent { get; set; }

    /// <summary>
    /// The value that expresses that the condition is satisfied.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// The kind of this instance.
    /// </summary>
    public BdoConditionKind Kind { get; set; }

    /// <summary>
    /// Instantiates a new instance of the Condition class.
    /// </summary>
    protected BdoCondition() : base()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public string Identifier { get; set; }

    /// <summary>
    /// Returns the key of this instance.
    /// </summary>
    /// <returns>Returns the key of this instance.</returns>
    public string Key() => Name;
}
