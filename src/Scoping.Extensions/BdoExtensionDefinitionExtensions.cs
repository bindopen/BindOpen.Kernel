using BindOpen.Data;
using BindOpen.Data.Helpers;

namespace BindOpen.Scoping;

/// <summary>
/// Provides extension methods for <see cref="IBdoExtensionDefinition"/>.
/// </summary>
public static class BdoExtensionDefinitionExtensions
{
    /// <summary>
    /// Updates this instance with the specified attribute information.
    /// </summary>
    /// <param name="definition">The definition to update.</param>
    /// <param name="attribute">The attribute containing metadata to apply.</param>
    public static void UpdateFrom(
        this IBdoExtensionDefinition definition,
        MetaExtensionAttribute attribute)
    {
        if (definition == null || attribute == null)
            return;

        if (!string.IsNullOrEmpty(attribute.Name))
        {
            int dollarIndex = attribute.Name.IndexOf('$');
            definition.Name = dollarIndex >= 0
                ? attribute.Name[(dollarIndex + 1)..]
                : attribute.Name;
        }

        if (!string.IsNullOrEmpty(attribute.Title))
        {
            definition.Title = BdoData.NewDictionary(attribute.Title);
        }

        if (!string.IsNullOrEmpty(attribute.Description))
        {
            definition.Description = BdoData.NewDictionary(attribute.Description);
        }

        if (!string.IsNullOrEmpty(attribute.CreationDate))
        {
            definition.CreationDate = attribute.CreationDate.ToDateTime();
        }

        if (!string.IsNullOrEmpty(attribute.LastModificationDate))
        {
            definition.LastModificationDate = attribute.LastModificationDate.ToDateTime();
        }
    }
}