using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Scoping.Tasks;

/// <summary>
/// Provides extension methods for defining task property, input, and output schemas on <see cref="IBdoSchema"/>.
/// </summary>
public static class BdoTaskExtensions_Definition
{
    // Get ---------------------------------------------

    /// <summary>
    /// Gets the properties from the specified set.
    /// </summary>
    /// <param name="set">The schema set to query.</param>
    /// <returns>A new set containing only the property entries.</returns>
    public static IBdoSet<IBdoSchema> Properties(this IBdoSet<IBdoSchema> set)
        => BdoData.NewItemSet(set?.Where(static q => q.IsProperty()).ToArray());

    /// <summary>
    /// Gets the inputs from the specified set.
    /// </summary>
    /// <param name="set">The schema set to query.</param>
    /// <returns>A new set containing only the input entries.</returns>
    public static IBdoSet<IBdoSchema> Inputs(this IBdoSet<IBdoSchema> set)
        => BdoData.NewItemSet(set?.Where(static q => q.IsInput()).ToArray());

    /// <summary>
    /// Gets the outputs from the specified set.
    /// </summary>
    /// <param name="set">The schema set to query.</param>
    /// <returns>A new set containing only the output entries.</returns>
    public static IBdoSet<IBdoSchema> Outputs(this IBdoSet<IBdoSchema> set)
        => BdoData.NewItemSet(set?.Where(static q => q.IsOutput()).ToArray());

    // Is ----------------------------------------------

    /// <summary>
    /// Determines whether the specified schema is a property.
    /// </summary>
    /// <param name="schema">The schema entry to check.</param>
    /// <returns>true if the schema is a property; otherwise, false.</returns>
    public static bool IsProperty(this IBdoSchema schema)
        => schema != null && schema.OfGroup(null);

    /// <summary>
    /// Determines whether the specified schema is an input.
    /// </summary>
    /// <param name="schema">The schema entry to check.</param>
    /// <returns>true if the schema is an input; otherwise, false.</returns>
    public static bool IsInput(this IBdoSchema schema)
        => schema != null && schema.OfGroup(IBdoTaskExtensions.__Token_Input);

    /// <summary>
    /// Determines whether the specified schema is an output.
    /// </summary>
    /// <param name="schema">The schema entry to check.</param>
    /// <returns>true if the schema is an output; otherwise, false.</returns>
    public static bool IsOutput(this IBdoSchema schema)
        => schema != null && schema.OfGroup(IBdoTaskExtensions.__Token_Output);

    // As ----------------------------------------------

    /// <summary>
    /// Sets the specified schema as a property.
    /// </summary>
    /// <param name="schema">The schema entry to configure.</param>
    /// <returns>The specified schema after the operation.</returns>
    public static IBdoSchema AsProperty(this IBdoSchema schema)
    {
        schema?.WithGroupId(null);
        return schema;
    }

    /// <summary>
    /// Sets the specified schema as an input.
    /// </summary>
    /// <param name="schema">The schema entry to configure.</param>
    /// <returns>The specified schema after the operation.</returns>
    public static IBdoSchema AsInput(this IBdoSchema schema)
    {
        schema?.WithGroupId(IBdoTaskExtensions.__Token_Input);
        return schema;
    }

    /// <summary>
    /// Sets the specified schema as an output.
    /// </summary>
    /// <param name="schema">The schema entry to configure.</param>
    /// <returns>The specified schema after the operation.</returns>
    public static IBdoSchema AsOutput(this IBdoSchema schema)
    {
        schema?.WithGroupId(IBdoTaskExtensions.__Token_Output);
        return schema;
    }

    // Properties --------------------------------------

    /// <summary>
    /// Replaces the properties of the specified set with the specified properties.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="props">The property schema entries to apply.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithProperties<T>(
        this T set,
        params IBdoSchema[] props)
        where T : IBdoSchema
    {
        if (set != null)
        {
            set.RemoveChildren(static q => q.OfGroup(null));
            set.AddProperties(props);
        }

        return set;
    }

    /// <summary>
    /// Replaces the properties of the specified set with the specified name-type pairs.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type pairs to apply as properties.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithProperties<T>(
        this T set,
        params (string Name, DataValueTypes ValueType)[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.WithProperties(ToSchemaArray(pairs));

    /// <summary>
    /// Replaces the properties of the specified set with the specified key-type pairs.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type pairs to apply as properties.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithProperties<T>(
        this T set,
        params KeyValuePair<string, DataValueTypes>[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.WithProperties(ToSchemaArray(pairs));

    /// <summary>
    /// Replaces the properties of the specified set with the specified name-type-default pairs.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type/default pairs to apply as properties.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithProperties<T>(
        this T set,
        params (string Name, DataValueTypes ValueType, object DefaultData)[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.WithProperties(ToSchemaArray(pairs));

    /// <summary>
    /// Adds the specified properties to the specified set.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="props">The property schema entries to add.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddProperties<T>(
        this T set,
        params IBdoSchema[] props)
        where T : IBdoSchema
    {
        if (set != null && props is { Length: > 0 })
        {
            for (int i = 0; i < props.Length; i++)
            {
                props[i]?.AsProperty();
            }
            set.AddChildren(props);
        }

        return set;
    }

    /// <summary>
    /// Adds the specified name-type pairs as properties to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type pairs to add as properties.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddProperties<T>(
        this T set,
        params (string Name, DataValueTypes ValueType)[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.AddProperties(ToSchemaArray(pairs));

    /// <summary>
    /// Adds the specified key-type pairs as properties to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type pairs to add as properties.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddProperties<T>(
        this T set,
        params KeyValuePair<string, DataValueTypes>[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.AddProperties(ToSchemaArray(pairs));

    /// <summary>
    /// Adds the specified name-type-default pairs as properties to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type/default pairs to add as properties.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddProperties<T>(
        this T set,
        params (string Name, DataValueTypes ValueType, object DefaultData)[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.AddProperties(ToSchemaArray(pairs));

    // Inputs ------------------------------------------

    /// <summary>
    /// Replaces the inputs of the specified set with the specified inputs.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="inputs">The input schema entries to apply.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithInputs<T>(
        this T set,
        params IBdoSchema[] inputs)
        where T : IBdoSchema
    {
        if (set != null)
        {
            set.RemoveChildren(static q => q.OfGroup(IBdoTaskExtensions.__Token_Input));
            set.AddInputs(inputs);
        }

        return set;
    }

    /// <summary>
    /// Replaces the inputs of the specified set with the specified name-type pairs.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type pairs to apply as inputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithInputs<T>(
        this T set,
        params (string Name, DataValueTypes ValueType)[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.WithInputs(ToSchemaArray(pairs));

    /// <summary>
    /// Replaces the inputs of the specified set with the specified key-type pairs.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type pairs to apply as inputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithInputs<T>(
        this T set,
        params KeyValuePair<string, DataValueTypes>[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.WithInputs(ToSchemaArray(pairs));

    /// <summary>
    /// Replaces the inputs of the specified set with the specified name-type-default pairs.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type/default pairs to apply as inputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithInputs<T>(
        this T set,
        params (string Name, DataValueTypes ValueType, object DefaultData)[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.WithInputs(ToSchemaArray(pairs));

    /// <summary>
    /// Adds the specified inputs to the specified set.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="inputs">The input schema entries to add.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddInputs<T>(
        this T set,
        params IBdoSchema[] inputs)
        where T : IBdoSchema
    {
        if (set != null && inputs is { Length: > 0 })
        {
            for (int i = 0; i < inputs.Length; i++)
            {
                inputs[i]?.AsInput();
            }
            set.AddChildren(inputs);
        }

        return set;
    }

    /// <summary>
    /// Adds the specified name-type pairs as inputs to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type pairs to add as inputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddInputs<T>(
        this T set,
        params (string Name, DataValueTypes ValueType)[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.AddInputs(ToSchemaArray(pairs));

    /// <summary>
    /// Adds the specified key-type pairs as inputs to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type pairs to add as inputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddInputs<T>(
        this T set,
        params KeyValuePair<string, DataValueTypes>[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.AddInputs(ToSchemaArray(pairs));

    /// <summary>
    /// Adds the specified name-type-default pairs as inputs to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type/default pairs to add as inputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddInputs<T>(
        this T set,
        params (string Name, DataValueTypes ValueType, object DefaultData)[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.AddInputs(ToSchemaArray(pairs));

    // Outputs -----------------------------------------

    /// <summary>
    /// Replaces the outputs of the specified set with the specified outputs.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="outputs">The output schema entries to apply.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithOutputs<T>(
        this T set,
        params IBdoSchema[] outputs)
        where T : IBdoSchema
    {
        if (set != null)
        {
            set.RemoveChildren(static q => q.OfGroup(IBdoTaskExtensions.__Token_Output));
            set.AddOutputs(outputs);
        }

        return set;
    }

    /// <summary>
    /// Replaces the outputs of the specified set with the specified name-type pairs.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type pairs to apply as outputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithOutputs<T>(
        this T set,
        params (string Name, DataValueTypes ValueType)[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.WithOutputs(ToSchemaArray(pairs));

    /// <summary>
    /// Replaces the outputs of the specified set with the specified key-type pairs.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type pairs to apply as outputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithOutputs<T>(
        this T set,
        params KeyValuePair<string, DataValueTypes>[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.WithOutputs(ToSchemaArray(pairs));

    /// <summary>
    /// Replaces the outputs of the specified set with the specified name-type-default pairs.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type/default pairs to apply as outputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithOutputs<T>(
        this T set,
        params (string Name, DataValueTypes ValueType, object DefaultData)[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.WithOutputs(ToSchemaArray(pairs));

    /// <summary>
    /// Adds the specified outputs to the specified set.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="outputs">The output schema entries to add.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddOutputs<T>(
        this T set,
        params IBdoSchema[] outputs)
        where T : IBdoSchema
    {
        if (set != null && outputs is { Length: > 0 })
        {
            for (int i = 0; i < outputs.Length; i++)
            {
                outputs[i]?.AsOutput();
            }
            set.AddChildren(outputs);
        }

        return set;
    }

    /// <summary>
    /// Adds the specified name-type pairs as outputs to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type pairs to add as outputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddOutputs<T>(
        this T set,
        params (string Name, DataValueTypes ValueType)[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.AddOutputs(ToSchemaArray(pairs));

    /// <summary>
    /// Adds the specified key-type pairs as outputs to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type pairs to add as outputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddOutputs<T>(
        this T set,
        params KeyValuePair<string, DataValueTypes>[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.AddOutputs(ToSchemaArray(pairs));

    /// <summary>
    /// Adds the specified name-type-default pairs as outputs to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the schema entry to configure, constrained to <see cref="IBdoSchema"/>.</typeparam>
    /// <param name="set">The schema set to configure.</param>
    /// <param name="pairs">The name/type/default pairs to add as outputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddOutputs<T>(
        this T set,
        params (string Name, DataValueTypes ValueType, object DefaultData)[] pairs)
        where T : IBdoSchema
        => set == null ? set : set.AddOutputs(ToSchemaArray(pairs));

    // Internal Conversion Helpers ---------------------

    private static IBdoSchema[] ToSchemaArray((string Name, DataValueTypes ValueType)[] pairs)
    {
        if (pairs is not { Length: > 0 }) return null;

        var items = new IBdoSchema[pairs.Length];
        for (int i = 0; i < pairs.Length; i++)
        {
            items[i] = BdoData.NewSchema(pairs[i].Name, pairs[i].ValueType);
        }
        return items;
    }

    private static IBdoSchema[] ToSchemaArray(KeyValuePair<string, DataValueTypes>[] pairs)
    {
        if (pairs is not { Length: > 0 }) return null;

        var items = new IBdoSchema[pairs.Length];
        for (int i = 0; i < pairs.Length; i++)
        {
            items[i] = BdoData.NewSchema(pairs[i].Key, pairs[i].Value);
        }
        return items;
    }

    private static IBdoSchema[] ToSchemaArray((string Name, DataValueTypes ValueType, object DefaultData)[] pairs)
    {
        if (pairs is not { Length: > 0 }) return null;

        var items = new IBdoSchema[pairs.Length];
        for (int i = 0; i < pairs.Length; i++)
        {
            items[i] = BdoData.NewSchema(pairs[i].Name, pairs[i].ValueType, pairs[i].DefaultData);
        }
        return items;
    }
}