using System;

namespace BindOpen.Hosting;

/// <summary>
/// This enumeration defines the kinds of host events.
/// </summary>
[Flags]
public enum HostBdoEventKinds
{
    /// <summary>
    /// No event.
    /// </summary>
    None = 0,

    /// <summary>
    /// The event raised when the host is initialized successfully.
    /// </summary>
    OnInitSuccess = 0x1,

    /// <summary>
    /// The event raised when the host initialization fails.
    /// </summary>
    OnInitFailure = 0x1 << 1,

    /// <summary>
    /// The event raised when the host execution succeeds.
    /// </summary>
    OnExecutionSucess = 0x1 << 2,

    /// <summary>
    /// The event raised when the host execution fails.
    /// </summary>
    OnExecutionFailure = 0x1 << 3,

    /// <summary>
    /// Any host event.
    /// </summary>
    Any = OnInitSuccess | OnInitFailure | OnExecutionSucess | OnExecutionFailure
}