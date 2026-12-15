using BindOpen.Scoping.Tasks;
using System.Reflection;

namespace BindOpen.Scoping.Functions;

/// <summary>
/// This class provides extension methods for <see cref="IBdoFunctionDefinition"/>.
/// </summary>
public static partial class BdoFunctionDefinitionExtensions
{
    /// <summary>
    /// Updates this instance with the information of the specified member.
    /// </summary>
    /// <param name="definition">The definition to update.</param>
    /// <param name="info">The member information to consider.</param>
    public static void UpdateFrom(
        this IBdoFunctionDefinition definition,
        MemberInfo info)
    {
        if (definition == null || info == null)
            return;

        // Iterate over all [BdoFunction] attributes (AllowMultiple = true)
        foreach (var connectorAttribute in info.GetCustomAttributes<BdoFunctionAttribute>())
        {
            definition.UpdateFrom(connectorAttribute);
        }

        definition.Name ??= info.Name;
    }

    /// <summary>
    /// Updates this instance with metadata from the specified reference definition.
    /// </summary>
    /// <param name="definition">The definition to update.</param>
    /// <param name="refDef">The reference definition to copy metadata from.</param>
    public static void Update(
        this IBdoFunctionDefinition definition,
        IBdoFunctionDefinition refDef)
    {
        if (definition == null || refDef == null || ReferenceEquals(definition, refDef))
            return;

        // Cast to base interface to avoid infinite recursion on this extension method
        ((IBdoExtensionDefinition)definition).Update(refDef);
    }
}