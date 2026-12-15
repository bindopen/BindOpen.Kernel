namespace BindOpen.Data.Objects;

/// <summary>
/// This class represents a data item set.
/// </summary>
/// <typeparam name="T">The class of the named data items.</typeparam>
public partial class BdoGroupsOf<T> : BdoSet<T>, IBdoGroupsOf<T>
    where T : IReferenced, IGrouped
{
    /// <summary>
    /// Instantiates a new instance of the TBdoGroupsOf class.
    /// </summary>
    public BdoGroupsOf() : base()
    {
    }

    public void RemoveOfGroup(string groupId, bool isRecursive = false)
    {
        Remove(q => q.OfGroup(groupId));

        if (isRecursive)
        {
            foreach (var child in this)
            {
                if (child is IBdoGroupsOf<T> specChild)
                {
                    specChild.RemoveOfGroup(groupId, true);
                }
            }
        }
    }
}
