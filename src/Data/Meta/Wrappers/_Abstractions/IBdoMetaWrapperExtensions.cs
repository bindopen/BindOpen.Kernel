using BindOpen.Data.Helpers;
using BindOpen.Data.Schema;
using System;
using System.Linq.Expressions;
using System.Reflection;

namespace BindOpen.Data.Meta
{
    /// <summary>
    /// This class represents a data element.
    /// </summary>
    public static class IBdoMetaWrapperExtensions
    {
        /// <summary>
        /// Gets the specified value.
        /// </summary>
        /// <param name="expr">The expr parameter.</param>
        /// <param name="obj">The obj parameter.</param>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyName">The calling property name to consider.</param>
        public static object GetData<T>(this T obj, Expression<Func<T, string>> expr)
            where T : IBdoMetaWrapper
        {
            if (obj?.Detail == null) return default;

            var outExpr = (MemberExpression)expr.Body;
            var propInfo = (PropertyInfo)outExpr.Member;

            IBdoSchema schema = BdoData.NewSchema();
            schema.UpdateFrom<BdoPropertyAttribute>(propInfo);

            var propName = schema.Name ?? propInfo.Name;

            if (propName != null
                && propName != nameof(IBdoMetaWrapper.Scope)
                && propName != nameof(IBdoMetaWrapper.Detail))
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
            where T : IBdoMetaWrapper
            where Q : struct, IConvertible
        {
            if (obj?.Detail == null) return default;

            var outExpr = (MemberExpression)expr.Body;
            var propInfo = (PropertyInfo)outExpr.Member;

            IBdoSchema schema = BdoData.NewSchema();
            schema.UpdateFrom<BdoPropertyAttribute>(propInfo);

            var propName = schema.Name ?? propInfo.Name;

            if (propName != null
                && propName != nameof(IBdoMetaWrapper.Scope)
                && propName != nameof(IBdoMetaWrapper.Detail))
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
            where T : IBdoMetaWrapper
        {
            if (obj?.Detail == null) return;

            var outExpr = (MemberExpression)expr.Body;
            var propInfo = (PropertyInfo)outExpr.Member;

            IBdoSchema schema = BdoData.NewSchema();
            schema.UpdateFrom<BdoPropertyAttribute>(propInfo);

            var propName = schema.Name ?? propInfo.Name;

            if (propName != null
                && propName != nameof(IBdoMetaWrapper.Scope)
                && propName != nameof(IBdoMetaWrapper.Detail))
            {
                var meta = obj.Detail[propName];
                if (meta != null)
                {
                    meta.WithData(value);
                }
                else
                {
                    obj.Detail.Add((propName, schema.DataType?.ValueType ?? DataValueTypes.Any, value));
                }

                propInfo?.SetValue(obj, value);
            }
        }

    }
}
