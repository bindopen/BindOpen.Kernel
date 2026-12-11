using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Scoping.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Schema;

/// <summary>
/// This class represents an application 
/// </summary>
public static class BdoTaskExtensions_Definition
{
    // Get

    /// <summary>
    /// Gets the properties from the specified set.
    /// </summary>
    /// <param name="set">The set to consider.</param>
    /// <returns>Returns the properties from the set.</returns>
    public static IBdoSet<IBdoSchema> Properties(this IBdoSet<IBdoSchema> set)
        => BdoData.NewItemSet(set?.Where(q => q.IsProperty())?.ToArray());

    /// <summary>
    /// Gets the inputs from the specified set.
    /// </summary>
    /// <param name="set">The set to consider.</param>
    /// <returns>Returns the inputs from the set.</returns>
    public static IBdoSet<IBdoSchema> Inputs(this IBdoSet<IBdoSchema> set)
        => BdoData.NewItemSet(set?.Where(q => q.IsInput())?.ToArray());

    /// <summary>
    /// Gets the outputs from the specified set.
    /// </summary>
    /// <param name="set">The set to consider.</param>
    /// <returns>Returns the outputs from the set.</returns>
    public static IBdoSet<IBdoSchema> Outputs(this IBdoSet<IBdoSchema> set)
        => BdoData.NewItemSet(set?.Where(q => q.IsOutput())?.ToArray());

    // Is

    /// <summary>
    /// Determines whether the specified schema is a property.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <returns>Returns <c>true</c> if the schema is a property; otherwise <c>false</c>.</returns>
    public static bool IsProperty(this IBdoSchema schema)
        => schema.OfGroup(null);

    /// <summary>
    /// Determines whether the specified schema is an input.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <returns>Returns <c>true</c> if the schema is an input; otherwise <c>false</c>.</returns>
    public static bool IsInput(this IBdoSchema schema)
        => schema.OfGroup(IBdoTaskExtensions.__Token_Input);

    /// <summary>
    /// Determines whether the specified schema is an output.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <returns>Returns <c>true</c> if the schema is an output; otherwise <c>false</c>.</returns>
    public static bool IsOutput(this IBdoSchema schema)
        => schema.OfGroup(IBdoTaskExtensions.__Token_Output);

    // As

    /// <summary>
    /// Sets the specified schema as a property.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <returns>Returns the schema set as a property.</returns>
    public static IBdoSchema AsProperty(
        this IBdoSchema schema)
    {
        schema?.WithGroupId(null);

        return schema;
    }

    /// <summary>
    /// Sets the specified schema as an input.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <returns>Returns the schema set as an input.</returns>
    public static IBdoSchema AsInput(
        this IBdoSchema schema)
    {
        schema?.WithGroupId(IBdoTaskExtensions.__Token_Input);

        return schema;
    }

    /// <summary>
    /// Sets the specified schema as an output.
    /// </summary>
    /// <param name="schema">The schema to consider.</param>
    /// <returns>Returns the schema set as an output.</returns>
    public static IBdoSchema AsOutput(
        this IBdoSchema schema)
    {
        schema?.WithGroupId(IBdoTaskExtensions.__Token_Output);

        return schema;
    }

    // Properties

    /// <summary>
    /// Replaces the properties of the specified set with the specified properties.
    /// </summary>
    /// <typeparam name="T">The type of the set to consider.</typeparam>
    /// <param name="set">The set to consider.</param>
    /// <param name="props">The properties to set.</param>
    /// <returns>Returns the set with the properties replaced.</returns>
    public static T WithProperties<T>(
        this T set,
        params IBdoSchema[] props)
        where T : IBdoSchema
    {
        if (set != null)
        {
            set.RemoveChildren(q => q.OfGroup(null));
            set.AddProperties(props);
        }

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T WithProperties<T>(
        this T set,
        params (string Name, DataValueTypes ValueType)[] pairs)
        where T : IBdoSchema
    {
        set?.WithProperties(pairs?.Select(q => BdoData.NewSchema(q.Name, q.ValueType)).ToArray());

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance.
    /// </summary>
    /// <param name="pairs">The value to add.</param>
    public static T WithProperties<T>(
        this T set,
        params KeyValuePair<string, DataValueTypes>[] pairs)
        where T : IBdoSchema
    {
        set?.WithProperties(pairs?.Select(q => BdoData.NewSchema(q.Key, q.Value)).ToArray());

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T WithProperties<T>(
        this T set,
        params (string Name, DataValueTypes ValueType, object DefaultData)[] pairs)
        where T : IBdoSchema
    {
        set?.WithProperties(pairs?.Select(q => BdoData.NewSchema(q.Name, q.ValueType, q.DefaultData)).ToArray());

        return set;
    }

    /// <summary>
    /// Adds the specified properties to the specified set.
    /// </summary>
    /// <typeparam name="T">The type of the set to consider.</typeparam>
    /// <param name="set">The set to consider.</param>
    /// <param name="props">The properties to add.</param>
    /// <returns>Returns the set with the properties added.</returns>
    public static T AddProperties<T>(
        this T set,
        params IBdoSchema[] props)
        where T : IBdoSchema
    {
        if (set != null)
        {
            Array.ForEach(props, q => { q.AsProperty(); });
            set.AddChildren(props);
        }

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T AddProperties<T>(
        this T set,
        params (string Name, DataValueTypes ValueType)[] pairs)
        where T : IBdoSchema
    {
        set?.AddProperties(pairs?.Select(q => BdoData.NewSchema(q.Name, q.ValueType)).ToArray());

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance.
    /// </summary>
    /// <param name="pairs">The value to add.</param>
    public static T AddProperties<T>(
        this T set,
        params KeyValuePair<string, DataValueTypes>[] pairs)
        where T : IBdoSchema
    {
        set?.AddProperties(pairs?.Select(q => BdoData.NewSchema(q.Key, q.Value)).ToArray());

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T AddProperties<T>(
        this T set,
        params (string Name, DataValueTypes ValueType, object DefaultData)[] pairs)
        where T : IBdoSchema
    {
        set?.AddProperties(pairs?.Select(q => BdoData.NewSchema(q.Name, q.ValueType, q.DefaultData)).ToArray());

        return set;
    }

    // Inputs

    /// <summary>
    /// Replaces the inputs of the specified set with the specified inputs.
    /// </summary>
    /// <typeparam name="T">The type of the set to consider.</typeparam>
    /// <param name="set">The set to consider.</param>
    /// <param name="inputs">The inputs to set.</param>
    /// <returns>Returns the set with the inputs replaced.</returns>
    public static T WithInputs<T>(
        this T set,
        params IBdoSchema[] inputs)
        where T : IBdoSchema
    {
        if (set != null)
        {
            set.RemoveChildren(q => q.OfGroup(IBdoTaskExtensions.__Token_Input));
            set.AddInputs(inputs);
        }

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T WithInputs<T>(
        this T set,
        params (string Name, DataValueTypes ValueType)[] pairs)
        where T : IBdoSchema
    {
        set?.WithInputs(pairs?.Select(q => BdoData.NewSchema(q.Name, q.ValueType)).ToArray());

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance.
    /// </summary>
    /// <param name="pairs">The value to add.</param>
    public static T WithInputs<T>(
        this T set,
        params KeyValuePair<string, DataValueTypes>[] pairs)
        where T : IBdoSchema
    {
        set?.WithInputs(pairs?.Select(q => BdoData.NewSchema(q.Key, q.Value)).ToArray());

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T WithInputs<T>(
        this T set,
        params (string Name, DataValueTypes ValueType, object DefaultData)[] pairs)
        where T : IBdoSchema
    {
        set?.WithInputs(pairs?.Select(q => BdoData.NewSchema(q.Name, q.ValueType, q.DefaultData)).ToArray());

        return set;
    }

    /// <summary>
    /// Adds the specified inputs to the specified set.
    /// </summary>
    /// <typeparam name="T">The type of the set to consider.</typeparam>
    /// <param name="set">The set to consider.</param>
    /// <param name="inputs">The inputs to add.</param>
    /// <returns>Returns the set with the inputs added.</returns>
    public static T AddInputs<T>(
        this T set,
        params IBdoSchema[] inputs)
        where T : IBdoSchema
    {
        if (set != null)
        {

            Array.ForEach(inputs, q => { q.AsInput(); });
            set.AddChildren(inputs);
        }

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T AddInputs<T>(
        this T set,
        params (string Name, DataValueTypes ValueType)[] pairs)
        where T : IBdoSchema
    {
        set?.AddInputs(pairs?.Select(q => BdoData.NewSchema(q.Name, q.ValueType)).ToArray());

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance.
    /// </summary>
    /// <param name="pairs">The value to add.</param>
    public static T AddInputs<T>(
        this T set,
        params KeyValuePair<string, DataValueTypes>[] pairs)
        where T : IBdoSchema
    {
        set?.AddInputs(pairs?.Select(q => BdoData.NewSchema(q.Key, q.Value)).ToArray());

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T AddInputs<T>(
        this T set,
        params (string Name, DataValueTypes ValueType, object DefaultData)[] pairs)
        where T : IBdoSchema
    {
        set?.AddInputs(pairs?.Select(q => BdoData.NewSchema(q.Name, q.ValueType, q.DefaultData)).ToArray());

        return set;
    }

    // Outputs

    /// <summary>
    /// Replaces the outputs of the specified set with the specified outputs.
    /// </summary>
    /// <typeparam name="T">The type of the set to consider.</typeparam>
    /// <param name="set">The set to consider.</param>
    /// <param name="outputs">The outputs to set.</param>
    /// <returns>Returns the set with the outputs replaced.</returns>
    public static T WithOutputs<T>(
        this T set,
        params IBdoSchema[] outputs)
        where T : IBdoSchema
    {
        if (set != null)
        {
            set.RemoveChildren(q => q.OfGroup(IBdoTaskExtensions.__Token_Output));
            set.AddOutputs(outputs);
        }

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T WithOutputs<T>(
        this T set,
        params (string Name, DataValueTypes ValueType)[] pairs)
        where T : IBdoSchema
    {
        set?.WithOutputs(pairs?.Select(q => BdoData.NewSchema(q.Name, q.ValueType)).ToArray());

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance.
    /// </summary>
    /// <param name="pairs">The value to add.</param>
    public static T WithOutputs<T>(
        this T set,
        params KeyValuePair<string, DataValueTypes>[] pairs)
        where T : IBdoSchema
    {
        set?.WithOutputs(pairs?.Select(q => BdoData.NewSchema(q.Key, q.Value)).ToArray());

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T WithOutputs<T>(
        this T set,
        params (string Name, DataValueTypes ValueType, object DefaultData)[] pairs)
        where T : IBdoSchema
    {
        set?.WithOutputs(pairs?.Select(q => BdoData.NewSchema(q.Name, q.ValueType, q.DefaultData)).ToArray());

        return set;
    }

    /// <summary>
    /// Adds the specified outputs to the specified set.
    /// </summary>
    /// <typeparam name="T">The type of the set to consider.</typeparam>
    /// <param name="set">The set to consider.</param>
    /// <param name="outputs">The outputs to add.</param>
    /// <returns>Returns the set with the outputs added.</returns>
    public static T AddOutputs<T>(
        this T set,
        params IBdoSchema[] outputs)
        where T : IBdoSchema
    {
        if (set != null)
        {

            Array.ForEach(outputs, q => { q.AsOutput(); });
            set.AddChildren(outputs);
        }

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T AddOutputs<T>(
        this T set,
        params (string Name, DataValueTypes ValueType)[] pairs)
        where T : IBdoSchema
    {
        set?.AddOutputs(pairs?.Select(q => BdoData.NewSchema(q.Name, q.ValueType)).ToArray());

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance.
    /// </summary>
    /// <param name="pairs">The value to add.</param>
    public static T AddOutputs<T>(
        this T set,
        params KeyValuePair<string, DataValueTypes>[] pairs)
        where T : IBdoSchema
    {
        set?.AddOutputs(pairs?.Select(q => BdoData.NewSchema(q.Key, q.Value)).ToArray());

        return set;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T AddOutputs<T>(
        this T set,
        params (string Name, DataValueTypes ValueType, object DefaultData)[] pairs)
        where T : IBdoSchema
    {
        set?.AddOutputs(pairs?.Select(q => BdoData.NewSchema(q.Name, q.ValueType, q.DefaultData)).ToArray());

        return set;
    }
}
