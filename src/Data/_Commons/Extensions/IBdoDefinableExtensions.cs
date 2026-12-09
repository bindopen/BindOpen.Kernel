using System;
namespace BindOpen.Data;

/// <summary>
/// 
/// </summary>
public static class IBdoDefinableExtensions
{
    /// <summary>
    /// Assigns the given definition unique name to the definable object.
    /// </summary>
    /// <typeparam name="T">The type of the definable object.</typeparam>
    /// <param name="obj">The definable object.</param>
    /// <param name="definitionUniqueName">The unique name of the definition to assign.</param>
    /// <returns>Returns the object with the definition unique name assigned.</returns>
    public static T WithDefinition<T>(
        this T obj,
        string definitionUniqueName)
        where T : IBdoDefinable
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.DefinitionUniqueName = definitionUniqueName;
        return obj;
    }
}
