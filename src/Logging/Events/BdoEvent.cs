using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using System;

namespace BindOpen.Logging.Events;

/// <summary>
/// This class represents an event.
/// </summary>
public class BdoEvent() : BdoObject(), IBdoEvent
{
    private bool _isDisposed;

    // ------------------------------------------
    // CONVERTERS
    // ------------------------------------------

    /// <summary>
    /// Converts from string.
    /// </summary>
    /// <param name="st">The string to consider.</param>
    public static implicit operator BdoEvent(string st)
        => st is not null
            ? new BdoEvent
            {
                Kind = BdoEventKinds.Message,
                Title = st
            }
            : null;

    /// <summary>
    /// Converts to string.
    /// </summary>
    /// <param name="ev">The event to consider.</param>
    public static implicit operator string(BdoEvent ev) => ev?.Title;

    // ------------------------------------------
    // IReferenced Implementation
    // ------------------------------------------

    /// <summary>
    /// Gets the key identifying this instance.
    /// </summary>
    /// <returns>The key of this instance.</returns>
    public string Key() => Identifier;

    // ------------------------------------------
    // IIdentifiedPoco Implementation
    // ------------------------------------------

    /// <summary>
    /// Gets or sets the identifier of this instance.
    /// </summary>
    public string Identifier { get; set; }

    // ------------------------------------------
    // INamedPoco Implementation
    // ------------------------------------------

    /// <summary>
    /// Gets or sets the name of this instance.
    /// </summary>
    public string Name { get; set; }

    // ------------------------------------------
    // IBdoEvent Implementation
    // ------------------------------------------

    /// <summary>
    /// Gets or sets the display name of this instance.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Gets or sets the description of this instance.
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// Gets or sets the kind of this instance.
    /// </summary>
    public BdoEventKinds Kind { get; set; } = BdoEventKinds.None;

    /// <summary>
    /// Gets or sets the creation date of this instance.
    /// </summary>
    public DateTime? Date
    {
        get => CreationDate;
        set => CreationDate = value;
    }

    /// <summary>
    /// Gets or sets the creation date of this instance.
    /// </summary>
    public DateTime? CreationDate { get; set; }

    /// <summary>
    /// Gets or sets the last modification date of this instance.
    /// </summary>
    public DateTime? LastModificationDate { get; set; }

    /// <summary>
    /// Gets or sets the long description of this instance.
    /// </summary>
    public string LongDescription { get; set; }

    /// <summary>
    /// Gets or sets the criticality of this instance.
    /// </summary>
    public Criticalities Criticality { get; set; } = Criticalities.None;

    // ------------------------------------------
    // IDetailedDataItem Implementation
    // ------------------------------------------

    /// <summary>
    /// Gets or sets the detail of this instance.
    /// </summary>
    public IBdoMetaSet Detail { get; set; }

    // ------------------------------------------
    // IBdoObject & IDisposable Implementation
    // ------------------------------------------

    /// <summary>
    /// Clones this instance.
    /// </summary>
    /// <returns>Returns a cloned instance.</returns>
    public override object Clone()
    {
        var cloned = base.Clone<BdoEvent>();
        if (cloned is not null)
        {
            cloned.Detail = Detail?.Clone<BdoMetaSet>();
        }

        return cloned;
    }

    /// <summary>
    /// Releases the managed resources used by this instance.
    /// </summary>
    /// <param name="isDisposing"><see langword="true"/> when called from <see cref="IDisposable.Dispose"/>.</param>
    protected override void Dispose(bool isDisposing)
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;

        if (isDisposing)
        {
            Detail?.Dispose();
            Detail = null;
        }

        base.Dispose(isDisposing);
    }
}