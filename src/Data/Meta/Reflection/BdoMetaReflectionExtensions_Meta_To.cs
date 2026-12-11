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
/// This class represents a meta data.
/// </summary>
public static partial class BdoMetaReflectionExtension
{
    // Metadata

    /// <summary>
    /// Creates a meta data of the specified object.
    /// </summary>
    /// <param name="onlyMetaAttributes">The onlyMetaAttributes parameter.</param>
    /// <param name="includeNullValues">The includeNullValues parameter.</param>
    /// <param name="type">The type parameter.</param>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="scope">The scope of this instance.</param>
    /// <param name="name">The name to consider.</param>
    /// <param name="items">The items to consider.</param>
    public static IBdoMetaData ToMeta(
        this object obj,
        IBdoScope scope,
        Type type,
        string name = null,
        bool onlyMetaAttributes = false,
        bool includeNullValues = true)
    {
        IBdoMetaData meta;

        if (obj == null && !includeNullValues) return null;

        if (type != null && typeof(IBdoMetaData).IsAssignableFrom(type) == true && obj != null)
        {
            meta = obj as IBdoMetaData;

            meta?.Name = name;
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
    /// <param name="onlyMetaAttributes">The onlyMetaAttributes parameter.</param>
    /// <param name="scope">The scope of this instance.</param>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="includeNullValues">The includeNullValues parameter.</param>
    /// <param name="name">The name to consider.</param>
    /// <param name="items">The items to consider.</param>
    public static IBdoMetaData ToMeta(
        this object obj,
        IBdoScope scope,
        string name = null,
        bool onlyMetaAttributes = false,
        bool includeNullValues = true)
    {
        return obj.ToMeta(scope, null, name, onlyMetaAttributes, includeNullValues);
    }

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
    /// <param name="onlyMetaAttributes">The onlyMetaAttributes parameter.</param>
    /// <param name="includeNullValues">The includeNullValues parameter.</param>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="scope">The scope of this instance.</param>
    /// <param name="name">The name to consider.</param>
    /// <param name="items">The items to consider.</param>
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
                case '$': // Mode NODE
                    var node = BdoData.NewSet(cleanName);
                    // Si le tuple a plus de 2 éléments, on traite le reste comme des enfants
                    if (tuple.Length > 2)
                    {
                        for (int i = 1; i < tuple.Length; i++)
                            node.AddItems(ConvertToMeta(tuple[i]));
                    }
                    else if (IsTupleEnumerable(value))
                    {
                        node.AddItems((value as IEnumerable<object>).Select(ConvertToMeta).ToArray());
                    }
                    else
                    {
                        node.AddItems(value);
                    }
                    return node;

                //case '@': // Mode REFERENCE
                //    return BdoData.NewReference(value?.ToString()).WithId(cleanName);

                case '#': // Mode OBJECT
                    return BdoData.NewObject(cleanName).WithData(value);

                default: // Mode SCALAR (ou nom spécial comme "#")
                         // Si la valeur est un tableau de tuples sans préfixe $, 
                         // on peut soit créer un Node auto, soit rester sur un Scalar Multi-Value.
                         // Ici, on suit ta logique : Enumerable de tuples = Node.
                    if (IsTupleEnumerable(value))
                    {
                        return BdoData.NewSet(cleanName).WithData(value as object[]);
                    }
                    return BdoData.NewScalar(cleanName, value);
            }
        }

        return null;
    }

    private static bool IsTupleEnumerable(object value)
    {
        if (value == null) return false;

        // Gestion des listes génériques et tableaux
        if (value is IEnumerable<object> enumerable)
        {
            var first = enumerable.FirstOrDefault();
            return first != null && IsSingleTuple(first);
        }

        var type = value.GetType();
        if (type.IsGenericType && typeof(IEnumerable).IsAssignableFrom(type))
        {
            var itemType = type.GetGenericArguments().FirstOrDefault();
            if (itemType != null)
            {
                return itemType.Name.StartsWith("ValueTuple`2") || itemType.Name.StartsWith("Tuple`2");
            }
        }

        return false;
    }

    private static bool IsSingleTuple(object item)
    {
        // On utilise ITuple pour être universel (ValueTuple et Tuple)
        return item is ITuple tuple && tuple.Length >= 2 && tuple[0] is string;
    }


}
