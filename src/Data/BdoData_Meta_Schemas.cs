using BindOpen.Data.Meta;
using BindOpen.Data.Meta.Reflection;
using BindOpen.Data.Schema;
using System;
using System.Linq;

namespace BindOpen.Data;

/// <summary>
/// This static class provides methods to create element schemas.
/// </summary>
public static partial class BdoData
{
    // NewSchema

    /// <summary>
    /// Creates a data element of the specified kind.
    /// </summary>
    /// <param name="defaultData">The defaultData parameter.</param>
    /// <param name="name">The name to consider.</param>
    /// <param name="valueType">The value type to consider.</param>
    public static BdoSchema NewSchema(
        string name = null,
        DataValueTypes valueType = DataValueTypes.Any,
        object defaultData = null)
        => NewSchema<BdoSchema>(name, valueType, defaultData);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="name">The name of the schema, if any.</param>
    /// <param name="type">The type of the data item expected by the schema.</param>
    /// <returns>Returns the created schema.</returns>
    public static BdoSchema NewSchema(string name, Type type)
        => NewSchema<BdoSchema>(name, type);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="type">The type of the data item expected by the schema.</param>
    /// <returns>Returns the created schema.</returns>
    public static BdoSchema NewSchema(Type type)
        => NewSchema<BdoSchema>(null, type);

    // NewSchema<T>

    /// <summary>
    /// Creates a data element of the specified kind.
    /// </summary>
    /// <param name="defaultData">The defaultData parameter.</param>
    /// <param name="name">The name to consider.</param>
    /// <param name="valueType">The value type to consider.</param>
    public static T NewSchema<T>(
        string name = null,
        DataValueTypes valueType = DataValueTypes.Any,
        object defaultData = null)
        where T : IBdoSchema, new()
    {
        var schema = new T();
        schema.WithName(name)
            .WithDataType(valueType)
            .WithDefaultData(defaultData);

        return schema;
    }

    /// <summary>
    /// Creates a schema of the specified type.
    /// </summary>
    /// <typeparam name="T">The type of the schema to create.</typeparam>
    /// <param name="name">The name of the schema, if any.</param>
    /// <param name="type">The type of the data item expected by the schema.</param>
    /// <returns>Returns the created schema.</returns>
    public static T NewSchema<T>(
        string name,
        Type type)
        where T : IBdoSchema, new()
    {
        if (type == null) return default;

        var schema = NewSchema<T>(name)
            .WithDataType(type.GetValueType())
            .AsType(type);

        return schema;
    }

    /// <summary>
    /// Creates a schema of the specified type.
    /// </summary>
    /// <typeparam name="T">The type of the schema to create.</typeparam>
    /// <param name="type">The type of the data item expected by the schema.</param>
    public static T NewSchema<T>(
        Type type)
        where T : IBdoSchema, new()
        => NewSchema<T>(null, type);

    // with children

    /// <summary>
    /// Defines the parameters of this instance.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="specs">The parameters to consider.</param>
    /// <returns>Return this instance.</returns>
    public static BdoSchema NewSchema(
        string name,
        params IBdoSchema[] specs)
    {
        var list = NewSchema<BdoSchema>()
            .WithChildren(specs)
            .WithName(name);

        return list;
    }

    /// <summary>
    /// Defines the parameters of this instance.
    /// </summary>
    /// <param name="specs">The parameters to consider.</param>
    /// <returns>Return this instance.</returns>
    public static BdoSchema NewSchema(
        params IBdoSchema[] specs)
        => NewSchema(null, specs);

    /// <summary>
    /// Defines the parameters of this instance.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="pairs">The pairs to consider.</param>
    /// <returns>Return this instance.</returns>
    public static BdoSchema NewSchema(
        string name,
        params (string Name, DataValueTypes ValueType)[] pairs)
    {
        var schema = NewSchema(
            pairs.Select(q => NewSchema<BdoSchema>(q.Name, q.ValueType)).ToArray())
            .WithName(name);

        return schema;
    }

    /// <summary>
    /// Defines the parameters of this instance.
    /// </summary>
    /// <param name="pairs">The pairs to consider.</param>
    /// <returns>Return this instance.</returns>
    public static BdoSchema NewSchema(
        params (string Name, DataValueTypes ValueType)[] pairs)
        => NewSchema<BdoSchema>(pairs);

    // Static T creators -------------------------
    // with children

    /// <summary>
    /// Defines the parameters of this instance.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="specs">The parameters to consider.</param>
    /// <returns>Return this instance.</returns>
    public static T NewSchema<T>(
        string name,
        params IBdoSchema[] specs)
        where T : IBdoSchema, new()
    {
        var schema = NewSchema<T>()
            .WithChildren(specs)
            .WithName(name);

        return schema;
    }

    /// <summary>
    /// Defines the parameters of this instance.
    /// </summary>
    /// <param name="specs">The parameters to consider.</param>
    /// <returns>Return this instance.</returns>
    public static T NewSchema<T>(
        params IBdoSchema[] specs)
        where T : IBdoSchema, new()
        => NewSchema<T>(null, specs);

    /// <summary>
    /// Defines the parameters of this instance.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="pairs">The pairs to consider.</param>
    /// <returns>Return this instance.</returns>
    public static T NewSchema<T>(
        string name,
        params (string Name, DataValueTypes ValueType)[] pairs)
        where T : IBdoSchema, new()
    {
        var schema = NewSchema<T>()
            .WithChildren(pairs.Select(q => NewSchema<BdoSchema>(q.Name, q.ValueType)).Cast<IBdoSchema>().ToArray())
            .WithName(name);

        return schema;
    }

    /// <summary>
    /// Defines the parameters of this instance.
    /// </summary>
    /// <param name="pairs">The pairs to consider.</param>
    /// <returns>Return this instance.</returns>
    public static T NewSchema<T>(
        params (string Name, DataValueTypes ValueType)[] pairs)
        where T : IBdoSchema, new()
        => NewSchema<T>(null, pairs);

    // AsType

    /// <summary>
    /// Sets the data type of the schema.
    /// </summary>
    /// <typeparam name="T">The type of the schema.</typeparam>
    /// <param name="schema">The schema to consider.</param>
    /// <param name="type">The type of the data item expected by the schema.</param>
    public static T AsType<T>(
        this T schema,
        Type type)
        where T : IBdoSchema
    {
        if (schema != null)
        {
            if (type.IsArray)
            {
                schema.WithMaxDataItemNumber();
            }
        }
        return schema;
    }

    // From

    /// <summary>
    /// Creates a schema of the specified type.
    /// </summary>
    /// <typeparam name="T">The type of the data.</typeparam>
    /// <typeparam name="Q">The type of the schema to create.</typeparam>
    /// <param name="name">The name of the schema, if any.</param>
    /// <param name="onlyMetaAttributes">Defines if meta attributes are the only source of data.</param>
    public static Q NewSchemaFrom<T, Q>(
        string name = null,
        bool onlyMetaAttributes = true)
        where Q : IBdoSchema, new()
        => typeof(T).ToSpec<Q>(name, onlyMetaAttributes);

    /// <summary>
    /// Creates a schema of the specified type.
    /// </summary>
    /// <typeparam name="T">The type of the data.</typeparam>
    /// <param name="name">The name of the schema, if any.</param>
    /// <param name="onlyMetaAttributes">Defines if meta attributes are the only source of data.</param>
    public static IBdoSchema NewSchemaFrom<T>(
        string name = null,
        bool onlyMetaAttributes = true)
        => typeof(T).ToSpec(name, onlyMetaAttributes);
}
