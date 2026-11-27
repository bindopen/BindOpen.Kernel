using BindOpen.Scoping.Functions;
using System.Reflection;

namespace BindOpen.Scoping;

/// <summary>
/// This class represents an application 
/// </summary>
public static class BdoFunctionDefinitionExtensions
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
        if (definition != null && info != null)
        {
            // we update definition from function attribute

            foreach (var attribute in info.GetCustomAttributes(typeof(BdoFunctionAttribute)))
            {
                var functionAttribute = attribute as BdoFunctionAttribute;
                definition.UpdateFrom(functionAttribute);
            }

            definition.Name ??= info.Name;
        }
    }

    /// <summary>
    /// Updates this instance with the specified attribute information.
    /// </summary>
    /// <param name="definition">The definition to consider.</param>
    /// <param name="attribute">The attribute to consider.</param>
    public static void Update(
        this IBdoFunctionDefinition definition,
        IBdoFunctionDefinition refDef)
    {
        if (definition != null && refDef != null)
        {
            definition.Update(refDef);
        }
    }
}
