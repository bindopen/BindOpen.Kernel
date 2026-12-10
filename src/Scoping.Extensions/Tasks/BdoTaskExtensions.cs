using BindOpen.Data;
using BindOpen.Data.Assemblies;
using BindOpen.Data.Meta;
using BindOpen.Data.Meta.Reflection;
using BindOpen.Logging;
using BindOpen.Scoping.Tasks;
using System;

namespace BindOpen.Scoping;

/// <summary>
/// This class represents an application 
/// </summary>
public static partial class BdoTaskExtensions
{
    // Create

    /// <summary>
    /// Creates the instance of the specified definition.
    /// </summary>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="config">The config to consider.</param>
    /// <param name="log">The log to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <returns>Returns the created task.</returns>
    public static IBdoTask CreateTask(
        this IBdoScope scope,
        IBdoDataType dataType,
        IBdoMetaSet metaSet = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        IBdoTask task = null;

        if (metaSet != null && scope?.Check(true, log: log) == true)
        {
            Type type = dataType?.GetRuntimeType(scope, log);

            // we get the task class reference

            if (type != null)
            {
                object item = type.CreateInstance(log);

                if (log?.HasEvent(BdoEventKinds.Error, BdoEventKinds.Exception) != false)
                {
                    if ((task = item as IBdoTask) != null)
                    {
                        task.DefinitionUniqueName = dataType?.DefinitionUniqueName;
                        task.DefinitionUniqueName ??= scope.ExtensionStore?.GetDefinitionFromType(type)?.UniqueName;

                        task.UpdateFromMeta(metaSet, true, null, scope: scope, varSet: varSet);
                        task.UpdateFromMeta<BdoInputAttribute>(metaSet, true, IBdoTaskExtensions.__Token_Input, scope: scope, varSet: varSet);
                        task.UpdateFromMeta<BdoOutputAttribute>(metaSet, true, IBdoTaskExtensions.__Token_Output, scope: scope, varSet: varSet);
                    }
                }
            }
        }

        return task;
    }

    /// <summary>
    /// Creates the instance of the specified definition.
    /// </summary>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="config">The configuration to consider.</param>
    /// <param name="log">The log to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <returns>Returns the created connector.</returns>
    public static IBdoTask CreateTask(
        this IBdoScope scope,
        IBdoConfiguration config,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        var task = scope.CreateTask(config?.DataType, config, varSet, log);

        return task;
    }

    /// <summary>
    /// Creates the instance of the specified definition.
    /// </summary>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="meta">The meta object to consider.</param>
    /// <param name="log">The log to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <returns>Returns the created connector.</returns>
    public static IBdoTask CreateTask(
        this IBdoScope scope,
        IBdoMetaObject meta,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        var task = scope.CreateTask(meta?.DataType, meta?.Detail, varSet, log);

        return task;
    }

    /// <summary>
    /// Creates the instance of the specified definition.
    /// </summary>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="config">The config to consider.</param>
    /// <param name="log">The log to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <typeparam name="T">The task class to return.</typeparam>
    /// <returns>Returns the created task.</returns>
    public static T CreateTask<T>(
        this IBdoScope scope,
        IBdoMetaSet metaSet = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null) where T : class, IBdoTask, new()
    {
        var dataType = BdoData.NewDataType<T>();

        var task = scope.CreateTask(dataType, metaSet, varSet, log) as T;

        return task;
    }

    /// <summary>
    /// Creates the instance of the specified definition.
    /// </summary>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="config">The config to consider.</param>
    /// <param name="log">The log to consider.</param>
    /// <param name="varSet">The variable element set to use.</param>
    /// <typeparam name="T">The connector class to return.</typeparam>
    /// <returns>Returns the created connector.</returns>
    public static IBdoTask CreateTask(
        this IBdoScope scope,
        string definitionUniqueName,
        IBdoMetaSet metaSet = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        var dataType = BdoData.NewDataType(BdoExtensionKinds.Task, definitionUniqueName);

        var task = scope.CreateTask(dataType, metaSet, varSet, log);

        return task;
    }
}
