using BindOpen.Data;
using BindOpen.Data.Assemblies;
using BindOpen.Data.Meta;
using BindOpen.Data.Meta.Reflection;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using BindOpen.Scoping.Tasks;
using System;

namespace BindOpen.Scoping;

/// <summary>
/// This class provides extension methods for creating tasks within a <see cref="IBdoScope"/>.
/// </summary>
public static partial class BdoTaskExtensions
{
    // Create ------------------------------------------

    /// <summary>
    /// Creates an instance of the task matching the specified data type.
    /// </summary>
    /// <param name="scope">The scope to create the task in.</param>
    /// <param name="dataType">The data type matching the task.</param>
    /// <param name="metaSet">The optional metadata set to initialize the task with.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The created <see cref="IBdoTask"/>, or <see langword="null"/> when it cannot be resolved.</returns>
    public static IBdoTask CreateTask(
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

        return InstantiateTask(scope, type, definitionUniqueName, metaSet, varSet, log);
    }

    /// <summary>
    /// Creates an instance of the task described by the specified configuration.
    /// </summary>
    /// <param name="scope">The scope to create the task in.</param>
    /// <param name="config">The configuration describing the task.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The created <see cref="IBdoTask"/>, or <see langword="null"/> when it cannot be created.</returns>
    public static IBdoTask CreateTask(
        this IBdoScope scope,
        IBdoConfiguration config,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (config == null) return null;

        return scope.CreateTask(config.DataType, config, varSet, log);
    }

    /// <summary>
    /// Creates an instance of the task described by the specified meta object.
    /// </summary>
    /// <param name="scope">The scope to create the task in.</param>
    /// <param name="meta">The meta object describing the task.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The created <see cref="IBdoTask"/>, or <see langword="null"/> when it cannot be created.</returns>
    public static IBdoTask CreateTask(
        this IBdoScope scope,
        IBdoMetaObject meta,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (meta == null) return null;

        return scope.CreateTask(meta.DataType, meta.Detail, varSet, log);
    }

    /// <summary>
    /// Creates a strongly-typed task instance of <typeparamref name="T"/> in O(1)
    /// without allocating an intermediate <see cref="IBdoDataType"/>.
    /// </summary>
    /// <typeparam name="T">The task type to create.</typeparam>
    /// <param name="scope">The scope to create the task in.</param>
    /// <param name="metaSet">The optional metadata set to initialize the task with.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The created task instance, or <see langword="null"/> when it cannot be created.</returns>
    public static T CreateTask<T>(
        this IBdoScope scope,
        IBdoMetaSet metaSet = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        where T : class, IBdoTask, new()
    {
        if (scope?.Check(true, log: log) != true)
            return null;

        var type = typeof(T);
        var definitionUniqueName = scope.ExtensionStore?.GetDefinitionFromType(type)?.UniqueName;

        return InstantiateTask(scope, type, definitionUniqueName, metaSet, varSet, log) as T;
    }

    /// <summary>
    /// Creates a task instance by its unique definition name in O(1)
    /// without allocating an intermediate <see cref="IBdoDataType"/>.
    /// </summary>
    /// <param name="scope">The scope to create the task in.</param>
    /// <param name="definitionUniqueName">The unique name of the task definition.</param>
    /// <param name="metaSet">The optional metadata set to initialize the task with.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The created <see cref="IBdoTask"/>, or <see langword="null"/> when it cannot be resolved.</returns>
    public static IBdoTask CreateTask(
        this IBdoScope scope,
        string definitionUniqueName,
        IBdoMetaSet metaSet = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (string.IsNullOrEmpty(definitionUniqueName) || scope?.Check(true, log: log) != true)
            return null;

        var definition = scope.ExtensionStore?.GetDefinition(BdoExtensionKinds.Task, definitionUniqueName) as IBdoTaskDefinition;
        var type = definition?.RuntimeType;

        if (type == null)
        {
            var dataType = BdoData.NewDataType(BdoExtensionKinds.Task, definitionUniqueName);
            return scope.CreateTask(dataType, metaSet, varSet, log);
        }

        return InstantiateTask(scope, type, definition.UniqueName ?? definitionUniqueName, metaSet, varSet, log);
    }

    // Internal Instantiation Helper -------------------

    private static IBdoTask InstantiateTask(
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

        if (item is IBdoTask task)
        {
            task.DefinitionUniqueName = definitionUniqueName;

            if (metaSet != null)
            {
                task.UpdateFromMeta(metaSet, true, null, scope: scope, varSet: varSet);
                task.UpdateFromMeta<BdoInputAttribute>(metaSet, true, IBdoTaskExtensions.__Token_Input, scope: scope, varSet: varSet);
                task.UpdateFromMeta<BdoOutputAttribute>(metaSet, true, IBdoTaskExtensions.__Token_Output, scope: scope, varSet: varSet);
            }

            return task;
        }
        return null;
    }
}