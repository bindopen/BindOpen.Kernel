using BindOpen.Data.Assemblies;
using BindOpen.Data.Meta.Reflection;
using BindOpen.Logging.Logs;

namespace BindOpen.Data.Meta;

/// <summary>
/// Represents a BindOpen metadata object encapsulating a typed CLR instance
/// and a set of property metadata elements.
/// </summary>
public class BdoMetaObject : BdoMetaData, IBdoMetaObject
{
    private bool _isDisposed;

    /// <summary>
    /// Gets or sets the metadata set representing the properties of this object.
    /// </summary>
    public IBdoMetaSet Detail { get; set; } = BdoData.NewSet();

    /// <summary>
    /// Initializes a new instance of the <see cref="BdoMetaObject"/> class.
    /// </summary>
    public BdoMetaObject() : this(null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BdoMetaObject"/> class.
    /// </summary>
    /// <param name="name">The name of the metadata object.</param>
    /// <param name="namePreffix">The prefix used when generating a default name.</param>
    /// <param name="id">The unique identifier of the metadata object.</param>
    public BdoMetaObject(
        string name = null,
        string namePreffix = "object_",
        string id = null)
        : base(name, namePreffix, id)
    {
        this.WithDataType(DataValueTypes.Object);
    }

    /// <summary>
    /// Gets or sets the property metadata with the specified key.
    /// </summary>
    /// <param name="key">The key of the property metadata.</param>
    /// <returns>The matching metadata element, or <see langword="null"/> if not found.</returns>
    public IBdoMetaData this[string key]
    {
        get => Detail?[key];
        set
        {
            if (value == null)
            {
                Detail?.Remove(key);
                return;
            }

            Detail ??= BdoData.NewSet();
            value.Parent = this;
            Detail.Insert(value.WithName(key));
        }
    }

    /// <summary>
    /// Synchronizes the underlying CLR object data with the metadata object's property items.
    /// </summary>
    /// <returns><see langword="true"/> if the object instance was created and hydrated; otherwise, <see langword="false"/>.</returns>
    public bool UpdateObjectData()
    {
        if (DataType?.IsSpecified() == true)
        {
            if (Detail != null)
            {
                foreach (var prop in Detail)
                {
                    if (prop is IBdoMetaObject childMetaObj && childMetaObj.GetData(Scope) == null)
                    {
                        childMetaObj.UpdateObjectData();
                    }
                }
            }

            var dataType = DataType.GetRuntimeType(Scope);
            var obj = AssemblyHelper.CreateInstance(dataType);
            if (obj != null)
            {
                obj.UpdateFromMeta(Detail, scope: Scope);
                SetData(obj);
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Updates this instance and its <see cref="Detail"/> set from the specified item.
    /// </summary>
    /// <param name="item">The source item to update from.</param>
    /// <param name="areas">The areas to consider during the update.</param>
    /// <param name="updateModes">The update modes governing additions, updates, and removals.</param>
    /// <param name="log">Optional log used for tracking.</param>
    public override void Update(
        object item,
        string[] areas = null,
        UpdateModes[] updateModes = null,
        IBdoLog log = null)
    {
        base.Update(item, areas, updateModes, log);

        if (item is IBdoMetaObject metaObj && metaObj.Detail != null)
        {
            Detail ??= BdoData.NewSet();
            Detail.Update(metaObj.Detail, areas, updateModes, log);
        }
        else if (item is IBdoMetaSet metaSet)
        {
            Detail ??= BdoData.NewSet();
            Detail.Update(metaSet, areas, updateModes, log);
        }

        if (Detail != null)
        {
            foreach (var prop in Detail)
            {
                if (prop != null)
                {
                    prop.Parent = this;
                }
            }
        }
    }

    /// <summary>
    /// Returns a string representation of this instance.
    /// </summary>
    /// <returns>An empty string.</returns>
    public override string ToString() => string.Empty;

    /// <summary>
    /// Creates a deep copy of this instance and its <see cref="Detail"/> set.
    /// </summary>
    /// <returns>A cloned <see cref="BdoMetaObject"/> instance.</returns>
    public override object Clone()
    {
        var el = base.Clone() as BdoMetaObject;

        if (el != null)
        {
            el.Detail = Detail?.Clone() as IBdoMetaSet;
            if (el.Detail != null)
            {
                foreach (var prop in el.Detail)
                {
                    if (prop != null)
                    {
                        prop.Parent = el;
                    }
                }
            }
        }

        return el;
    }

    /// <summary>
    /// Clears the data, reference, and all property metadata items of this instance.
    /// </summary>
    public override void Clear()
    {
        base.Clear();
        Detail?.Clear();
    }

    /// <summary>
    /// Releases the managed resources used by this instance.
    /// </summary>
    /// <param name="isDisposing"><see langword="true"/> when called from <see cref="System.IDisposable.Dispose"/>.</param>
    protected override void Dispose(bool isDisposing)
    {
        if (_isDisposed)
        {
            return;
        }

        if (isDisposing)
        {
            Detail?.Dispose();
            Detail = null;
        }

        _isDisposed = true;
        base.Dispose(isDisposing);
    }
}