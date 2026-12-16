using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Logging.Events;

/// <summary>
/// Provides extension methods for <see cref="BdoEventKinds"/>.
/// </summary>
public static class BdoEventKindsExtensions
{
    /// <summary>
    /// Gets the highest severity event kind among the specified event kinds.
    /// </summary>
    /// <param name="eventKinds">The collection of event kinds to evaluate.</param>
    /// <returns>The highest severity <see cref="BdoEventKinds"/> found, or <see cref="BdoEventKinds.None"/> if empty or <see langword="null"/>.</returns>
    public static BdoEventKinds Max(this IEnumerable<BdoEventKinds> eventKinds)
    {
        var maxKind = BdoEventKinds.None;
        if (eventKinds != null)
        {
            foreach (var currentKind in eventKinds)
            {
                maxKind = currentKind.Max(maxKind);
            }
        }

        return maxKind;
    }

    /// <summary>
    /// Determines whether the collection contains the specified event kind.
    /// </summary>
    /// <param name="eventKinds">The collection of event kinds to inspect.</param>
    /// <param name="kind">The event kind to look for.</param>
    /// <returns><see langword="true"/> if the collection is not <see langword="null"/> and contains a matching event kind; otherwise, <see langword="false"/>.</returns>
    public static bool Has(this IEnumerable<BdoEventKinds> eventKinds, BdoEventKinds kind)
    {
        if (eventKinds == null)
            return false;

        return kind == BdoEventKinds.Any
            ? eventKinds.Any()
            : eventKinds.Any(q => q == BdoEventKinds.Any || q.HasFlag(kind));
    }

    /// <summary>
    /// Returns the higher severity event kind between two specified event kinds.
    /// </summary>
    /// <param name="eventKind1">The first event kind to compare.</param>
    /// <param name="eventKind2">The second event kind to compare.</param>
    /// <returns>The <see cref="BdoEventKinds"/> with the higher severity.</returns>
    public static BdoEventKinds Max(this BdoEventKinds eventKind1, BdoEventKinds eventKind2)
    {
        if (eventKind2 == BdoEventKinds.Any) return eventKind1;
        if (eventKind1 == BdoEventKinds.Any) return eventKind2;

        return GetSeverityRank(eventKind1) >= GetSeverityRank(eventKind2)
            ? eventKind1
            : eventKind2;
    }

    /// <summary>
    /// Determines whether the first event kind has a strictly higher severity than the second one.
    /// </summary>
    /// <param name="eventKind1">The first event kind to compare.</param>
    /// <param name="eventKind2">The second event kind to compare.</param>
    /// <returns><see langword="true"/> if <paramref name="eventKind1"/> is more severe than <paramref name="eventKind2"/>; otherwise, <see langword="false"/>.</returns>
    public static bool IsGreaterThan(this BdoEventKinds eventKind1, BdoEventKinds eventKind2)
    {
        return GetSeverityRank(eventKind1) > GetSeverityRank(eventKind2);
    }

    private static int GetSeverityRank(BdoEventKinds kind)
    {
        return kind switch
        {
            BdoEventKinds.Exception => 6,
            BdoEventKinds.Error => 5,
            BdoEventKinds.Warning => 4,
            BdoEventKinds.Checkpoint => 3,
            BdoEventKinds.Message => 2,
            BdoEventKinds.Other => 1,
            _ => 0
        };
    }
}