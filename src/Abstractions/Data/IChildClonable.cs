namespace BindOpen.Data;

/// <summary>
/// This interface defines a child that can be cloned with a parent.
/// </summary>
public interface IChildClonable<TChild, TParent>
{
    /// <summary>
    /// Clones this instance.
    /// </summary>
    /// <param name="parent">The parent to associate the clone with.</param>
    /// <returns>Returns a cloned instance.</returns>
    TChild Clone(TParent parent);
}
