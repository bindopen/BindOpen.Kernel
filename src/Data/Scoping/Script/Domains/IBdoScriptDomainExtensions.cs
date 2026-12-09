using BindOpen.Data.Meta;
using BindOpen.Logging;
using System;

namespace BindOpen.Scoping.Script;

/// <summary>
/// This interface defines an named data item.
/// </summary>
public static class IBdoScriptDomainExtensions
{
    /// <summary>
    /// 
    /// </summary>
    public static T WithScope<T>(
        this T function,
        IBdoScope scope)
        where T : IBdoScriptDomain
    {
        ArgumentNullException.ThrowIfNull(function);
        function.Scope = scope;

        return function;
    }

    /// <summary>
    /// 
    /// </summary>
    public static T WithVariableSet<T>(
        this T function,
        IBdoMetaSet variableSet)
        where T : IBdoScriptDomain
    {
        ArgumentNullException.ThrowIfNull(function);
        function.VariableSet = variableSet;

        return function;
    }

    /// <summary>
    /// 
    /// </summary>
    public static T WithLog<T>(
        this T function,
        IBdoLog log)
        where T : IBdoScriptDomain
    {
        ArgumentNullException.ThrowIfNull(function);
        function.Log = log;

        return function;
    }

    /// <summary>
    /// 
    /// </summary>
    public static T WithScriptword<T>(
        this T function,
        IBdoScriptword word)
        where T : IBdoScriptDomain
    {
        ArgumentNullException.ThrowIfNull(function);
        function.Scriptword = word;

        return function;
    }
}
