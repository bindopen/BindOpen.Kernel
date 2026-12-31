using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using BindOpen.Scoping;
using BindOpen.Scoping.Functions;
using BindOpen.Scoping.Script;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace BindOpen.Scoping.Stores;

/// <summary>
/// This partial class handles the discovery and delegate creation for script functions within assemblies.
/// </summary>
internal partial class BdoExtensionStoreLoader : BdoObject, IBdoExtensionStoreLoader
{
    /// <summary>
    /// Discovers and builds all script function definitions declared on the specified type.
    /// </summary>
    internal static List<IBdoFunctionDefinition> BuildFunctionDefinitions(
        Type type,
        IBdoPackageDefinition packageDefinition,
        IBdoExtensionDictionary<IBdoFunctionDefinition> dictionary,
        IBdoLog log = null)
    {
        if (type == null || type.IsEnum || type.IsInterface || typeof(Delegate).IsAssignableFrom(type)
            || Attribute.IsDefined(type, typeof(CompilerGeneratedAttribute), inherit: false))
        {
            return [];
        }

        // DeclaredOnly avoids re-scanning System.Object and base-class methods on every type
        var methodInfos = type.GetMethods(
            BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        if (methodInfos.Length == 0)
            return [];

        List<IBdoFunctionDefinition> definitions = null;

        for (int m = 0; m < methodInfos.Length; m++)
        {
            var methodInfo = methodInfos[m];
            if (!Attribute.IsDefined(methodInfo, typeof(BdoFunctionAttribute), inherit: false))
                continue;

            var definition = new BdoFunctionDefinition(null, packageDefinition)
            {
                RuntimeClassType = type,
                LibraryId = packageDefinition?.Identifier,
                OutputDataType = BdoData.NewDataType(methodInfo.ReturnType)
            };

            // Update metadata from [BdoFunction] attribute
            definition.UpdateFrom(methodInfo);

            var paramInfos = methodInfo.GetParameters();

            // Create the appropriate runtime delegate
            try
            {
                if (paramInfos.Length == 0)
                {
                    definition.RuntimeBasicFunction = methodInfo.CreateDelegate<BdoFunctionDelegate>();
                }
                else if (paramInfos.Length == 1 && typeof(IBdoScriptContext).IsAssignableFrom(paramInfos[0].ParameterType))
                {
                    definition.RuntimeScopedFunction = methodInfo.CreateDelegate<BdoFunctionDomainedDelegate>();
                }
                else
                {
                    definition.RuntimeFunction = CreateDelegate(methodInfo, paramInfos);
                }
            }
            catch (ArgumentException)
            {
                log?.AddEvent(BdoEventKinds.Error, $"Function '{definition.Name}' has unexpected parameters for the targeted delegate.");
            }

            if (definition.RuntimeBasicFunction == null && definition.RuntimeScopedFunction == null && definition.RuntimeFunction == null)
            {
                log?.AddEvent(BdoEventKinds.Error, $"Invalid function: Method not defined for '{definition.UniqueName}'", resultCode: "SCRIPT_DEFINITION");
                continue;
            }

            // Build parameter specifications
            for (int i = 0; i < paramInfos.Length; i++)
            {
                var paramInfo = paramInfos[i];
                var schema = BdoData.NewSchema();
                schema.UpdateFrom(paramInfo, typeof(BdoParameterAttribute));
                schema.Index = i;

                bool isStatic = schema.GetFlagValue(BdoSchemaProperties.IsStatic);
                bool isScriptParameter = schema.GetFlagValue(BdoSchemaProperties.IsScriptParameter);

                if (isStatic)
                {
                    definition.ParentDataType = BdoData.NewDataType(paramInfo.ParameterType);
                }

                // Determine if it's a standard parameter or an additional metadata schema
                if (isStatic || isScriptParameter || (schema.DataType?.ValueType != DataValueTypes.Any && schema.IsCompatibleWithType(typeof(IBdoScriptContext))))
                {
                    definition.AdditionalSchemas ??= BdoData.NewItemSet<IBdoSchema>();
                    definition.AdditionalSchemas.Insert(schema);
                }
                else
                {
                    definition.Insert(schema);
                }
            }

            // Handle C# Extension Methods specifically
            if (Attribute.IsDefined(methodInfo, typeof(ExtensionAttribute), inherit: false) && definition.Count > 0)
            {
                var firstParamType = paramInfos[0].ParameterType;
                definition.ParentDataType = BdoData.NewDataType(firstParamType);

                var firstSchema = definition.FirstOrDefault();
                firstSchema?.SetFlagValue(BdoSchemaProperties.IsStatic);

                // Move first schema to additional schemas if it's the static target
                if (definition.AdditionalSchemas?.Any(q => q.Index == 0) != true)
                {
                    definition.Remove(firstSchema?.Key());
                    definition.AdditionalSchemas ??= BdoData.NewItemSet<IBdoSchema>();
                    definition.AdditionalSchemas.Insert(firstSchema);
                }
            }

            // Merge with XML dictionary metadata
            if (dictionary != null && !string.IsNullOrEmpty(definition.Name))
            {
                var indexDef = dictionary.Get(definition.Name);
                if (indexDef != null) definition.Update(indexDef);
            }

            definitions ??= [];
            definitions.Add(definition);
        }

        return definitions ?? [];
    }

    /// <summary>
    /// Creates a generic delegate for a static method using expression trees without LINQ allocations.
    /// </summary>
    private static Delegate CreateDelegate(MethodInfo methodInfo, ParameterInfo[] paramInfos)
    {
        if (methodInfo == null) return null;

        if (!methodInfo.IsStatic)
            throw new ArgumentException("The provided method must be static for generic delegate creation.", nameof(methodInfo));

        if (methodInfo.IsGenericMethod)
            throw new ArgumentException("The provided method must not be generic.", nameof(methodInfo));

        var delegateSignatureTypes = new Type[paramInfos.Length + 1];
        for (int i = 0; i < paramInfos.Length; i++)
        {
            var paramType = paramInfos[i].ParameterType;
            if (paramType.IsByRef)
                throw new ArgumentException($"ByRef parameter '{paramInfos[i].Name}' is not supported by generic Expression delegates.", nameof(methodInfo));

            delegateSignatureTypes[i] = paramType;
        }
        delegateSignatureTypes[paramInfos.Length] = methodInfo.ReturnType;

        return methodInfo.CreateDelegate(Expression.GetDelegateType(delegateSignatureTypes));
    }
}