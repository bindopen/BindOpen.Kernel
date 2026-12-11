using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Scoping.Script;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Fluent;

/// <summary>
/// This interface defines an described data item.
/// </summary>
public static class CommonsFluentExtensions
{
    /// <summary>
    /// Adds a description entry to the described object.
    /// </summary>
    /// <typeparam name="T">The type of the described object.</typeparam>
    /// <param name="obj">The described object.</param>
    /// <param name="item">The description entry to add.</param>
    /// <returns>Returns the object with the description entry added.</returns>
    public static T AddDescription<T>(
        this T obj,
        KeyValuePair<string, string> item)
        where T : IBdoDescribed
    {
        if (obj != null)
        {
            obj.Description ??= BdoData.NewDictionary<string>();
            obj.Description.Add(item);
        }

        return obj;
    }

    /// <summary>
    /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
    /// </summary>
    /// <param name="obj">The described object.</param>
    /// <param name="st">The description text to set.</param>
    public static T WithDescription<T>(
        this T obj,
        string st)
        where T : IBdoDescribed
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Description = BdoData.NewDictionary<string>(st);

        return obj;
    }

    /// <summary>
    /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
    /// </summary>
    /// <param name="obj">The described object.</param>
    /// <param name="pairs">The description entries to set.</param>
    public static T WithDescription<T>(
        this T obj,
        params KeyValuePair<string, string>[] pairs)
        where T : IBdoDescribed
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Description = BdoData.NewDictionary<string>(pairs);

        return obj;
    }

    /// <summary>
    /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
    /// </summary>
    /// <param name="obj">The described object.</param>
    /// <param name="pairs">The description entries to set.</param>
    public static T WithDescription<T>(
        this T obj,
        params (string Key, string Value)[] pairs)
        where T : IBdoDescribed
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Description = BdoData.NewDictionary<string>(pairs);

        return obj;
    }

    /// <summary>
    /// Adds a title entry to the titled object.
    /// </summary>
    /// <typeparam name="T">The type of the titled object.</typeparam>
    /// <param name="obj">The titled object.</param>
    /// <param name="item">The title entry to add.</param>
    /// <returns>Returns the object with the title entry added.</returns>
    public static T AddTitle<T>(
        this T obj,
        KeyValuePair<string, string> item)
        where T : IBdoTitled
    {
        if (obj != null)
        {
            obj.Title ??= BdoData.NewDictionary<string>();
            obj.Title.Add(item);
        }

        return obj;
    }

    /// <summary>
    /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
    /// </summary>
    /// <param name="obj">The titled object.</param>
    /// <param name="st">The title text to set.</param>
    public static T WithTitle<T>(
        this T obj,
        string st)
        where T : IBdoTitled
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Title = BdoData.NewDictionary(st);

        return obj;
    }

    /// <summary>
    /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
    /// </summary>
    /// <param name="obj">The titled object.</param>
    /// <param name="pairs">The title entries to set.</param>
    public static T WithTitle<T>(
        this T obj,
        params KeyValuePair<string, string>[] pairs)
        where T : IBdoTitled
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Title = BdoData.NewDictionary(pairs);

        return obj;
    }

    /// <summary>
    /// Instantiates a new instance of the DictionaryDataItem class specifying the values.
    /// </summary>
    /// <param name="obj">The titled object.</param>
    /// <param name="pairs">The title entries to set.</param>
    public static T WithTitle<T>(
        this T obj,
        params (string Key, string Value)[] pairs)
        where T : IBdoTitled
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Title = BdoData.NewDictionary(pairs);

        return obj;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="detail"></param>
    public static T WithDetail<T>(
        this T obj,
        IBdoMetaSet detail)
        where T : IBdoDetailed
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Detail = detail;
        return obj;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="obj">The detailed object.</param>
    /// <param name="metas">The meta data items to add.</param>
    public static T WithDetailData<T>(
        this T obj,
        params IBdoMetaData[] metas)
        where T : IBdoDetailed
    {
        if (obj != null)
        {
            obj.GetOrNewDetail().Clear();
            obj.Detail.AddItems(metas);
        }
        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance.
    /// </summary>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="pairs">The value to add.</param>
    public static T WithDetail<T>(
        this T obj,
        params KeyValuePair<string, object>[] pairs)
        where T : IBdoDetailed
    {
        obj?.WithDetailData(pairs?.Select(q => BdoData.NewMeta(q.Key, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="obj">The detailed object.</param>
    /// <param name="pairs">The key/value pairs to add.</param>
    /// <returns>The detailed object.</returns>
    public static T WithDetail<T>(
        this T obj,
        params (string Name, object Value)[] pairs)
        where T : IBdoDetailed
    {
        obj?.WithDetailData(pairs?.Select(q => BdoData.NewMeta(q.Name, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="obj">The detailed object.</param>
    /// <param name="pairs">The name/value-type/value triples to add.</param>
    /// <returns>The detailed object.</returns>
    public static T WithDetail<T>(
        this T obj,
        params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : IBdoDetailed
    {
        obj?.WithDetailData(pairs?.Select(q => BdoData.NewMeta(q.Name, q.ValueType, q.Value)).ToArray());

        return obj;
    }

    // Flag

    /// <summary>
    /// 
    /// </summary>
    /// <param name="schema">The detailed object.</param>
    /// <param name="flagName">The flag name to set.</param>
    /// <param name="isFlag">The flag value to set.</param>
    /// <returns>The detailed object.</returns>
    public static T SetFlagValue<T>(
        this T schema,
        string flagName,
        bool isFlag = true)
        where T : IBdoDetailed
    {
        schema?.GetOrNewDetail().AddItems(flagName, isFlag);

        return schema;
    }

    /// <summary>
    /// Assigns the given children to the parent object.
    /// </summary>
    /// <typeparam name="TParent">The type of the parent.</typeparam>
    /// <typeparam name="TChild">The type of the referenced children.</typeparam>
    /// <param name="parent">The parent object.</param>
    /// <param name="children">The children to assign.</param>
    /// <returns>Returns the parent with the children assigned.</returns>
    public static TParent WithChildren<TParent, TChild>(
        this TParent parent,
        params TChild[] children)
        where TParent : IParent<TChild>
        where TChild : IReferenced
    {
        if (parent != null)
        {
            if (children == null)
            {
                parent._Children = null;
            }
            else
            {
                parent._Children = BdoData.NewItemSet(children?.Length > 0 ? children : null);
            }
        }

        return parent;
    }

    /// <summary>
    /// Adds the given children to the parent object.
    /// </summary>
    /// <typeparam name="TParent">The type of the parent.</typeparam>
    /// <typeparam name="TChild">The type of the referenced children.</typeparam>
    /// <param name="parent">The parent object.</param>
    /// <param name="children">The children to add.</param>
    /// <returns>Returns the parent with the children added.</returns>
    public static TParent AddChildren<TParent, TChild>(
        this TParent parent,
        params TChild[] children)
        where TParent : IParent<TChild>
        where TChild : IReferenced
    {
        if (parent != null)
        {
            parent._Children ??= BdoData.NewItemSet<TChild>();
            foreach (var child in children)
            {
                parent._Children.Insert(child);
            }
        }

        return parent;
    }

    /// <summary>
    /// 
    /// </summary>
    public static T WithReference<T>(
        this T meta,
        IBdoExpression exp)
        where T : IBdoReferenced
    {
        return meta.WithReference(BdoData.NewRef(exp));
    }

    /// <summary>
    /// 
    /// </summary>
    public static T WithReference<T>(
        this T meta,
        IBdoScriptword word)
        where T : IBdoReferenced
    {
        return meta.WithReference(BdoData.NewRef(word));
    }

    /// <summary>
    /// 
    /// </summary>
    public static T WithReference<T>(
        this T meta,
        string identifier)
        where T : IBdoReferenced
    {
        return meta.WithReference(BdoData.NewRef(identifier));
    }

    /// <summary>
    /// 
    /// </summary>
    public static T WithReference<T>(
        this T meta,
        IBdoMetaData target)
        where T : IBdoReferenced
    {
        return meta.WithReference(BdoData.NewRef(target));
    }
}
