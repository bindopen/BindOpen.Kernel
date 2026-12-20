using BindOpen.Data;
using BindOpen.Data.Objects;
using System;

namespace BindOpen.Logging.Events;

/// <summary>
/// This interface defines an event.
/// </summary>
public interface IBdoEvent :
    IBdoObject,
    IIdentified, INamed,
    ITitled, IDescribed, IReferenced,
    IDated, IBdoDetailed,
    IDisposable
{
    /// <summary>
    /// Gets or sets the criticality of this instance.
    /// </summary>
    Criticalities Criticality { get; set; }

    /// <summary>
    /// Gets or sets the date of this instance.
    /// </summary>
    DateTime? Date { get; set; }

    /// <summary>
    /// Gets or sets the kind of this instance.
    /// </summary>
    BdoEventKinds Kind { get; set; }

    /// <summary>
    /// Gets or sets the long description of this instance.
    /// </summary>
    string LongDescription { get; set; }
}