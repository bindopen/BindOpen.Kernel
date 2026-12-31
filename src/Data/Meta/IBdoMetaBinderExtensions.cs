using BindOpen.Data.Helpers;
using BindOpen.Data.Schema;
using System;
using System.Linq.Expressions;
using System.Reflection;
namespace BindOpen.Data.Meta;

/// <summary>
/// This class represents a data element.
/// </summary>
public static class IBdoMetaBinderExtensions
{
    /// <summary>
    /// Gets the specified value.
    /// </summary>
    /// <param name="expr">The expr parameter.</param>
    /// <param name="obj">The obj parameter.</param>
    /// <typeparam name="T"></typeparam>
    /// <param name="propertyName">The calling property name to consider.</param>
    public static object GetData<T>(this T obj, Expression<Func<T, string>> expr)
        where T : IBdoMetaBinder
    {
        if (obj?.Detail == null) return default;

        var outExpr = (MemberExpression)expr.Body;
        var propInfo = (PropertyInfo)outExpr.Member;

        var schema = BdoData.NewSchema();
        schema.UpdateFrom<BdoPropertyAttribute>(propInfo);

        var propName = schema.Name ?? propInfo.Name;

        if (propName != null
            && propName != nameof(IBdoMetaBinder.Scope)
            && propName != nameof(IBdoMetaBinder.Detail))
        {
            var meta = obj.Detail[propName];
            if (meta != null)
            {
                return meta.GetData(obj.Scope);
            }
            else
            {
                return propInfo?.GetValue(obj);
            }
        }

        return default;
    }

    /// <summary>
    /// Gets the specified value.
    /// </summary>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="expr">The expr parameter.</param>
    /// <typeparam name="T"></typeparam>
    /// <param name="defaultValue">The default value to consider.</param>
    /// <param name="propertyName">The calling property name to consider.</param>
    public static Q GetProperty<T, Q>(this T obj, Expression<Func<T, string>> expr, Q defaultValue)
        where T : IBdoMetaBinder
        where Q : struct, IConvertible
    {
        if (obj?.Detail == null) return default;

        var outExpr = (MemberExpression)expr.Body;
        var propInfo = (PropertyInfo)outExpr.Member;

        var schema = BdoData.NewSchema();
        schema.UpdateFrom<BdoPropertyAttribute>(propInfo);

        var propName = schema.Name ?? propInfo.Name;

        if (propName != null
            && propName != nameof(IBdoMetaBinder.Scope)
            && propName != nameof(IBdoMetaBinder.Detail))
        {
            var meta = obj.Detail[propName];
            if (meta != null)
            {
                return meta.GetData<string>(obj.Scope)?.ToEnum(defaultValue) ?? defaultValue;
            }
            else
            {
                return propInfo?.GetValue(obj).As<Q>() ?? defaultValue;
            }
        }

        return default;
    }

    /// <summary>
    /// Sets the specified value.
    /// </summary>
    /// <param name="expr">The expr parameter.</param>
    /// <param name="obj">The obj parameter.</param>
    /// <param name="value">The value to set.</param>
    /// <param name="propertyName">The calling property name to consider.</param>
    public static void SetProperty<T, TResult>(this T obj, Expression<Func<T, TResult>> expr, TResult value)
        where T : IBdoMetaBinder
    {
        if (obj?.Detail == null) return;

        var outExpr = (MemberExpression)expr.Body;
        var propInfo = (PropertyInfo)outExpr.Member;

        var schema = BdoData.NewSchema();
        schema.UpdateFrom<BdoPropertyAttribute>(propInfo);

        var propName = schema.Name ?? propInfo.Name;

        if (propName != null
            && propName != nameof(IBdoMetaBinder.Scope)
            && propName != nameof(IBdoMetaBinder.Detail))
        {
            var meta = obj.Detail[propName];
            if (meta != null)
            {
                meta.WithData(value);
            }
            else
            {
                obj.Detail.AddItems((propName, schema.DataType?.ValueType ?? DataValueTypes.Any, value));
            }

            propInfo?.SetValue(obj, value);
        }
    }

}
