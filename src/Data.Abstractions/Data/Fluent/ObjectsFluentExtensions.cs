using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Fluent;

/// <summary>
/// This class provides extension methods for the IBdoDictionary interface.
/// It facilitates the fluent configuration of dictionaries such as Titles or Descriptions.
/// </summary>
public static class ObjectsFluentExtensions
{
    // Add -----------------------------

    /// <summary>
    /// Populates the dictionary with the specified key-value pairs.
    /// </summary>
    /// <typeparam name="T">The dictionary type.</typeparam>
    /// <typeparam name="TItem">The item type.</typeparam>
    /// <param name="dico">The dictionary to populate.</param>
    /// <param name="pairs">The key-value pairs to add.</param>
    /// <returns>Returns the dictionary instance for fluent chaining.</returns>
    public static T With<T, TItem>(
        this T dico,
        params KeyValuePair<string, TItem>[] pairs)
        where T : IBdoDictionary<TItem>
    {
        if (dico != null && pairs != null)
        {
            foreach (var pair in pairs)
            {
                dico.Add(pair.Key, pair.Value);
            }
        }

        return dico;
    }

    /// <summary>
    /// Adds an item to the dictionary using the default wildcard key.
    /// </summary>
    /// <typeparam name="T">The dictionary type.</typeparam>
    /// <typeparam name="TItem">The item type.</typeparam>
    /// <param name="dico">The dictionary to populate.</param>
    /// <param name="item">The item to add.</param>
    /// <returns>Returns the dictionary instance for fluent chaining.</returns>
    public static T With<T, TItem>(
        this T dico,
        TItem item)
        where T : IBdoDictionary<TItem>
    {
        dico?.Add(StringHelper.__Star, item);

        return dico;
    }

    /// <summary>
    /// Adds an item to the dictionary with the specified key.
    /// </summary>
    /// <typeparam name="T">The dictionary type.</typeparam>
    /// <typeparam name="TItem">The item type.</typeparam>
    /// <param name="dico">The dictionary to populate.</param>
    /// <param name="key">The key to associate with the item.</param>
    /// <param name="item">The item to add.</param>
    /// <returns>Returns the dictionary instance for fluent chaining.</returns>
    public static T With<T, TItem>(
        this T dico,
        string key,
        TItem item)
        where T : IBdoDictionary<TItem>
    {
        dico?.Add(key, item);

        return dico;
    }

    /// <summary>
    /// Sets the text and optionally the kind of the specified expression.
    /// </summary>
    /// <typeparam name="T">The expression type.</typeparam>
    /// <param name="exp">The expression to configure.</param>
    /// <param name="text">The text to set.</param>
    /// <param name="kind">The kind of the expression.</param>
    /// <returns>Returns the expression instance for fluent chaining.</returns>
    public static T WithText<T>(
        this T exp,
        string text,
        BdoExpressionKind kind = BdoExpressionKind.Any)
        where T : IBdoExpression
    {
        ArgumentNullException.ThrowIfNull(exp);
        exp.Text = text;
        if (kind != BdoExpressionKind.Any)
        {
            exp.ExpressionKind = kind;
        }
        return exp;
    }

    /// <summary>
    /// Sets the kind of the specified expression to Script.
    /// </summary>
    /// <typeparam name="T">The expression type.</typeparam>
    /// <param name="exp">The expression to configure.</param>
    /// <returns>Returns the expression instance for fluent chaining.</returns>
    public static T AsScript<T>(
        this T exp)
        where T : IBdoExpression
    {
        ArgumentNullException.ThrowIfNull(exp);
        exp.ExpressionKind = BdoExpressionKind.Script;

        return exp;
    }

    /// <summary>
    /// Sets the kind of the specified expression to Literal.
    /// </summary>
    /// <typeparam name="T">The expression type.</typeparam>
    /// <param name="exp">The expression to configure.</param>
    /// <returns>Returns the expression instance for fluent chaining.</returns>
    public static T AsLiteral<T>(
        this T exp)
        where T : IBdoExpression
    {
        ArgumentNullException.ThrowIfNull(exp);
        exp.ExpressionKind = BdoExpressionKind.Literal;

        return exp;
    }

    /// <summary>
    /// Sets the kind of the specified expression to Auto.
    /// </summary>
    /// <typeparam name="T">The expression type.</typeparam>
    /// <param name="exp">The expression to configure.</param>
    /// <returns>Returns the expression instance for fluent chaining.</returns>
    public static T AsAuto<T>(
        this T exp)
        where T : IBdoExpression
    {
        ArgumentNullException.ThrowIfNull(exp);
        exp.ExpressionKind = BdoExpressionKind.Auto;

        return exp;
    }

    /// <summary>
    /// Merges the specified values with the additions and removals defined in the merger.
    /// </summary>
    /// <param name="values">The base list of values to process.</param>
    /// <param name="merger">The merger containing the delta (additions and removals).</param>
    /// <returns>Returns a new list representing the result of the merge operation.</returns>
    public static IList<string> Merge(
        this IList<string> values,
        IBdoMerger merger)
    {
        var all = new List<string>();

        if (values != null)
        {
            all.AddRange(values);

            // 1. Process Additions
            if (merger?.AddedValues != null)
            {
                all.AddRange(merger.AddedValues);
                // Ensure uniqueness after adding new values
                all = all.Distinct()?.ToList();
            }

            // 2. Process Removals
            if (merger?.RemovedValues != null)
            {
                all.RemoveAll(p => merger.RemovedValues.Contains(p));
            }
        }

        return all ?? [];
    }

    /// <summary>
    /// Sets the specified expression to this reference.
    /// </summary>
    /// <typeparam name="T">The reference type.</typeparam>
    /// <param name="reference">The reference to configure.</param>
    /// <param name="exp">The expression to assign.</param>
    /// <returns>Returns the reference instance for fluent chaining.</returns>
    public static T WithExpression<T>(
        this T reference,
        IBdoExpression exp)
        where T : IBdoReference
    {
        if (reference != null)
        {
            reference.Kind = BdoReferenceKind.Expression;
            reference.Expression = exp;
        }

        return reference;
    }

    /// <summary>
    /// Sets the specified metadata to this reference.
    /// </summary>
    /// <typeparam name="T">The reference type.</typeparam>
    /// <param name="reference">The reference to configure.</param>
    /// <param name="meta">The metadata to assign.</param>
    /// <returns>Returns the reference instance for fluent chaining.</returns>
    public static T WithMetaData<T>(
        this T reference,
        IBdoMetaData meta)
        where T : IBdoReference
    {
        if (reference != null)
        {
            reference.Kind = BdoReferenceKind.MetaData;
            reference.MetaData = meta;
        }

        return reference;
    }

    /// <summary>
    /// Sets the specified identifier to this reference.
    /// </summary>
    /// <typeparam name="T">The reference type.</typeparam>
    /// <param name="reference">The reference to configure.</param>
    /// <param name="identifier">The identifier to assign.</param>
    /// <returns>Returns the reference instance for fluent chaining.</returns>
    public static T WithIdentifier<T>(
        this T reference,
        string identifier)
        where T : IBdoReference
    {
        if (reference != null)
        {
            reference.Kind = BdoReferenceKind.Identifier;
            reference.Identifier = identifier;
        }

        return reference;
    }

    /// <summary>
    /// Populates the specified set with the provided items.
    /// </summary>
    /// <typeparam name="Q">The type of the set.</typeparam>
    /// <typeparam name="T">The type of the referenced items.</typeparam>
    /// <param name="set">The set to populate.</param>
    /// <param name="items">The items to add to the set.</param>
    /// <returns>Returns the set instance for fluent chaining.</returns>
    /// <remarks>The items should typically be named or uniquely identifiable depending on 
    /// the set's implementation of the Insert method.</remarks>
    public static Q AddItems<Q, T>(
        this Q set,
        params T[] items)
        where Q : IBdoSet<T>
        where T : IReferenced
    {
        if (set != null && items != null)
        {
            foreach (var item in items)
            {
                set.Insert(item);
            }
        }

        return set;
    }

    /// <summary>
    /// Adds a range of items from another set to the specified set.
    /// </summary>
    /// <typeparam name="Q">The type of the target set.</typeparam>
    /// <typeparam name="T">The type of the referenced items.</typeparam>
    /// <param name="set">The target set to populate.</param>
    /// <param name="list">The source set containing items to add.</param>
    /// <returns>Returns the target set instance for fluent chaining.</returns>
    public static Q AddRange<Q, T>(
        this Q set,
        IBdoSet<T> list)
        where Q : IBdoSet<T>
        where T : IReferenced
    {
        set?.AddItems(list?.Items?.ToArray());

        return set;
    }
}