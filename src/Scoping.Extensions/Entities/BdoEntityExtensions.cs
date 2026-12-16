using BindOpen.Data;
using BindOpen.Data.Assemblies;
using BindOpen.Data.Meta;
using BindOpen.Data.Meta.Reflection;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using BindOpen.Scoping.Entities;
using System;

namespace BindOpen.Scoping;

/// <summary>
/// This class provides extension methods for creating entities within a <see cref="IBdoScope"/>.
/// </summary>
public static partial class BdoEntityExtensions
{
    // Create ------------------------------------------

    /// <summary>
    /// Creates an instance of the entity matching the specified data type.
    /// </summary>
    /// <param name="scope">The scope to create the entity in.</param>
    /// <param name="dataType">The data type matching the entity.</param>
    /// <param name="metaSet">The optional metadata set to initialize the entity with.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The created <see cref="IBdoEntity"/>, or <see langword="null"/> when it cannot be resolved.</returns>
    public static IBdoEntity CreateEntity(
        this IBdoScope scope,
        IBdoDataType dataType,
        IBdoMetaSet metaSet = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (dataType == null || scope?.Check(true, log: log) != true)
            return null;

        Type type = dataType.GetRuntimeType(scope, log);
        if (type == null)
            return null;

        var definitionUniqueName = dataType.DefinitionUniqueName
            ?? scope.ExtensionStore?.GetDefinitionFromType(type)?.UniqueName;

        return InstantiateEntity(scope, type, definitionUniqueName, metaSet, varSet, log);
    }

    /// <summary>
    /// Creates an instance of the entity described by the specified configuration.
    /// </summary>
    /// <param name="scope">The scope to create the entity in.</param>
    /// <param name="config">The configuration describing the entity.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The created <see cref="IBdoEntity"/>, or <see langword="null"/> when it cannot be created.</returns>
    public static IBdoEntity CreateEntity(
        this IBdoScope scope,
        IBdoConfiguration config,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (config == null) return null;

        return scope.CreateEntity(config.DataType, config, varSet, log);
    }

    /// <summary>
    /// Creates an instance of the entity described by the specified meta object.
    /// </summary>
    /// <param name="scope">The scope to create the entity in.</param>
    /// <param name="meta">The meta object describing the entity.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The created <see cref="IBdoEntity"/>, or <see langword="null"/> when it cannot be created.</returns>
    public static IBdoEntity CreateEntity(
        this IBdoScope scope,
        IBdoMetaObject meta,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (meta == null) return null;

        return scope.CreateEntity(meta.DataType, meta.Detail, varSet, log);
    }

    /// <summary>
    /// Creates a strongly-typed entity instance of <typeparamref name="T"/> in O(1)
    /// without allocating an intermediate <see cref="IBdoDataType"/>.
    /// </summary>
    /// <typeparam name="T">The entity type to create.</typeparam>
    /// <param name="scope">The scope to create the entity in.</param>
    /// <param name="metaSet">The optional metadata set to initialize the entity with.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The created entity instance, or <see langword="null"/> when it cannot be created.</returns>
    public static T CreateEntity<T>(
        this IBdoScope scope,
        IBdoMetaSet metaSet = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        where T : class, IBdoEntity, new()
    {
        if (scope?.Check(true, log: log) != true)
            return null;

        var type = typeof(T);
        var definitionUniqueName = scope.ExtensionStore?.GetDefinitionFromType(type)?.UniqueName;

        return InstantiateEntity(scope, type, definitionUniqueName, metaSet, varSet, log) as T;
    }

    /// <summary>
    /// Creates an entity instance by its unique definition name in O(1)
    /// without allocating an intermediate <see cref="IBdoDataType"/>.
    /// </summary>
    /// <param name="scope">The scope to create the entity in.</param>
    /// <param name="definitionUniqueName">The unique name of the entity definition.</param>
    /// <param name="metaSet">The optional metadata set to initialize the entity with.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The created <see cref="IBdoEntity"/>, or <see langword="null"/> when it cannot be resolved.</returns>
    public static IBdoEntity CreateEntity(
        this IBdoScope scope,
        string definitionUniqueName,
        IBdoMetaSet metaSet = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (string.IsNullOrEmpty(definitionUniqueName) || scope?.Check(true, log: log) != true)
            return null;

        var definition = scope.ExtensionStore?.GetDefinition(BdoExtensionKinds.Entity, definitionUniqueName) as IBdoEntityDefinition;
        var type = definition?.RuntimeType;

        if (type == null)
        {
            var dataType = BdoData.NewDataType(BdoExtensionKinds.Entity, definitionUniqueName);
            return scope.CreateEntity(dataType, metaSet, varSet, log);
        }

        return InstantiateEntity(scope, type, definition.UniqueName ?? definitionUniqueName, metaSet, varSet, log);
    }

    // Internal Instantiation Helper -------------------

    private static IBdoEntity InstantiateEntity(
        IBdoScope scope,
        Type runtimeType,
        string definitionUniqueName,
        IBdoMetaSet metaSet,
        IBdoMetaSet varSet,
        IBdoLog log)
    {
        object item = runtimeType.CreateInstance(log);

        if (log?.HasEvent(BdoEventKinds.Error, BdoEventKinds.Exception) == true)
            return null;

        if (item is IBdoEntity entity)
        {
            entity.DefinitionUniqueName = definitionUniqueName;

            if (metaSet != null)
            {
                entity.UpdateFromMeta(metaSet, true, scope: scope, varSet: varSet);
            }

            return entity;
        }

        return null;
    }
}