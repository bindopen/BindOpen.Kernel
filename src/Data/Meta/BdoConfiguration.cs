using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using BindOpen.Logging.Logs;
using System;
using System.Collections.Generic;
using System.Linq;
namespace BindOpen.Data.Meta;

/// <summary>
/// This class represents a config.
/// </summary>
public class BdoConfiguration : BdoMetaSet, IBdoConfiguration
{
    /// <summary>
    /// Instantiates a new instance of the BdoBaseConfiguration class.
    /// </summary>
    public BdoConfiguration() : base()
    {
    }

    /// <summary>
    /// The using file paths of this instance.
    /// </summary>
    public IList<string> UsedItemIds { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public override TChild Descendant<TChild>(
        params object[] tokens)
    {
        var token = tokens?.FirstOrDefault();

        object child = default;

        if (token?.ToString().StartsWith('^') == true)
        {
            var tokenSt = token?.ToString().ToSubstring(1);

            if (tokenSt?.StartsWith(':') == true)
            {
                object tokenInt = tokenSt.ToSubstring(1).ToObject(DataValueTypes.Integer);
                if (tokenInt is int index)
                {
                    child = _Children[index];
                }
            }
            else if (token is string key)
            {
                child = this.Child(q => q.BdoKeyEquals(tokenSt), false);
            }

            if (tokens?.Length == 1) return child.As<TChild>();

            if (child is IBdoSet childSet)
            {
                tokens = tokens?.Skip(1).ToArray();
                return childSet.Descendant<TChild>(tokens);
            }
            else
                return default;
        }

        return base.Descendant<TChild>(tokens);
    }

    /// <summary>
    /// The index of this instance.
    /// </summary>
    public new int? Index { get; set; }

    /// <summary>
    /// Creation date of this instance.
    /// </summary>
    public DateTime? CreationDate { get; set; }

    /// <summary>
    /// Last modification date of this instance.
    /// </summary>
    public DateTime? LastModificationDate { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public IBdoDictionary<string> Title { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public IBdoDictionary<string> Description { get; set; }

    /// <summary>
    /// The parent of this instance.
    /// </summary>
    public new IBdoConfiguration Parent { get; set; }

    /// <summary>
    /// The children of this instance.
    /// </summary>
    protected IBdoSet<IBdoConfiguration> _children = null;

    /// <summary>
    /// The children of this instance.
    /// </summary>
    public IBdoSet<IBdoConfiguration> _Children { get => _children; set { _children = value; } }

    /// <summary>
    /// Inserts a new child of the specified type into this instance.
    /// </summary>
    /// <param name="updater">The updater used to configure the new child.</param>
    /// <typeparam name="Q">The type of the new child.</typeparam>
    /// <returns>Returns the inserted child.</returns>
    public Q InsertChild<Q>(Action<Q> updater) where Q : IBdoConfiguration, new()
    {
        var child = BdoData.NewConfig<Q>();
        updater?.Invoke(child);

        if (child != null)
        {
            child.WithParent<IBdoConfiguration, IBdoConfiguration>(this);
            _children ??= BdoData.NewItemSet<IBdoConfiguration>();
            _children.Insert(child);
        }

        return child;
    }

    /// <summary>
    /// Removes the children of this instance matching the specified filter.
    /// </summary>
    /// <param name="filter">The filter used to select the children to remove.</param>
    /// <param name="isRecursive">Specifies whether to remove the children recursively.</param>
    public void RemoveChildren(Predicate<IBdoConfiguration> filter = null, bool isRecursive = false)
    {
        if (_children == null) return;

        _children.Remove(filter);

        if (isRecursive)
        {
            foreach (var child in _children)
            {
                child?.RemoveChildren(filter, true);
            }
        }
    }

    /// <summary>
    /// Updates this instance from the specified item.
    /// </summary>
    /// <param name="item">The item to update from.</param>
    /// <param name="areas">The areas to consider.</param>
    /// <param name="updateModes">The update modes to consider.</param>
    /// <param name="log">The log to populate.</param>
    public override void Update(
        object item,
        string[] areas = null,
        UpdateModes[] updateModes = null,
        IBdoLog log = null)
    {
        if (item is IBdoConfiguration config)
        {
            base.Update(item, areas, updateModes, log);

            if (config._Children?.Count > 0)
            {
                _children ??= BdoData.NewItemSet<IBdoConfiguration>();
                _children?.Update(config._Children, areas, updateModes, log);
            }
        }
        else if (item is IBdoSet<IBdoMetaData> set)
        {
            BdoSetExtensions.Update(this, set, updateModes, areas, log);
        }
        else if (item is IBdoMetaData setItem)
        {
            BdoSetExtensions.Update(this, setItem, updateModes, areas, log);
        }
    }
}
