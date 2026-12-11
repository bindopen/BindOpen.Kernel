using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Data.Meta.Reflection;
using BindOpen.Scoping.Fluent;

namespace BindOpen.Scoping;

/// <summary>
/// This static class provides methods to handle configs.
/// </summary>
public static class IBdoExtensionExtensions
{
    /// <summary>
    /// Converts the specified extension to a metadata object.
    /// </summary>
    /// <param name="extension">The extension to consider.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="name">The name to assign.</param>
    /// <param name="onlyMetaAttributes">If <c>true</c>, only metadata attributes are copied; otherwise all properties are included.</param>
    /// <returns>Returns the metadata object built from the extension.</returns>
    public static IBdoMetaObject ToMeta(
        this IBdoExtension extension,
        IBdoScope scope,
        string name = null,
        bool onlyMetaAttributes = true)
    {
        if (scope != null && extension != null)
        {
            var extensionKind = extension.GetValueType().GetExtensionKind();
            var extensionDefinition = scope.ExtensionStore?.GetDefinitionFromType(extension.GetType());

            var meta = BdoData.NewObject(name)
                .WithDataType(extensionKind, extensionDefinition?.UniqueName)
                .WithId(extension?.Identifier)
                .WithScope(scope)
                .WithData(extension)
                .UpdateTree(onlyMetaAttributes)
                .WithName(name);

            return meta;
        }

        return null;
    }
}
