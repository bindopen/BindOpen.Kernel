using BindOpen.Data.Meta;
using BindOpen.Data.Meta.Reflection;
using BindOpen.Scoping;

namespace BindOpen.Data;

/// <summary>
/// This static class provides methods to create data metaent list.
/// </summary>
public static partial class BdoData
{
    /// <summary>
    /// Defines the parameters of this instance.
    /// </summary>
    /// <param name="scope">The scope of this instance.</param>
    /// <param name="detail">The detail parameter.</param>
    /// <param name="onlyMetaAttributes">The onlyMetaAttributes parameter.</param>
    /// <param name="metas">The parameters to consider.</param>
    /// <returns>Return this instance.</returns>
    public static T NewMetaWrapper<T>(
        this IBdoScope scope,
        IBdoMetaSet detail = null,
        bool onlyMetaAttributes = true)
        where T : IBdoMetaWrapper, new()
    {
        var obj = new T()
            .WithScope(scope);

        if (detail != null)
        {
            obj.Detail.Update(detail);
            obj.UpdateFromMeta(detail, onlyMetaAttributes);
        }

        return obj;
    }
}
