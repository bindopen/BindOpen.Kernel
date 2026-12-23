using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using System;
using System.Collections.Generic;
using System.Text;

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
    /// Adds the specified item to the script word's argument detail without altering its parent chain.
    /// </summary>
    /// <param name="item">The item to add.</param>
    /// <returns>Returns the item that has been added.</returns>
    public IBdoMetaData Insert(IBdoMetaData item)
    {
        Detail ??= BdoData.NewSet();
        Detail.Insert(item);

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
        IBdoScriptword current = this;
        while (current.Child != null && levelMax-- > 0)
        {
            current = current.Child;
        }
        return levelMax < 0 ? null : current;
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

    private string ToString(bool fromRoot, IBdoScriptword endWord)
    {
        var sb = new StringBuilder(64);
        AppendTo(sb, fromRoot, endWord, visited: null);
        return sb.ToString();
    }

    private void AppendTo(
        StringBuilder sb,
        bool fromRoot,
        IBdoScriptword endWord,
        HashSet<IBdoScriptword> visited)
    {
        BdoScriptword start = this;

        if (fromRoot && start.Parent is BdoScriptword)
        {
            int steps = 0;
            while (start.Parent is BdoScriptword parentWord)
            {
                if (++steps > 32)
                {
                    visited ??= new HashSet<IBdoScriptword>(ReferenceEqualityComparer.Instance);
                    if (!visited.Add(start)) break;
                }
                start = parentWord;
            }
        }

        BdoScriptword current = start;
        int depth = 0;

        while (current != null && current.TokenKind != ScriptTokenKinds.None)
        {
            if (++depth > 32)
            {
                visited ??= new HashSet<IBdoScriptword>(ReferenceEqualityComparer.Instance);
                if (!visited.Add(current)) break;
            }

            bool isFluentChild = current.Parent is BdoScriptword pWord && ReferenceEquals(pWord.Child, current);
            if (depth > 1)
            {
                sb.Append('.');
            }

            if (!isFluentChild)
            {
                sb.Append(BdoScriptHelper.Symbol_Fun);
            }

            switch (current.TokenKind)
            {
                case ScriptTokenKinds.Function:
                    sb.Append(current.Name);
                    sb.Append('(');
                    if (current.Detail != null && current.Detail.Count > 0)
                    {
                        bool firstArg = true;
                        foreach (var p in current.Detail)
                        {
                            if (!firstArg) sb.Append(", ");
                            firstArg = false;

                            if (p is BdoScriptword sw)
                            {
                                sw.AppendTo(sb, fromRoot: true, endWord: sw, visited: null);
                            }
                            else
                            {
                                var val = p?.GetData();
                                switch (val)
                                {
                                    case null:
                                        sb.Append("null");
                                        break;
                                    case bool b:
                                        sb.Append(b ? "true" : "false");
                                        break;
                                    case IFormattable formattable and not DateTime and not DateTimeOffset and not Guid:
                                        sb.Append(formattable.ToString(null, System.Globalization.CultureInfo.InvariantCulture));
                                        break;
                                    default:
                                        sb.Append('\'');
                                        AppendEscapedQuotes(sb, val.ToString());
                                        sb.Append('\'');
                                        break;
                                }
                            }
                        }
                    }
                    sb.Append(')');
                    break;

                case ScriptTokenKinds.Variable:
                    sb.Append("('");
                    AppendEscapedQuotes(sb, current.Name);
                    sb.Append("')");
                    break;

                case ScriptTokenKinds.Text:
                    sb.Append('\'');
                    AppendEscapedQuotes(sb, current.Name);
                    sb.Append('\'');
                    break;

                default:
                    if (current.Name != null) sb.Append(current.Name);
                    break;
            }

            if (ReferenceEquals(current, endWord))
                break;

            current = current.Child as BdoScriptword;
        }
    }

    private static void AppendEscapedQuotes(StringBuilder sb, string value)
    {
        if (string.IsNullOrEmpty(value)) return;

        int start = 0;
        int quoteIndex;
        while ((quoteIndex = value.IndexOf('\'', start)) >= 0)
        {
            sb.Append(value, start, quoteIndex - start);
            sb.Append("''");
            start = quoteIndex + 1;
        }

        sb.Append(value, start, value.Length - start);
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