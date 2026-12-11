using BindOpen.Data.Conditions;
using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using System;

namespace BindOpen.Data.Fluent;

/// <summary>
/// Provides fluent extension methods for configuring common data item properties.
/// </summary>
public static class CommonFluentExtensions
{
    /// <summary>
    /// Marks the activable object as active or inactive.
    /// </summary>
    /// <typeparam name="T">The type of the activable object.</typeparam>
    /// <param name="obj">The activable object.</param>
    /// <param name="active">Indicates whether the object is active. Defaults to true.</param>
    /// <returns>Returns the object with its active state set.</returns>
    public static T AsActive<T>(
        this T obj,
        bool active = true)
        where T : IActivable
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.IsActive = active;

        return obj;
    }

    /// <summary>
    /// Assigns the given unique name to the uniquely named object.
    /// </summary>
    /// <typeparam name="T">The type of the uniquely named object.</typeparam>
    /// <param name="obj">The uniquely named object.</param>
    /// <param name="name">The unique name to assign.</param>
    /// <returns>Returns the object with the unique name assigned.</returns>
    public static T WithUniqueName<T>(
        this T obj,
        string name)
        where T : IUniqueNamed
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.UniqueName = name;

        return obj;
    }

    /// <summary>
    /// Assigns the given condition to the conditional object.
    /// </summary>
    /// <typeparam name="T">The type of the conditional object.</typeparam>
    /// <param name="obj">The conditional object.</param>
    /// <param name="condition">The condition to assign.</param>
    /// <returns>Returns the object with the condition assigned.</returns>
    public static T WithCondition<T>(
        this T obj,
        IBdoCondition condition)
        where T : IBdoConditional
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Condition = condition;

        return obj;
    }

    /// <summary>
    /// Assigns the given configuration to the configurable object.
    /// </summary>
    /// <typeparam name="T">The type of the configurable object.</typeparam>
    /// <param name="obj">The configurable object.</param>
    /// <param name="config">The configuration to assign.</param>
    /// <returns>Returns the object with the configuration assigned.</returns>
    public static T WithConfig<T>(
        this T obj,
        IBdoConfiguration config)
        where T : IBdoConfigurable
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Config = config;

        return obj;
    }

    /// <summary>
    /// Assigns the given definition unique name to the definable object.
    /// </summary>
    /// <typeparam name="T">The type of the definable object.</typeparam>
    /// <param name="obj">The definable object.</param>
    /// <param name="definitionUniqueName">The unique name of the definition to assign.</param>
    /// <returns>Returns the object with the definition unique name assigned.</returns>
    public static T WithDefinition<T>(
        this T obj,
        string definitionUniqueName)
        where T : IBdoDefinable
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.DefinitionUniqueName = definitionUniqueName;
        return obj;
    }

    /// <summary>
    /// Assigns the given description dictionary to the described object.
    /// </summary>
    /// <typeparam name="T">The type of the described object.</typeparam>
    /// <param name="obj">The described object.</param>
    /// <param name="dictionary">The description dictionary to assign.</param>
    /// <returns>Returns the object with the description assigned.</returns>
    public static T WithDescription<T>(
        this T obj,
        IBdoDictionary<string> dictionary)
        where T : IBdoDescribed
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Description = dictionary;

        return obj;
    }

    /// <summary>
    /// Assigns the given reference to the referenced object.
    /// </summary>
    /// <typeparam name="T">The type of the referenced object.</typeparam>
    /// <param name="obj">The referenced object.</param>
    /// <param name="reference">The reference to assign.</param>
    /// <returns>Returns the object with the reference assigned.</returns>
    public static T WithReference<T>(
        this T obj,
        IBdoReference reference = null)
        where T : IBdoReferenced
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Reference = reference;

        return obj;
    }

    /// <summary>
    /// Determines whether the referenced object matches the given reference identifier.
    /// </summary>
    /// <typeparam name="T">The type of the referenced object.</typeparam>
    /// <param name="obj">The referenced object.</param>
    /// <param name="reference">The reference identifier to compare against.</param>
    /// <returns>Returns true if the object matches the given reference.</returns>
    public static bool OfReference<T>(
        this T obj,
        string reference)
        where T : IBdoReferenced
    {
        return
            obj != null &&
            (reference == obj.Reference?.Identifier
                    || reference == StringHelper.__Star
                    || reference.BdoKeyEquals(obj.Reference?.Identifier));
    }

    /// <summary>
    /// Assigns the given runtime type to the runtime typed object.
    /// </summary>
    /// <typeparam name="T">The type of the runtime typed object.</typeparam>
    /// <param name="obj">The runtime typed object.</param>
    /// <param name="runtimeType">The runtime type to assign.</param>
    /// <returns>Returns the object with the runtime type assigned.</returns>
    public static T WithRuntimeType<T>(
        this T obj,
        Type runtimeType)
        where T : IBdoRuntimeTyped
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.RuntimeType = runtimeType;

        return obj;
    }

    /// <summary>
    /// Assigns the given title dictionary to the titled object.
    /// </summary>
    /// <typeparam name="T">The type of the titled object.</typeparam>
    /// <param name="obj">The titled object.</param>
    /// <param name="dictionary">The title dictionary to assign.</param>
    /// <returns>Returns the object with the title assigned.</returns>
    public static T WithTitle<T>(
        this T obj,
        IBdoDictionary<string> dictionary)
        where T : IBdoTitled
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Title = dictionary;

        return obj;
    }

    /// <summary>
    /// Assigns the given used item identifiers to the using object.
    /// </summary>
    /// <typeparam name="T">The type of the using object.</typeparam>
    /// <param name="obj">The using object.</param>
    /// <param name="usedItemIds">The identifiers of the items in use.</param>
    /// <returns>Returns the object with the used item identifiers assigned.</returns>
    public static T Using<T>(
        this T obj,
        params string[] usedItemIds)
        where T : IBdoUsing
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.UsedItemIds = usedItemIds;
        return obj;
    }

    /// <summary>
    /// Sets the parent of the specified child and synchronizes the relationship if possible.
    /// </summary>
    /// <typeparam name="TChild">The type of the child item.</typeparam>
    /// <typeparam name="TParent">The type of the parent item.</typeparam>
    /// <param name="item">The child item.</param>
    /// <param name="parent">The parent item to assign.</param>
    /// <returns>Returns the child item with its parent set.</returns>
    public static TChild WithParent<TChild, TParent>(this TChild item, TParent parent)
        where TChild : IChild<TParent>
        where TParent : IReferenced
    {
        if (item != null)
        {
            item.Parent = parent;

            // Auto-registration: if the parent supports a single child, we update it
            if (parent is ISingleChildParent<TChild> singleChildParent)
            {
                singleChildParent.WithChild(item);
            }
        }

        return item;
    }

    /// <summary>
    /// Assigns the given creation date to the dated object.
    /// </summary>
    /// <typeparam name="T">The type of the dated object.</typeparam>
    /// <param name="obj">The dated object.</param>
    /// <param name="date">The creation date to assign.</param>
    /// <returns>Returns the object with the creation date assigned.</returns>
    public static T WithCreationDate<T>(
        this T obj,
        DateTime? date)
        where T : IDated
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.CreationDate = date;

        return obj;
    }

    /// <summary>
    /// Assigns the given last modification date to the dated object.
    /// </summary>
    /// <typeparam name="T">The type of the dated object.</typeparam>
    /// <param name="obj">The dated object.</param>
    /// <param name="date">The last modification date to assign.</param>
    /// <returns>Returns the object with the last modification date assigned.</returns>
    public static T WithLastModificationDate<T>(
        this T obj,
        DateTime? date)
        where T : IDated
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.LastModificationDate = date;

        return obj;
    }

    /// <summary>
    /// Marks the defaultable object as default or not.
    /// </summary>
    /// <typeparam name="T">The type of the defaultable object.</typeparam>
    /// <param name="source">The defaultable object.</param>
    /// <param name="isDefault">Indicates whether the object is default. Defaults to true.</param>
    /// <returns>Returns the object with its default state set.</returns>
    public static T AsDefault<T>(
        this T source,
        bool isDefault = true)
        where T : IDefaultable
    {
        ArgumentNullException.ThrowIfNull(source);
        source.IsDefault = isDefault;

        return source;
    }

    /// <summary>
    /// Assigns the given description text to the described object.
    /// </summary>
    /// <typeparam name="T">The type of the described object.</typeparam>
    /// <param name="obj">The described object.</param>
    /// <param name="text">The description text to assign.</param>
    /// <returns>Returns the object with the description text assigned.</returns>
    public static T WithDescription<T>(
        this T obj,
        string text)
        where T : IDescribed
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Description = text;

        return obj;
    }

    /// <summary>
    /// Assigns the given display name to the display named object.
    /// </summary>
    /// <typeparam name="T">The type of the display named object.</typeparam>
    /// <param name="obj">The display named object.</param>
    /// <param name="displayName">The display name to assign.</param>
    /// <returns>Returns the object with the display name assigned.</returns>
    public static T WithDisplayName<T>(
        this T obj,
        string displayName)
        where T : IDisplayNamed
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.DisplayName = displayName;

        return obj;
    }

    /// <summary>
    /// Assigns the given group identifier to the grouped object.
    /// </summary>
    /// <typeparam name="T">The type of the grouped object.</typeparam>
    /// <param name="obj">The grouped object.</param>
    /// <param name="groupId">The group identifier to assign.</param>
    /// <returns>Returns the object with the group identifier assigned.</returns>
    public static T WithGroupId<T>(
        this T obj,
        string groupId)
        where T : IGrouped
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.GroupId = groupId;

        return obj;
    }

    /// <summary>
    /// Determines whether the grouped object belongs to the given group.
    /// </summary>
    /// <typeparam name="T">The type of the grouped object.</typeparam>
    /// <param name="obj">The grouped object.</param>
    /// <param name="groupId">The group identifier to compare against.</param>
    /// <returns>Returns true if the object belongs to the given group.</returns>
    public static bool OfGroup<T>(
        this T obj,
        string groupId)
        where T : IGrouped
    {
        return
            obj != null &&
            (groupId == obj.GroupId
                || groupId == StringHelper.__Star
                || groupId.BdoKeyEquals(obj?.GroupId));
    }

    /// <summary>
    /// Assigns the given identifier to the identified object, or generates a new one if not specified.
    /// </summary>
    /// <typeparam name="T">The type of the identified object.</typeparam>
    /// <param name="obj">The identified object.</param>
    /// <param name="id">The identifier to assign. If null, a new identifier is generated.</param>
    /// <returns>Returns the object with the identifier assigned.</returns>
    public static T WithId<T>(
        this T obj,
        string id = null)
        where T : IIdentified
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Identifier = id ?? StringHelper.NewGuid();

        return obj;
    }

    /// <summary>
    /// Assigns the given index to the indexed object.
    /// </summary>
    /// <typeparam name="T">The type of the indexed object.</typeparam>
    /// <param name="obj">The indexed object.</param>
    /// <param name="index">The index to assign.</param>
    /// <returns>Returns the object with the index assigned.</returns>
    public static T WithIndex<T>(
        this T obj,
        int? index)
        where T : IIndexed
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Index = index;

        return obj;
    }

    /// <summary>
    /// Assigns the given title text to the titled object.
    /// </summary>
    /// <typeparam name="T">The type of the titled object.</typeparam>
    /// <param name="obj">The titled object.</param>
    /// <param name="text">The title text to assign.</param>
    /// <returns>Returns the object with the title assigned.</returns>
    public static T WithTitle<T>(
        this T obj,
        string text)
        where T : ITitled
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Title = text;

        return obj;
    }

    /// <summary>
    /// Assigns the given child to the single child parent.
    /// </summary>
    /// <typeparam name="Q">The type of the single child parent.</typeparam>
    /// <typeparam name="T">The type of the child item.</typeparam>
    /// <param name="item">The single child parent.</param>
    /// <param name="child">The child item to assign.</param>
    /// <returns>Returns the single child parent with its child assigned.</returns>
    public static Q WithChild<Q, T>(this Q item, T child)
        where Q : ISingleChildParent<T>
        where T : IReferenced
    {
        ArgumentNullException.ThrowIfNull(item);
        item.Child = child;

        return item;
    }

    /// <summary>
    /// Assigns the given name to the named object.
    /// </summary>
    /// <typeparam name="T">The type of the named object.</typeparam>
    /// <param name="obj">The named object.</param>
    /// <param name="name">The name to assign.</param>
    /// <returns>Returns the object with the name assigned.</returns>
    public static T WithName<T>(
        this T obj,
        string name)
        where T : INamed
    {
        ArgumentNullException.ThrowIfNull(obj);
        obj.Name = name;

        return obj;
    }
}
