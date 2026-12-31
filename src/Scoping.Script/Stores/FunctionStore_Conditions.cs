using BindOpen.Data.Meta;
using BindOpen.Scoping.Functions;
using System;
using System.Globalization;
using System.Linq;

namespace BindOpen.Scoping.Script.Stores;

/// <summary>
/// Provides a collection of standard logical and comparison script functions.
/// </summary>
/// <remarks>
/// These methods are registered in the BindOpen scope to enable boolean logic 
/// and data validation within script expressions.
/// </remarks>
public static partial class FunctionStore
{
    /// <summary>
    /// Returns true if all provided conditions are true.
    /// </summary>
    [BdoFunction(Name = "and")]
    public static bool And(
        [BdoParameter(Title = "Conditions")] params bool[] objs)
        => objs != null && objs.All(q => q);

    /// <summary>
    /// Returns true if at least one provided condition is true.
    /// </summary>
    [BdoFunction(Name = "or")]
    public static bool Or(
        [BdoParameter(Title = "Conditions")] params bool[] objs)
        => objs != null && objs.Any(q => q);

    /// <summary>
    /// Returns true if an odd number of provided conditions are true (exclusive OR).
    /// </summary>
    [BdoFunction(Name = "xor")]
    public static bool Xor(
        [BdoParameter(Title = "Conditions")] params bool[] objs)
        => objs != null && objs.Count(q => q) % 2 == 1;

    /// <summary>
    /// Inverts the specified boolean condition.
    /// </summary>
    [BdoFunction(Name = "not")]
    public static bool Not(
        [BdoParameter(Title = "Condition")] bool obj1)
        => !obj1;

    /// <summary>
    /// Determines whether two objects are equal.
    /// </summary>
    [BdoFunction(Name = "eq")]
    public static bool Eq(
        [BdoParameter(Title = "First object")] object obj1,
        [BdoParameter(Title = "Second object")] object obj2)
        => (obj1 == null && obj2 == null) || obj1?.Equals(obj2) == true;

    /// <summary>
    /// Determines whether two objects are not equal.
    /// </summary>
    [BdoFunction(Name = "ne")]
    public static bool Ne(
        [BdoParameter(Title = "First object")] object obj1,
        [BdoParameter(Title = "Second object")] object obj2)
        => (obj1 == null && obj2 != null) || (obj1 != null && !obj1.Equals(obj2));

    /// <summary>
    /// Determines whether the first object is strictly greater than the second.
    /// </summary>
    [BdoFunction(Name = "gt")]
    public static bool Gt(
        [BdoParameter(Title = "First object")] object obj1,
        [BdoParameter(Title = "Second object")] object obj2)
        => Compare(obj1, obj2) > 0;

    /// <summary>
    /// Determines whether the first object is greater than or equal to the second.
    /// </summary>
    [BdoFunction(Name = "gte")]
    public static bool Gte(
        [BdoParameter(Title = "First object")] object obj1,
        [BdoParameter(Title = "Second object")] object obj2)
        => Compare(obj1, obj2) >= 0;

    /// <summary>
    /// Determines whether the first object is strictly less than the second.
    /// </summary>
    [BdoFunction(Name = "lt")]
    public static bool Lt(
        [BdoParameter(Title = "First object")] object obj1,
        [BdoParameter(Title = "Second object")] object obj2)
        => Compare(obj1, obj2) < 0;

    /// <summary>
    /// Determines whether the first object is less than or equal to the second.
    /// </summary>
    [BdoFunction(Name = "lte")]
    public static bool Lte(
        [BdoParameter(Title = "First object")] object obj1,
        [BdoParameter(Title = "Second object")] object obj2)
        => Compare(obj1, obj2) <= 0;

    /// <summary>
    /// Checks if a value is a valid member of a specific enumeration type.
    /// </summary>
    /// <param name="fullyQualifiedName">The assembly-qualified name of the Enum type.</param>
    [BdoFunction(Name = "inEnum")]
    public static bool InEnum(
        [BdoParameter(Title = "First object")] object obj1,
        [BdoParameter(Title = "Type name")] string fullyQualifiedName)
    {
        if (obj1 == null || string.IsNullOrEmpty(fullyQualifiedName)) return false;

        Type type = Type.GetType(fullyQualifiedName);
        if (type != null && type.IsEnum)
        {
            return Enum.GetNames(type).Contains(obj1.ToString());
        }

        return false;
    }

    private static int Compare(object obj1, object obj2)
    {
        if (obj1 == null && obj2 == null) return 0;
        if (obj1 == null) return -1;
        if (obj2 == null) return 1;

        if (obj1 is IComparable c1 && obj2.GetType() == obj1.GetType())
            return c1.CompareTo(obj2);

        if (double.TryParse(Convert.ToString(obj1, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out var d1) &&
            double.TryParse(Convert.ToString(obj2, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out var d2))
            return d1.CompareTo(d2);

        return string.Compare(obj1.ToString(), obj2.ToString(), StringComparison.Ordinal);
    }
}