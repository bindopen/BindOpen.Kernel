using BindOpen.Data;
using BindOpen.Data.Assemblies;
using BindOpen.Data.Fluent;
using BindOpen.Data.Helpers;
using BindOpen.Data.Meta;
using BindOpen.Data.Schema;
using BindOpen.Logging;
using BindOpen.Scoping.Functions;
using BindOpen.Scoping.Script;
using BindOpen.Scoping.Stores;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Scoping;

/// <summary>
/// Provides extension methods for resolving and invoking BindOpen script functions within a scope.
/// </summary>
public static class BdoFunctionExtensions
{
    // --- Call function ----------------------------------

    /// <summary>
    /// Calls the function with the specified name using the provided parameters.
    /// </summary>
    /// <param name="scope">The scope in which the function is invoked.</param>
    /// <param name="functionName">The name of the function to call.</param>
    /// <param name="paramSet">The parameters to pass to the function.</param>
    /// <param name="varSet">The variables to pass to the function.</param>
    /// <param name="log">The log to report events to.</param>
    /// <returns>Returns the result returned by the function.</returns>
    public static object CallFunction(
        this IBdoScope scope,
        string functionName,
        IBdoMetaSet paramSet = null,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        var definition = scope.GetFunctionDefinition(functionName, paramSet);

        object result = null;

        if (definition == null)
        {
            log?.AddEvent(BdoEventKinds.Error,
                "Function named '" + functionName + "' not defined",
                "Syntax error: Function named '" + functionName + "' not defined",
                resultCode: "SCRIPT_NOTEXISTINGWORD");
        }
        else
        {
            result = scope.InvokeFunction(definition, paramSet, null, varSet, log);
        }

        return result;
    }

    /// <summary>
    /// Calls the function with the specified name and returns a strongly-typed result.
    /// </summary>
    /// <typeparam name="T">The type of the expected result.</typeparam>
    /// <param name="scope">The scope in which the function is invoked.</param>
    /// <param name="functionName">The name of the function to call.</param>
    /// <param name="paramSet">The parameters to pass to the function.</param>
    /// <param name="metaSet">The variables to pass to the function.</param>
    /// <returns>Returns the strongly-typed result of the function.</returns>
    public static T CallFunction<T>(
        this IBdoScope scope,
        string functionName,
        IBdoMetaSet paramSet = null,
        IBdoMetaSet metaSet = null)
    {
        var result = scope?.CallFunction(functionName, paramSet, metaSet);
        return result.As<T>();
    }

    /// <summary>
    /// Calls the function represented by the specified script word.
    /// </summary>
    /// <param name="scope">The scope in which the function is invoked.</param>
    /// <param name="word">The script word that represents the function.</param>
    /// <param name="varSet">The variables to pass to the function.</param>
    /// <param name="log">The log to report events to.</param>
    /// <returns>Returns the result returned by the function.</returns>
    public static object CallFunction(
        this IBdoScope scope,
        IBdoScriptword word,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
    {
        IBdoFunctionDefinition definition;

        var definitionUniqueName = word?.DataType?.DefinitionUniqueName;

        if (!string.IsNullOrEmpty(definitionUniqueName))
        {
            definition = scope?.ExtensionStore?.GetDefinition<IBdoFunctionDefinition>(definitionUniqueName);
        }
        else
        {
            var parentDataType = word?.Parent == null ? null : BdoData.NewDataType(word.Parent.GetData(scope, varSet, log)?.GetType());
            definition = scope.GetFunctionDefinition(word?.Name, word?.Detail, parentDataType, log);
        }

        object result = null;

        if (definition == null)
        {
            var functionName = definitionUniqueName ?? word?.Name;

            log?.AddEvent(BdoEventKinds.Error,
                "Function named '" + functionName + "' not defined",
                "Syntax error: Function named '" + functionName + "' not defined",
                resultCode: "SCRIPT_NOTEXISTINGWORD");
        }
        else
        {
            result = scope.InvokeFunction(definition, word?.Detail, word, varSet, log);
        }

        return result;
    }

    /// <summary>
    /// Calls the function represented by the specified script word and returns a strongly-typed result.
    /// </summary>
    /// <typeparam name="T">The type of the expected result.</typeparam>
    /// <param name="scope">The scope in which the function is invoked.</param>
    /// <param name="word">The script word that represents the function.</param>
    /// <param name="varSet">The variables to pass to the function.</param>
    /// <param name="log">The log to report events to.</param>
    /// <returns>Returns the strongly-typed result of the function.</returns>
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
        object result = null;

        if (scope != null && definition != null)
        {
            try
            {
                if (definition.RuntimeBasicFunction != null)
                {
                    result = definition.RuntimeBasicFunction.DynamicInvoke();
                }
                else if (definition.RuntimeScopedFunction != null)
                {
                    IBdoScriptDomain domain = scope.NewScriptDomain(varSet, scriptword, log);
                    result = definition.RuntimeScopedFunction.DynamicInvoke(domain);
                }
                else
                {
                    var objs = paramSet?.Select(q => q.GetData(scope, varSet, log)).ToList() ?? [];

                    if (definition.AdditionalSchemas != null)
                    {
                        foreach (var schema in definition.AdditionalSchemas.OrderBy(q => q?.Index ?? 0))
                        {
                            object obj = null;
                            if (schema.GetFlagValue(BdoSchemaProperties.IsStatic))
                                obj = scriptword?.Parent?.GetData(scope, varSet, log);
                            else if (schema.IsCompatibleWithType(typeof(IBdoScope)))
                                obj = scope;
                            else if (schema.IsCompatibleWithType(typeof(IBdoScriptDomain)))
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

                    var method = definition.RuntimeFunction.Method;
                    var lastParam = method.GetParameters().LastOrDefault();
                    if (lastParam?.GetCustomAttributes(typeof(ParamArrayAttribute), false).Length > 0)
                    {
                        var parameters = method.GetParameters();

                        var i = Array.IndexOf(parameters, lastParam);
                        if (i > -1 && objs.Count >= i + 1)
                        {
                            var list = objs.GetRange(i, objs.Count - i);
                            objs.RemoveRange(i, objs.Count - i);
                            objs.Add(list.ToArray());
                        }
                    }

                    result = definition.RuntimeFunction.DynamicInvoke([.. objs]);
                }
            }
            catch (ApplicationException ex)
            {
                log?.AddEvent(BdoEventKinds.Error,
                    "Bad argument",
                    ex.ToString(),
                    resultCode: "SCRIPT_BADARGUMENT");
            }
            catch (ArgumentException ex)
            {
                log?.AddEvent(BdoEventKinds.Error,
                    "Bad argument",
                    ex.ToString(),
                    resultCode: "SCRIPT_BADARGUMENT");
            }
        }

        return result;
    }

    private static IBdoFunctionDefinition GetFunctionDefinition(
        this IBdoScope scope,
        string functionName,
        IBdoMetaSet paramSet,
        IBdoDataType parentDataType = null,
        IBdoLog log = null)
    {
        if (scope?.ExtensionStore != null)
        {
            var validator = scope.CreateValidator();

            var functionDefinitions = scope.GetFunctionDefinitionsWithName(functionName, true);

            if (functionDefinitions?.Any() == true)
            {
                IBdoFunctionDefinition functionDefinition = null;
                foreach (var definition in functionDefinitions)
                {
                    var schema = BdoData.NewSchema().WithChildren(definition.Items?.ToArray());

                    if ((parentDataType == null || parentDataType.IsCompatibleWithType(definition?.ParentDataType) == true)
                        && (definition.RuntimeFunction != null || (validator?.Check(paramSet, schema, log: log) ?? false)))
                    {
                        functionDefinition = definition;
                        break;
                    }
                }

                return functionDefinition;
            }
        }

        return null;
    }

    /// <summary>
    /// Returns the function definitions matching the specified name.
    /// </summary>
    /// <param name="scope">The scope containing the extension store.</param>
    /// <param name="name">The name of the function to search for.</param>
    /// <param name="isExact">Indicates whether the match must be exact.</param>
    /// <returns>The matching function definitions.</returns>
    public static IEnumerable<IBdoFunctionDefinition> GetFunctionDefinitionsWithName(
        this IBdoScope scope,
        string name,
        bool isExact = false)
    {
        if (scope?.ExtensionStore != null && !string.IsNullOrEmpty(name))
        {
            var definitions = scope.ExtensionStore.GetDefinitions<IBdoFunctionDefinition>();

            if (isExact)
                return definitions.Where(p => p?.Name.BdoKeyEquals(name) == true);
            else
                return definitions.Where(p => p?.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        return [];
    }
}