using BindOpen.Data;
using BindOpen.Data.Assemblies;
using BindOpen.Data.Fluent;
using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Schema;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using BindOpen.Scoping.Functions;
using BindOpen.Scoping.Script;
using BindOpen.Scoping.Stores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace BindOpen.Scoping;

/// <summary>
/// Provides high-performance extension methods for resolving and invoking BindOpen script functions within a scope.
/// </summary>
public static class BdoFunctionExtensions
{
    private static readonly ConditionalWeakTable<IBdoFunctionDefinition, FunctionInvocationPlan> InvocationPlanCache = [];

    private sealed class FunctionInvocationPlan
    {
        public IBdoSchema[] SortedAdditionalSchemas { get; init; }
        public ParameterInfo[] Parameters { get; init; }
        public int ParamsArrayIndex { get; init; } = -1;
        public Type ParamsElementType { get; init; }
        public IBdoSchema ValidationSchema { get; init; }
    }

    private static FunctionInvocationPlan GetOrBuildPlan(IBdoFunctionDefinition definition)
    {
        return InvocationPlanCache.GetValue(definition, static def =>
        {
            IBdoSchema[] sortedAdditional = null;
            if (def.AdditionalSchemas != null)
            {
                sortedAdditional = [.. def.AdditionalSchemas.OrderBy(q => q?.Index ?? 0)];
            }

            ParameterInfo[] parameters = null;
            int paramsIndex = -1;
            Type paramsElementType = null;

            if (def.RuntimeFunction != null)
            {
                parameters = def.RuntimeFunction.Method.GetParameters();
                if (parameters.Length > 0)
                {
                    var lastParam = parameters[^1];
                    if (Attribute.IsDefined(lastParam, typeof(ParamArrayAttribute), inherit: false))
                    {
                        paramsIndex = parameters.Length - 1;
                        paramsElementType = lastParam.ParameterType.GetElementType() ?? typeof(object);
                    }
                }
            }

            IBdoSchema validationSchema = def.Items != null
                ? BdoData.NewSchema().WithChildren([.. def.Items])
                : BdoData.NewSchema();

            return new FunctionInvocationPlan
            {
                SortedAdditionalSchemas = sortedAdditional,
                Parameters = parameters,
                ParamsArrayIndex = paramsIndex,
                ParamsElementType = paramsElementType,
                ValidationSchema = validationSchema
            };
        });
    }

    // --- Call function ----------------------------------

    /// <summary>
    /// Calls the function with the specified name using the provided parameters.
    /// </summary>
    /// <param name="scope">The scope to call the function in.</param>
    /// <param name="functionName">The name of the function to call.</param>
    /// <param name="paramSet">The optional parameter set to pass to the function.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The result returned by the function, or <see langword="null"/> when it cannot be invoked.</returns>
    public static object CallFunction(
        this IBdoScope scope,
        string functionName,
        IBdoMetaSet paramSet = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        var definition = scope.GetFunctionDefinition(functionName, paramSet, log: log);

        if (definition == null)
        {
            log?.AddEvent(BdoEventKinds.Error,
                $"Function named '{functionName}' not defined",
                $"Syntax error: Function named '{functionName}' not defined",
                resultCode: "SCRIPT_NOTEXISTINGWORD");
            return null;
        }

        return scope.InvokeFunction(definition, paramSet, null, varSet, log);
    }

    /// <summary>
    /// Calls the function with the specified name and returns a strongly-typed result.
    /// </summary>
    /// <typeparam name="T">The type to cast the function result to.</typeparam>
    /// <param name="scope">The scope to call the function in.</param>
    /// <param name="functionName">The name of the function to call.</param>
    /// <param name="paramSet">The optional parameter set to pass to the function.</param>
    /// <param name="metaSet">The optional metadata set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The result returned by the function as <typeparamref name="T"/>.</returns>
    public static T CallFunction<T>(
        this IBdoScope scope,
        string functionName,
        IBdoMetaSet paramSet = null,
        IBdoMetaSet metaSet = null,
        IBdoLog log = null)
    {
        var result = scope?.CallFunction(functionName, paramSet, metaSet, log);
        return result.As<T>();
    }

    /// <summary>
    /// Calls the function represented by the specified script word.
    /// </summary>
    /// <param name="scope">The scope to call the function in.</param>
    /// <param name="word">The script word representing the function to call.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The result returned by the function, or <see langword="null"/> when it cannot be invoked.</returns>
    public static object CallFunction(
        this IBdoScope scope,
        IBdoScriptword word,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (scope == null || word == null) return null;

        IBdoFunctionDefinition definition;
        var definitionUniqueName = word.DataType?.DefinitionUniqueName;

        if (!string.IsNullOrEmpty(definitionUniqueName))
        {
            // O(1) lookup by unique name
            definition = scope.ExtensionStore?.GetDefinition<IBdoFunctionDefinition>(definitionUniqueName);
        }
        else
        {
            var parentDataType = word.Parent == null
                ? null
                : BdoData.NewDataType(word.Parent.GetData(scope, varSet, log)?.GetType());

            definition = scope.GetFunctionDefinition(word.Name, word.Detail, parentDataType, log);
        }

        if (definition == null)
        {
            var functionName = definitionUniqueName ?? word.Name;

            log?.AddEvent(BdoEventKinds.Error,
                $"Function named '{functionName}' not defined",
                $"Syntax error: Function named '{functionName}' not defined",
                resultCode: "SCRIPT_NOTEXISTINGWORD");
            return null;
        }

        return scope.InvokeFunction(definition, word.Detail, word, varSet, log);
    }

    /// <summary>
    /// Calls the function represented by the specified script word and returns a strongly-typed result.
    /// </summary>
    /// <typeparam name="T">The type to cast the function result to.</typeparam>
    /// <param name="scope">The scope to call the function in.</param>
    /// <param name="word">The script word representing the function to call.</param>
    /// <param name="varSet">The optional variable set to resolve metadata with.</param>
    /// <param name="log">The optional log to report issues to.</param>
    /// <returns>The result returned by the function as <typeparamref name="T"/>.</returns>
    public static T CallFunction<T>(
        this IBdoScope scope,
        IBdoScriptword word,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        var result = scope?.CallFunction(word, varSet, log);
        return result.As<T>();
    }

    private static object InvokeFunction(
        this IBdoScope scope,
        IBdoFunctionDefinition definition,
        IBdoMetaSet paramSet = null,
        IBdoScriptword scriptword = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        if (scope == null || definition == null)
            return null;

        try
        {
            // Fast path 1: direct invocation of BdoFunctionDelegate (zero DynamicInvoke overhead)
            if (definition.RuntimeBasicFunction != null)
            {
                return definition.RuntimeBasicFunction();
            }

            // Fast path 2: direct invocation of BdoFunctionDomainedDelegate (zero DynamicInvoke overhead)
            if (definition.RuntimeScopedFunction != null)
            {
                IBdoScriptContext context = scope.NewScriptDomain(varSet, scriptword, log);
                return definition.RuntimeScopedFunction(context);
            }

            if (definition.RuntimeFunction == null)
                return null;

            var plan = GetOrBuildPlan(definition);
            var objs = paramSet?.Select(q => q.GetData(scope, varSet, log)).ToList() ?? [];

            if (plan.SortedAdditionalSchemas != null)
            {
                for (int i = 0; i < plan.SortedAdditionalSchemas.Length; i++)
                {
                    var schema = plan.SortedAdditionalSchemas[i];
                    if (schema == null) continue;

                    object obj = null;
                    if (schema.GetFlagValue(BdoSchemaProperties.IsStatic))
                        obj = scriptword?.Parent?.GetData(scope, varSet, log);
                    else if (schema.IsCompatibleWithType(typeof(IBdoScope)))
                        obj = scope;
                    else if (schema.IsCompatibleWithType(typeof(IBdoScriptContext)))
                        obj = scope.NewScriptDomain(varSet, scriptword, log);
                    else if (schema.IsCompatibleWithType(typeof(IBdoScriptword)))
                        obj = scriptword;
                    else if (schema.IsCompatibleWithType(typeof(IBdoMetaSet)))
                        obj = varSet;
                    else if (schema.IsCompatibleWithType(typeof(IBdoLog)))
                        obj = log;

                    objs.Insert(int.Min(objs.Count, schema.Index ?? 0), obj);
                }
            }

            if (plan.ParamsArrayIndex > -1 && objs.Count >= plan.ParamsArrayIndex + 1)
            {
                int idx = plan.ParamsArrayIndex;
                int tailCount = objs.Count - idx;

                // Create typed array matching the params parameter element type (e.g. string[], object[], etc.)
                var typedArray = Array.CreateInstance(plan.ParamsElementType, tailCount);
                for (int j = 0; j < tailCount; j++)
                {
                    typedArray.SetValue(objs[idx + j], j);
                }

                objs.RemoveRange(idx, tailCount);
                objs.Add(typedArray);
            }

            return definition.RuntimeFunction.DynamicInvoke([.. objs]);
        }
        catch (TargetInvocationException tie) when (tie.InnerException is ApplicationException or ArgumentException)
        {
            log?.AddEvent(BdoEventKinds.Error,
                "Bad argument",
                tie.InnerException.ToString(),
                resultCode: "SCRIPT_BADARGUMENT");
            return null;
        }
        catch (ApplicationException ex)
        {
            log?.AddEvent(BdoEventKinds.Error,
                "Bad argument",
                ex.ToString(),
                resultCode: "SCRIPT_BADARGUMENT");
            return null;
        }
        catch (ArgumentException ex)
        {
            log?.AddEvent(BdoEventKinds.Error,
                "Bad argument",
                ex.ToString(),
                resultCode: "SCRIPT_BADARGUMENT");
            return null;
        }
    }

    private static IBdoFunctionDefinition GetFunctionDefinition(
        this IBdoScope scope,
        string functionName,
        IBdoMetaSet paramSet,
        IBdoDataType parentDataType = null,
        IBdoLog log = null)
    {
        if (scope?.ExtensionStore == null || string.IsNullOrEmpty(functionName))
            return null;

        IBdoDataValidator<IBdoMetaData, IBdoSchema> validator = null;

        foreach (var definition in scope.GetFunctionDefinitionsWithName(functionName, isExact: true))
        {
            if (parentDataType != null && parentDataType.IsCompatibleWithType(definition?.ParentDataType) != true)
                continue;

            if (definition.RuntimeFunction != null)
                return definition;

            var plan = GetOrBuildPlan(definition);
            validator ??= scope.CreateValidator();

            if (validator?.Check(paramSet, plan.ValidationSchema, log: log) == true)
                return definition;
        }

        return null;
    }

    /// <summary>
    /// Returns the function definitions matching the specified name.
    /// </summary>
    /// <param name="scope">The scope to search for function definitions in.</param>
    /// <param name="name">The name to match function definitions by.</param>
    /// <param name="isExact">Whether to match the name exactly.</param>
    /// <returns>The matching function definitions, or an empty sequence when none are found.</returns>
    public static IEnumerable<IBdoFunctionDefinition> GetFunctionDefinitionsWithName(
        this IBdoScope scope,
        string name,
        bool isExact = false)
    {
        if (scope?.ExtensionStore == null || string.IsNullOrEmpty(name))
            return [];

        var definitions = scope.ExtensionStore.GetDefinitions<IBdoFunctionDefinition>();

        return isExact
            ? definitions.Where(p => p?.Name.BdoKeyEquals(name) == true)
            : definitions.Where(p => p?.Name?.Contains(name, StringComparison.OrdinalIgnoreCase) == true);
    }
}