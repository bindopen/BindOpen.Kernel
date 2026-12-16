using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using System;
using System.Collections.Generic;

namespace BindOpen.Logging.Listeners;

/// <summary>
/// Reconstructs a hierarchical <see cref="BdoLog"/> tree from flat structured log entries in O(n).
/// </summary>
public static class BdoLogTreeBuilder
{
    /// <summary>
    /// Reconstructs a <see cref="BdoLog"/> hierarchy from a flat collection of <see cref="BdoFlatLogEntry"/>.
    /// </summary>
    public static BdoLog BuildFromFlat(
        IEnumerable<BdoFlatLogEntry> entries,
        string rootLogId = null)
    {
        var rootLog = BdoLogging.NewLog();
        if (!string.IsNullOrEmpty(rootLogId))
        {
            rootLog.Identifier = rootLogId;
        }

        if (entries is null)
        {
            return rootLog;
        }

        var nodesById = new Dictionary<string, BdoLog>(StringComparer.Ordinal)
        {
            [rootLog.Identifier] = rootLog
        };

        var buffered = entries as IList<BdoFlatLogEntry> ?? [.. entries];

        // Pass 1: Pre-register all known LogId and ChildLogId nodes
        for (var i = 0; i < buffered.Count; i++)
        {
            var entry = buffered[i];
            if (entry is null)
            {
                continue;
            }

            if (!string.IsNullOrEmpty(entry.LogId) && !nodesById.ContainsKey(entry.LogId))
            {
                var node = BdoLogging.NewLog();
                node.Identifier = entry.LogId;
                nodesById[entry.LogId] = node;
            }

            if (!string.IsNullOrEmpty(entry.ChildLogId) && !nodesById.ContainsKey(entry.ChildLogId))
            {
                var childNode = BdoLogging.NewLog();
                childNode.Identifier = entry.ChildLogId;
                childNode.Title = entry.Title;
                childNode.Description = entry.Description;
                nodesById[entry.ChildLogId] = childNode;
            }
        }

        // Pass 2: Attach every event to its parent log in O(1)
        for (var i = 0; i < buffered.Count; i++)
        {
            var entry = buffered[i];
            if (entry is null)
            {
                continue;
            }

            var targetParent = !string.IsNullOrEmpty(entry.LogId) && nodesById.TryGetValue(entry.LogId, out var resolved)
                ? resolved
                : rootLog;

            BdoLog childLog = null;
            if (!string.IsNullOrEmpty(entry.ChildLogId))
            {
                nodesById.TryGetValue(entry.ChildLogId, out childLog);
            }

            var ev = new BdoLogEvent
            {
                Identifier = string.IsNullOrEmpty(entry.EventId) ? evIdFallback() : entry.EventId,
                Kind = entry.Kind,
                Title = entry.Title,
                Description = entry.Description,
                Date = entry.Date,
                ResultCode = entry.ResultCode,
                Source = entry.Source,
                Log = childLog
            };

            targetParent.AddEvent(ev);
        }

        return rootLog;

        static string evIdFallback() => Guid.NewGuid().ToString("N");
    }
}