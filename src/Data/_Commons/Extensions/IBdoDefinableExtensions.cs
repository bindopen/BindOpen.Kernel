namespace BindOpen.Data;

/// <summary>
/// 
/// </summary>
public static class IBdoDefinableExtensions
{
    public static T WithDefinition<T>(
        this T obj,
        string definitionUniqueName)
        where T : IBdoDefinable
    {
        obj?.DefinitionUniqueName = definitionUniqueName;
        return obj;
    }
}