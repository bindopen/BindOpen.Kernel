using BindOpen.Logging.Events;
using BindOpen.Logging.Listeners;
using BindOpen.Logging.Logs;
using System;

namespace BindOpen.Logging;

/// <summary>
/// Forwards real-time <see cref="IBdoLog"/> tree events to delegate callbacks.
/// </summary>
public sealed class DelegateLogListener(
    Action<IBdoEvent, IBdoLog, int> onEventAdded = null,
    Action<IBdoLog, int> onExecutionUpdated = null,
    Action<IBdoLog, int> onDetailUpdated = null) : IBdoLogListener
{
    public void OnEventAdded(IBdoEvent ev, IBdoLog log, int depth)
        => onEventAdded?.Invoke(ev, log, depth);

    public void OnExecutionUpdated(IBdoLog log, int depth)
        => onExecutionUpdated?.Invoke(log, depth);

    public void OnDetailUpdated(IBdoLog log, int depth)
        => onDetailUpdated?.Invoke(log, depth);
}