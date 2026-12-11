using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Scoping.Script;

/// <summary>
/// This class represents a script word within the BindOpen Scripting Language (BOSL).
/// </summary>
/// <remarks>
/// A script word is an atomic unit of an expression (function, variable, or literal) 
/// that can be chained to other script words to form a fluent execution path.
/// </remarks>
public class BdoScriptword : BdoMetaObject, IBdoScriptword
{
    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="BdoScriptword"/> class.
    /// </summary>
    public BdoScriptword() : base()
    {
        ExpressionKind = BdoExpressionKind.Word;
        this.WithDataType(DataValueTypes.Scriptword);
    }

    #endregion

    // -----------------------------------------------
    // CONVERTERS
    // -----------------------------------------------

    #region Converters

    /// <summary>
    /// Explicitly converts a <see cref="BdoScriptword"/> to its string representation.
    /// </summary>
    /// <param name="word">The script word to convert.</param>
    public static explicit operator string(BdoScriptword word)
    {
        return word?.ToString();
    }

    /// <summary>
    /// Concatenates a string with a script word wrapped in BOSL delimiters.
    /// </summary>
    /// <param name="st">The prefix string.</param>
    /// <param name="word">The script word to append.</param>
    /// <returns>A formatted string: "prefix{{script}}".</returns>
    public static string operator +(string st, BdoScriptword word)
        => st + (word == null ? string.Empty : "{{" + word.ToString() + "}}");

    /// <summary>
    /// Concatenates a script word wrapped in BOSL delimiters with a string.
    /// </summary>
    /// <param name="word">The script word prefix.</param>
    /// <param name="st">The suffix string.</param>
    /// <returns>A formatted string: "{{script}}suffix".</returns>
    public static string operator +(BdoScriptword word, string st)
        => (word == null ? string.Empty : "{{" + word.ToString() + "}}") + st;

    #endregion

    // ------------------------------------------
    // IBdoExpression Implementation
    // ------------------------------------------

    #region Properties

    /// <summary>
    /// Gets or sets the raw text value of this instance.
    /// </summary>
    public string Text { get; set; }

    /// <summary>
    /// Gets or sets the expression kind of this instance.
    /// </summary>
    public BdoExpressionKind ExpressionKind { get; set; } = BdoExpressionKind.Word;

    #endregion

    // -----------------------------------------------
    // IBdoScriptword Implementation
    // -----------------------------------------------

    #region IBdoScriptword

    /// <summary>
    /// Adds the specified item.
    /// </summary>
    /// <param name="item">The item of the item to add.</param>
    /// <returns>Returns the new item that has been added.
    /// Returns null if the new item is null or else its name is null.</returns>
    /// <remarks>The new item must have a name.</remarks>
    public IBdoMetaData Insert(IBdoMetaData item)
    {
        Detail ??= BdoData.NewSet();
        Detail.Insert(item);

        if (item != null)
        {
            item.Parent = this;
        }

        return item;
    }

    /// <summary>
    /// Gets or sets the token kind of this script word (Function, Variable, Literal, etc.).
    /// </summary>
    public ScriptTokenKinds TokenKind { get; set; } = ScriptTokenKinds.None;

    /// <summary>
    /// Gets or sets the child script word in the execution chain.
    /// </summary>
    public IBdoScriptword Child { get; set; }

    /// <summary>
    /// Returns the unique key identifying this instance.
    /// </summary>
    /// <returns>The identifier of the script word.</returns>
    public override string Key() => Identifier;

    /// <summary>
    /// Navigates to the last script word of the current chain.
    /// </summary>
    /// <param name="levelMax">The maximum recursion depth to prevent stack overflow.</param>
    /// <returns>The final <see cref="IBdoScriptword"/> in the chain.</returns>
    public IBdoScriptword Last(int levelMax = 50)
    {
        if (levelMax <= 0) return null;
        return Child == null ? this : Child.Last(--levelMax);
    }

    /// <summary>
    /// Returns a string that represents the script chain from the root up to this script word.
    /// </summary>
    public override string ToString() => ToString(fromRoot: true, endWord: this);

    /// <summary>
    /// Formats the script word.
    /// </summary>
    /// <param name="fromRoot">If true, climbs to the root. Set to false for internal recursion.</param>
    public string ToString(bool fromRoot) => ToString(fromRoot, endWord: null);

    private string ToString(bool fromRoot, IBdoScriptword endWord, HashSet<IBdoScriptword> visited = null)
    {
        visited ??= new HashSet<IBdoScriptword>(ReferenceEqualityComparer.Instance);

        if (fromRoot && Parent is BdoScriptword rootCandidate && !visited.Contains(Parent))
        {
            return rootCandidate.ToString(true, endWord, visited);
        }

        if (!visited.Add(this))
        {
            return string.Empty;
        }

        string script;

        bool isFluentChild = Parent is BdoScriptword pWord && pWord.Child == this;
        string prefix = !isFluentChild ? BdoScriptHelper.Symbol_Fun : string.Empty;

        switch (TokenKind)
        {
            case ScriptTokenKinds.Function:
                var args = Detail == null ? "" : string.Join(", ", Detail.Select(p =>
                {
                    if (p is BdoScriptword sw) return sw.ToString(fromRoot: true, endWord: sw);
                    var val = p?.GetData()?.ToString() ?? string.Empty;
                    return $"'{val.Replace("'", "''")}'";
                }));

                script = $"{prefix}{Name}({args})";
                break;

            case ScriptTokenKinds.Variable:
                script = $"{prefix}('{Name?.Replace("'", "''")}')";
                break;

            case ScriptTokenKinds.Text:
                script = $"'{Name?.Replace("'", "''")}'";
                break;

            case ScriptTokenKinds.None:
                return string.Empty;

            default:
                script = Name ?? string.Empty;
                break;
        }

        if (this != endWord && Child is BdoScriptword childWord)
        {
            script += "." + childWord.ToString(fromRoot: false, endWord: endWord, visited: visited);
        }

        return script;
    }
    #endregion

    // --------------------------------------------------
    // CLONING
    // --------------------------------------------------

    #region Accessors

    /// <summary>
    /// Creates a shallow copy of the current script word.
    /// </summary>
    /// <returns>A cloned instance of the script word.</returns>
    public override object Clone()
    {
        return MemberwiseClone();
    }

    #endregion

    // --------------------------------------------------
    // DISPOSABLE
    // --------------------------------------------------

    #region IDisposable Implementation

    private bool _isDisposed = false;

    /// <summary>
    /// Disposes the current instance, ensuring no circular references remain.
    /// </summary>
    /// <param name="isDisposing">Indicates whether the instance is being disposed.</param>
    protected override void Dispose(bool isDisposing)
    {
        if (_isDisposed) return;
        _isDisposed = true;
        base.Dispose(isDisposing);
    }

    #endregion
}