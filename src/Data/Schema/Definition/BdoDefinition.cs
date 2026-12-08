using BindOpen.Data.Objects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Schema;

/// <summary>
/// This class represents a config.
/// </summary>
public partial class BdoDefinition : BdoSchemaSet, IBdoDefinition
{
    private readonly string _preffix = "def_";

    /// <summary>
    /// Instantiates a new instance of the BdoDefinition class.
    /// </summary>
    public BdoDefinition() : base()
    {
    }

    /// <summary>
    /// Instantiates a new instance of the BdoDefinition class.
    /// </summary>
    public BdoDefinition(
        string name,
        string preffix) : base()
    {
        _preffix = preffix;
        this.WithName(name);
    }

    /// <summary>
    /// The using file paths of this instance.
    /// </summary>
    public IList<string> UsedItemIds { get; set; }

    /// <summary>
    /// Creation date of this instance.
    /// </summary>
    public DateTime? CreationDate { get; set; }

    /// <summary>
    /// Last modification date of this instance.
    /// </summary>
    public DateTime? LastModificationDate { get; set; }

    /// <summary>
    /// The index of this instance.
    /// </summary>
    public int? Index { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public ITBdoDictionary<string> Title { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public ITBdoDictionary<string> Description { get; set; }

    public IBdoDefinition Parent { get; set; }

    protected ITBdoSet<IBdoDefinition> _children = null;

    public ITBdoSet<IBdoDefinition> _Children { get => _children; set { _children = value; } }

    public Q InsertChild<Q>(Action<Q> updater) where Q : IBdoDefinition, new()
    {
        var child = BdoData.NewDefinition<Q>();
        updater?.Invoke(child);

        child.WithParent<IBdoDefinition, IBdoDefinition>(this);

        return child;
    }

    public void RemoveChildren(Predicate<IBdoDefinition> filter = null, bool isRecursive = false)
    {
        _children?.Remove(filter);

        if (isRecursive && _children?.Count > 0)
        {
            foreach (var child in _children)
            {
                child.RemoveChildren(filter, true);
            }
        }
    }
}