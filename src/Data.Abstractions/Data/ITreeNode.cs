namespace BindOpen.Data;

/// <summary>
/// This interface defines a tree node.
/// </summary>
public interface ITreeNode<T> : IReferenced, IParent<T>, IChild<T>
    where T : IReferenced
{
}
