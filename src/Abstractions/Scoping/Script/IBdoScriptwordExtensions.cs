using System;
namespace BindOpen.Scoping.Script;

/// <summary>
/// Provides extension methods for constructing and navigating <see cref="IBdoScriptword"/> chains.
/// </summary>
public static class IBdoScriptwordExtensions
{
    /// <summary>
    /// Recursively traverses the script chain to find the very last child.
    /// </summary>
    /// <param name="word">The starting scriptword.</param>
    /// <returns>Returns the final <see cref="IBdoScriptword"/> in the chain.</returns>
    public static IBdoScriptword LastChild(this IBdoScriptword word)
    {
        return word?.Child == null ? word : word.Child.LastChild();
    }
}
