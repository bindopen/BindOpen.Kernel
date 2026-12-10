using BindOpen.Data.Objects;
using System;
namespace BindOpen.Data.Conditions;

/// <summary>
/// This class represents an advanced condition.
/// </summary>
public class BdoCompositeCondition : BdoCondition, IBdoCompositeCondition
{
    /// <summary>
    /// Kind of this instance.
    /// </summary>
    public BdoCompositeConditionKind CompositionKind { get; set; } = BdoCompositeConditionKind.And;

    /// <summary>
    /// Instantiates a new instance of the CompositeCondition class.
    /// </summary>
    public BdoCompositeCondition()
    {
    }

    /// <summary>
    /// Instantiates a new instance of the CompositeCondition class.
    /// </summary>
    /// <param name="kind">The kind parameter.</param>
    /// <param name="conditions">The conditions to consider.</param>
    public BdoCompositeCondition(
        BdoCompositeConditionKind kind,
        params IBdoCondition[] conditions)
    {
        CompositionKind = kind;
        _children = new TBdoSet<IBdoCondition>(conditions);
    }

    /// <summary>
    /// Clones this instance: the composition kind is preserved and every child condition
    /// is cloned recursively, then re-linked to the new instance.
    /// </summary>
    /// <returns>Returns a deep-cloned instance of this composite condition.</returns>
    public override object Clone()
    {
        var clone = new BdoCompositeCondition();
        clone.CompositionKind = this.CompositionKind;

        var children = new TBdoSet<IBdoCondition>();

        if (_children != null)
        {
            foreach (var child in _children)
            {
                if (child == null)
                {
                    continue;
                }

                var childClone = child.Clone() as IBdoCondition;

                if (childClone == null)
                {
                    continue;
                }

                childClone.WithParent<IBdoCondition, IBdoCompositeCondition>(clone);
                children.Insert(childClone);
            }
        }

        clone._children = children;

        return clone;
    }

    /// <summary>
    /// The children of this instance.
    /// </summary>
    protected IBdoSet<IBdoCondition> _children = null;

    /// <summary>
    /// The children of this instance.
    /// </summary>
    public IBdoSet<IBdoCondition> _Children { get => _children; set { _children = value; } }

    /// <summary>
    /// Inserts a child condition into this composite condition.
    /// </summary>
    /// <typeparam name="Q">The type of the child condition to insert.</typeparam>
    /// <param name="updater">The updater action to apply to the new child, if any.</param>
    /// <returns>Returns the inserted child condition.</returns>
    public Q InsertChild<Q>(Action<Q> updater) where Q : IBdoCondition, new()
    {
        var child = BdoData.New(updater);
        if (child != null)
        {
            child.WithParent<IBdoCondition, IBdoCompositeCondition>(this);
            _children ??= new TBdoSet<IBdoCondition>();
            _children.Insert(child);
        }

        return child;
    }
    /// <summary>
    /// Removes the children of this composite condition.
    /// </summary>
    /// <param name="filter">The filter to apply on the children, if any.</param>
    /// <param name="isRecursive">Whether to remove the children recursively.</param>
    public void RemoveChildren(Predicate<IBdoCondition> filter = null, bool isRecursive = false)
    {
        if (_children == null) return;

        _children.Remove(filter);

        if (isRecursive)
        {
            foreach (var child in _children)
            {
                if (child is IBdoCompositeCondition compositeChild)
                {
                    compositeChild.RemoveChildren(filter, true);
                }
            }
        }
    }
}
