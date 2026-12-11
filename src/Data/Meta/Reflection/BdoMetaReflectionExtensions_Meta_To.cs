using BindOpen.Data.Helpers;
using BindOpen.Scoping;
using BindOpen.Scoping.Fluent;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BindOpen.Data.Meta.Reflection;

/// <summary>
/// Provides reflection-based extension methods for converting CLR objects and tuples into metadata.
/// </summary>
public static partial class BdoMetaReflectionExtension
{
    // Metadata

    /// <summary>
    /// Creates a meta data of the specified object.
    /// </summary>
    /// <param name="obj">The object to consider.</param>
    /// <param name="scope">The scope of this instance.</param>
    /// <param name="type">The type of the meta data to create.</param>
    /// <param name="name">The name to consider.</param>
    /// <param name="onlyMetaAttributes">Specifies whether to consider only the meta attributes.</param>
    /// <param name="includeNullValues">Specifies whether to include null values.</param>
    /// <returns>Returns a meta data of the specified object.</returns>
    public static IBdoMetaData ToMeta(
        this object obj,
        IBdoScope scope,
        Type type,
        string name = null,
        bool onlyMetaAttributes = false,
        bool includeNullValues = true)
    {
        if (obj == null && !includeNullValues) return null;

        IBdoMetaData meta;
        if (type != null && typeof(IBdoMetaData).IsAssignableFrom(type) && obj != null)
        {
            meta = obj as IBdoMetaData;
            if (meta != null && name != null)
            {
                meta.Name = name;
            }
        }
        else
        {
            meta = BdoData.NewMeta(name, type, obj);
        }

        meta?
            .WithScope(scope)
            .UpdateTree(onlyMetaAttributes, includeNullValues);

        return meta;
    }

    /// <summary>
    /// Creates a meta data of the specified object.
    /// </summary>
    /// <param name="obj">The object to consider.</param>
    /// <param name="type">The type of the meta data to create.</param>
    /// <param name="name">The name to consider.</param>
    /// <param name="onlyMetaAttributes">Specifies whether to consider only the meta attributes.</param>
    /// <param name="includeNullValues">Specifies whether to include null values.</param>
    /// <returns>Returns a meta data of the specified object.</returns>
    public static IBdoMetaData ToMeta(
        this object obj,
        Type type,
        string name = null,
        bool onlyMetaAttributes = false,
        bool includeNullValues = true)
        => obj.ToMeta(null, type, name, onlyMetaAttributes, includeNullValues);

    /// <summary>
    /// Creates a meta data of the specified object.
    /// </summary>
    /// <param name="obj">The object to consider.</param>
    /// <param name="scope">The scope of this instance.</param>
    /// <param name="name">The name to consider.</param>
    /// <param name="onlyMetaAttributes">Specifies whether to consider only the meta attributes.</param>
    /// <param name="includeNullValues">Specifies whether to include null values.</param>
    /// <returns>Returns a meta data of the specified object.</returns>
    public static IBdoMetaData ToMeta(
        this object obj,
        IBdoScope scope,
        string name = null,
        bool onlyMetaAttributes = false,
        bool includeNullValues = true)
        => obj.ToMeta(scope, null, name, onlyMetaAttributes, includeNullValues);

    /// <summary>
    /// Creates a meta data of the specified object.
    /// </summary>
    /// <param name="obj">The object to consider.</param>
    /// <param name="name">The name to consider.</param>
    /// <param name="onlyMetaAttributes">Specifies whether to consider only the meta attributes.</param>
    /// <param name="includeNullValues">Specifies whether to include null values.</param>
    /// <returns>Returns a meta data of the specified object.</returns>
    public static IBdoMetaData ToMeta(
        this object obj,
        string name = null,
        bool onlyMetaAttributes = false,
        bool includeNullValues = true)
        => obj.ToMeta(null as IBdoScope, name, onlyMetaAttributes, includeNullValues);

    /// <summary>
    /// Creates a meta data of the specified object.
    /// </summary>
    /// <param name="obj">The object to consider.</param>
    /// <param name="scope">The scope of this instance.</param>
    /// <param name="name">The name to consider.</param>
    /// <param name="onlyMetaAttributes">Specifies whether to consider only the meta attributes.</param>
    /// <param name="includeNullValues">Specifies whether to include null values.</param>
    /// <typeparam name="T">The expected type of the meta data.</typeparam>
    /// <returns>Returns a meta data of the specified object.</returns>
    public static T ToMeta<T>(
        this object obj,
        IBdoScope scope,
        string name = null,
        bool onlyMetaAttributes = false,
        bool includeNullValues = true)
        where T : IBdoMetaData
        => obj.ToMeta(scope, null, name, onlyMetaAttributes, includeNullValues).As<T>();

    /// <summary>
    /// Creates a meta data of the specified object.
    /// </summary>
    /// <param name="obj">The object to consider.</param>
    /// <param name="name">The name to consider.</param>
    /// <param name="onlyMetaAttributes">Specifies whether to consider only the meta attributes.</param>
    /// <param name="includeNullValues">Specifies whether to include null values.</param>
    /// <typeparam name="T">The expected type of the meta data.</typeparam>
    /// <returns>Returns a meta data of the specified object.</returns>
    public static T ToMeta<T>(
        this object obj,
        string name = null,
        bool onlyMetaAttributes = false,
        bool includeNullValues = true)
        where T : IBdoMetaData
        => obj.ToMeta(null, null, name, onlyMetaAttributes, includeNullValues).As<T>();

    public static IBdoMetaData ConvertToMeta(object item)
    {
        // 1. Déjà un MetaData : on retourne tel quel
        if (item is IBdoMetaData existingMeta) return existingMeta;

        // 2. Gestion via ITuple (couvre (name, value) et (name, val1, val2...))
        if (item is ITuple tuple && tuple.Length >= 2 && tuple[0] is string name)
        {
            // --- Analyse du préfixe et du mode ---
            // On ne déclenche le mode spécial que s'il y a un caractère après le préfixe
            char prefix = (name.Length > 1 && (name[0] == '$' || name[0] == '#' || name[0] == '@'))
                          ? name[0] : '\0';

            // Gestion de l'échappement (ex: "$$name" -> nom réel "$name")
            if (name.Length > 1 && name[0] == name[1] && prefix != '\0')
            {
                prefix = '\0';
                name = name[1..];
            }

            string cleanName = (prefix != '\0') ? name[1..] : name;
            object value = tuple[1];

            // --- Création selon le mode identifié ---
            switch (prefix)
            {
                case '$': // Mode NODE (Set)
                    var node = BdoData.NewSet(cleanName);
                    if (tuple.Length > 2)
                    {
                        for (int i = 1; i < tuple.Length; i++)
                            node.AddItems(ConvertToMeta(tuple[i]));
                    }
                    else if (IsTupleEnumerable(value, out var tupleItems))
                    {
                        node.AddItems(tupleItems.Select(ConvertToMeta).ToArray());
                    }
                    else
                    {
                        node.AddItems(value);
                    }
                    return node;

                case '#': // Mode OBJECT
                    return BdoData.NewObject(cleanName).WithData(value);

                default: // Mode SCALAR (ou Set automatique si énumérable de tuples)
                    if (IsTupleEnumerable(value, out var items))
                    {
                        return BdoData.NewSet(cleanName).AddItems(items.Select(ConvertToMeta).ToArray());
                    }
                    return BdoData.NewScalar(cleanName, value);
            }
        }

        return null;
    }

    private static bool IsTupleEnumerable(object value, out IEnumerable<object> items)
    {
        items = null;
        if (value == null || value is string) return false;

        if (value is IEnumerable enumerable)
        {
            var list = enumerable.Cast<object>().ToList();
            if (list.Count > 0 && IsSingleTuple(list[0]))
            {
                items = list;
                return true;
            }
        }

        return false;
    }

    private static bool IsSingleTuple(object item)
    {
        return item is ITuple tuple && tuple.Length >= 2 && tuple[0] is string;
    }
}