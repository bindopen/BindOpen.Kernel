using BindOpen.Data.Helpers;
using BindOpen.Data.Objects;
using BindOpen.Scoping.Script;

namespace BindOpen.Data.Objects;

/// <summary>
/// This class represents a Db converter of expressions.
/// </summary>
public static class ExpressionDbConverter
{
    /// <summary>
    /// Converts an expression poco into a database entity one.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <param name="context">The database context to use.</param>
    /// <returns>The database entity object.</returns>
    public static ExpressionDb ToDb(
        this IBdoExpression poco,
        DataDbContext context)
    {
        if (poco == null) return null;

        ExpressionDb dbItem = new();
        dbItem.UpdateFromPoco(poco, context);

        return dbItem;
    }

    /// <summary>
    /// Updates an expression database entity from a poco.
    /// </summary>
    /// <param name="dbItem">The database entity to update.</param>
    /// <param name="poco">The poco to consider.</param>
    /// <param name="context">The database context to use.</param>
    /// <returns>The updated database entity object.</returns>
    public static ExpressionDb UpdateFromPoco(
        this ExpressionDb dbItem,
        IBdoExpression poco,
        DataDbContext context)
    {
        if (dbItem == null) return null;

        if (poco == null) return dbItem;

        poco.Identifier ??= GlobalHelpers.NewGuid();

        dbItem.ExpressionKind = poco.ExpressionKind;
        dbItem.Identifier = poco.Identifier;
        dbItem.Text = poco.Text;

        if (poco is IBdoScriptword wordPoco)
        {
            if (dbItem.Scriptword?.Identifier != poco?.Identifier)
            {
                dbItem.Scriptword = ScriptwordDbConverter.ToDb(wordPoco, context);
            }
            else if (wordPoco != null)
            {
                dbItem.Scriptword ??= new();
                dbItem.Scriptword.UpdateFromPoco(wordPoco, context);
            }
        }

        return dbItem;
    }

    /// <summary>
    /// Converts an expression database entity into a poco one.
    /// </summary>
    /// <param name="dbItem">The database entity to consider.</param>
    /// <returns>The poco object.</returns>
    public static IBdoExpression ToPoco(
        this ExpressionDb dbItem)
    {
        if (dbItem == null) return null;

        IBdoExpression poco;

        if (dbItem.ExpressionKind == BdoExpressionKind.Word)
        {
            poco = dbItem.Scriptword.ToPoco();
        }
        else
        {
            poco = new BdoExpression()
            {
                Identifier = dbItem.Identifier,
                ExpressionKind = dbItem.ExpressionKind,
                Text = dbItem.Text
            };
        }

        return poco;
    }
}
