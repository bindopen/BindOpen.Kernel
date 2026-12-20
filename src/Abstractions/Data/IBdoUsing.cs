using System.Collections.Generic;
namespace BindOpen.Data;

/// <summary>
/// This interface defines an item that uses other items.
/// </summary>
public interface IBdoUsing
{
    /// <summary>
    /// The ids of the items used by this item.
    /// </summary>
    IList<string> UsedItemIds { get; set; }
}
