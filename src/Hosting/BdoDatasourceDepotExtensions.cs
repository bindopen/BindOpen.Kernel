using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Data.Stores;
using BindOpen.Hosting.Settings;
using Microsoft.Extensions.Configuration;
using System.Linq;

namespace BindOpen.Hosting;

/// <summary>
/// This static class provides extension methods for <see cref="IBdoDatasourceDepot"/>.
/// </summary>
public static class BdoDatasourceDepotExtensions
{
    /// <summary>
    /// Adds sources from connection strings.
    /// </summary>
    /// <param name="depot">The datasource depot to consider.</param>
    /// <param name="config">The config to consider.</param>
    /// <param name="keyName">The key name to consider.</param>
    public static IBdoDatasourceDepot AddFromConnectionStrings<T>(
        this T depot,
        IConfiguration config,
        string keyName = "connectionStrings")
        where T : IBdoDatasourceDepot
    {
        if (depot != null && config != null)
        {
            var sections = config.GetSection(keyName).GetChildren();
            foreach (var section in sections)
            {
                var datasource = BdoData.NewMetaBinder<BdoDatasource>(
                    depot.Scope,
                    BdoData.NewSet(
                        (IBdoDatasource.__ConnectionString_DatasourceKind, DatasourceKind.Database),
                        (IBdoDatasource.__ConnectionString_Token, section.Value)))
                    .WithName(section.Key);
                depot.Add(datasource);
            }
        };

        return depot;
    }

    /// <summary>
    /// Adds sources from settings.
    /// </summary>
    /// <param name="depot">The datasource depot to consider.</param>
    /// <param name="settings">The settings to consider.</param>
    /// <param name="tokens">The meta tokens to consider.</param>
    public static IBdoDatasourceDepot AddFromSettings<T>(
        this T depot,
        IBdoSettings settings,
        params object[] tokens)
        where T : IBdoDatasourceDepot
    {
        if (!(tokens?.Length > 0))
        {
            tokens = ["^$datasources"];
        }

        if (depot != null && settings != null)
        {
            var meta = settings.Detail?.Descendant<IBdoConfiguration>(tokens);

            if (meta is IBdoConfiguration subConfig)
            {
                foreach (var childMeta in subConfig)
                {
                    if (childMeta == null) continue;

                    var sourceItems = (childMeta as IBdoMetaObject)?.Detail ?? childMeta;
                    var set = BdoData.NewSet().AddItems(sourceItems.ToArray());

                    var source = depot.Scope.NewMetaBinder<BdoDatasource>(set);
                    source.WithName(childMeta.Name);
                    source.WithDataType(childMeta.DataType);
                    depot.Add(source);
                }
            }
        }
        return depot;
    }
}