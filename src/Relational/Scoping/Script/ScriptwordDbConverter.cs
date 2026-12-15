using BindOpen.Data;
using BindOpen.Data.Assemblies;
using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using BindOpen.Scoping.Fluent;

namespace BindOpen.Scoping.Script;

/// <summary>
/// This class provides operations to convert between the script word database entity and its poco.
/// </summary>
public static class ScriptwordDbConverter
{
    /// <summary>
    /// Converts the script word poco into a database entity.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <param name="context">The database context to consider.</param>
    /// <param name="root">Indicates whether to consider the root of the poco tree.</param>
    /// <returns>The database entity object.</returns>
    public static ScriptwordDb ToDb(
        this IBdoScriptword poco,
        DataDbContext context,
        bool root = true)
    {
        if (poco == null) return null;

        ScriptwordDb dbItem = new();

        if (root) poco = poco?.Root() as IBdoScriptword;

        dbItem.UpdateFromPoco(poco, context);

        return dbItem;
    }

    /// <summary>
    /// Creates or updates a script word database entity from the specified poco.
    /// </summary>
    /// <param name="dbItem">The database entity to update.</param>
    /// <param name="poco">The poco to consider.</param>
    /// <param name="context">The database context to consider.</param>
    /// <returns>The updated database entity object.</returns>
    public static ScriptwordDb UpdateFromPoco(
        this ScriptwordDb dbItem,
        IBdoScriptword poco,
        DataDbContext context)
    {
        if (dbItem == null) return null;

        if (poco == null) return dbItem;

        MetaDataDbConverter.UpdateFromPoco<MetaDataDb>(dbItem, poco, context);
        dbItem.ValueType = DataValueTypes.Any;
        dbItem.TokenKind = poco.TokenKind;
        dbItem.Text = poco.Text;

        if (context == null)
        {
            dbItem.Child = poco.Child.ToDb(context, false);
        }
        else
        {
            dbItem.Child = context.Upsert(poco.Child);
        }

        if (dbItem.Child != null)
        {
            dbItem.Child.Parent = dbItem;
            dbItem.Child.ParentId = dbItem.Identifier;
        }

        return dbItem;
    }

    /// <summary>
    /// Converts the script word database entity into a poco.
    /// </summary>
    /// <param name="dbItem">The database entity to consider.</param>
    /// <returns>The poco object.</returns>
    public static IBdoScriptword ToPoco(
        this ScriptwordDb dbItem)
    {
        if (dbItem == null) return null;

        BdoScriptword poco = new()
        {
            Identifier = dbItem.Identifier,
            Name = dbItem.Name,
            TokenKind = dbItem.TokenKind,
            Text = dbItem.Text,
            DataType = new BdoDataType(dbItem.ClassReference?.ToPoco())
            {
                DefinitionUniqueName = dbItem.DefinitionUniqueName,
                Identifier = dbItem.Identifier,
                ValueType = DataValueTypes.Scriptword
            },
            Schema = dbItem.Schema?.ToPoco(),
            ExpressionKind = BdoExpressionKind.Word
        };

        poco.WithChild(dbItem.Child?.ToPoco());

        if (dbItem.MetaItems is { Count: > 0 })
        {
            var items = new IBdoMetaData[dbItem.MetaItems.Count];
            int idx = 0;
            foreach (var metaDb in dbItem.MetaItems)
            {
                var item = metaDb.ToPoco();
                if (item != null)
                {
                    item.Parent = poco;
                }
                items[idx++] = item;
            }

            poco.WithDetail(BdoData.NewSet().AddItems(items));
        }

        return poco;
    }
}