namespace BindOpen.Data.Schema;

/// <summary>
/// Provides extension methods to manage the rules and items of a data schema.
/// </summary>
public static partial class IBdoSchemaExtensions
{
    /// <summary>
    /// Gets the rule set of the schema, or creates a new one if it does not exist.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <returns>The rule set of the schema.</returns>
    public static IBdoGroupsOf<IBdoSchemaRule> GetOrNewRuleSet(this IBdoSchema schema)
    {
        return schema.RuleSet ??= BdoData.NewGroupsOf<IBdoSchemaRule>();
    }

    /// <summary>
    /// Gets the item set of the schema, or creates a new one if it does not exist.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <returns>The item set of the schema.</returns>
    public static IBdoSchemaSet GetOrNewItemSet(this IBdoSchema schema)
    {
        return schema.ItemSet ??= BdoData.NewSchemaSet();
    }
}
