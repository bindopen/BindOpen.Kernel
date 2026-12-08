namespace BindOpen.Data.Helpers;

/// <summary>
/// Defines string constants used across BindOpen helpers and serialization.
/// </summary>
public static partial class StringHelper
{
    /// <summary>
    /// The unique separator token.
    /// </summary>
    public const string __UniqueToken = "|*|";

    /// <summary>
    /// The wildcard pattern placeholder.
    /// </summary>
    public const string __PatternStar = "{{*}}";

    /// <summary>
    /// The sentinel string returned when an instance or value is not found.
    /// </summary>
    public const string __NoneString = "<!--NONE-->";

    /// <summary>
    /// The default DateTime format used for serialization.
    /// Uses the round-trip "o" format (ISO 8601) to ensure an invariant, lossless representation.
    /// </summary>
    public const string __DateTimeFormat = "o";

    /// <summary>
    /// The short DateTime format (ISO 8601 date-only).
    /// </summary>
    public const string __DateTimeFormatShort = "yyyy-MM-dd";

    /// <summary>
    /// The default invariant TimeSpan format ("c").
    /// </summary>
    public const string __TimeFormat = "c";

    /// <summary>
    /// The wildcard string representing all items.
    /// </summary>
    public const string __Star = "*";
}