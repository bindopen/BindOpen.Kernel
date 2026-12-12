using System;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;

namespace BindOpen.Data.Meta.Reflection;

/// <summary>
/// Centralizes compiled expression delegates for property accessors, object activators,
/// and collection adders to minimize reflection overhead and heap allocations.
/// </summary>
internal static class ReflectionAccessorCache
{
    private static readonly ConcurrentDictionary<PropertyInfo, Func<object, object>> Getters = new();
    private static readonly ConcurrentDictionary<PropertyInfo, Action<object, object>> Setters = new();
    private static readonly ConcurrentDictionary<Type, Func<object>> Activators = new();
    private static readonly ConcurrentDictionary<(Type CollectionType, Type ItemType), Action<object, object>> ListAdders = new();
    private static readonly ConcurrentDictionary<(Type DictionaryType, Type ValueType), Action<object, string, object>> DictionaryAdders = new();

    public static Func<object, object> GetOrCreateGetter(PropertyInfo propInfo)
        => Getters.GetOrAdd(propInfo, static prop =>
        {
            var declaringType = prop.DeclaringType!;
            var instanceParam = Expression.Parameter(typeof(object), "instance");
            var typedInstance = Expression.Convert(instanceParam, declaringType);
            var propertyAccess = Expression.Property(typedInstance, prop);
            var boxedResult = Expression.Convert(propertyAccess, typeof(object));

            return Expression.Lambda<Func<object, object>>(boxedResult, instanceParam).Compile();
        });

    public static Action<object, object> GetOrCreateSetter(PropertyInfo propInfo)
        => Setters.GetOrAdd(propInfo, static prop =>
        {
            var declaringType = prop.DeclaringType!;
            var propType = prop.PropertyType;

            var instanceParam = Expression.Parameter(typeof(object), "instance");
            var valueParam = Expression.Parameter(typeof(object), "value");

            var typedInstance = Expression.Convert(instanceParam, declaringType);

            Expression convertedValue = (propType.IsValueType && Nullable.GetUnderlyingType(propType) == null)
                ? Expression.Condition(
                    Expression.Equal(valueParam, Expression.Constant(null)),
                    Expression.Default(propType),
                    Expression.Convert(valueParam, propType))
                : Expression.Convert(valueParam, propType);

            var propertyAccess = Expression.Property(typedInstance, prop);
            var assign = Expression.Assign(propertyAccess, convertedValue);

            return Expression.Lambda<Action<object, object>>(assign, instanceParam, valueParam).Compile();
        });

    public static Func<object> GetOrCreateActivator(Type type)
        => Activators.GetOrAdd(type, static t =>
        {
            var ctor = t.GetConstructor(Type.EmptyTypes);
            if (ctor == null)
                return () => Activator.CreateInstance(t);

            var newExpr = Expression.New(ctor);
            var convertExpr = Expression.Convert(newExpr, typeof(object));
            return Expression.Lambda<Func<object>>(convertExpr).Compile();
        });

    public static Action<object, object> GetOrCreateListAdd(Type listType, Type itemType)
        => ListAdders.GetOrAdd((listType, itemType), static key =>
        {
            var addMethod = key.CollectionType.GetMethod("Add", [key.ItemType]);
            if (addMethod == null) return null;

            var targetParam = Expression.Parameter(typeof(object), "target");
            var itemParam = Expression.Parameter(typeof(object), "item");

            var call = Expression.Call(
                Expression.Convert(targetParam, key.CollectionType),
                addMethod,
                Expression.Convert(itemParam, key.ItemType));

            return Expression.Lambda<Action<object, object>>(call, targetParam, itemParam).Compile();
        });

    public static Action<object, string, object> GetOrCreateDictionaryAdd(Type dictionaryType, Type valueType)
        => DictionaryAdders.GetOrAdd((dictionaryType, valueType), static key =>
        {
            var addMethod = key.DictionaryType.GetMethod("Add", [typeof(string), key.ValueType]);
            if (addMethod == null) return null;

            var targetParam = Expression.Parameter(typeof(object), "target");
            var keyParam = Expression.Parameter(typeof(string), "key");
            var valueParam = Expression.Parameter(typeof(object), "value");

            var call = Expression.Call(
                Expression.Convert(targetParam, key.DictionaryType),
                addMethod,
                keyParam,
                Expression.Convert(valueParam, key.ValueType));

            return Expression.Lambda<Action<object, string, object>>(call, targetParam, keyParam, valueParam).Compile();
        });
}