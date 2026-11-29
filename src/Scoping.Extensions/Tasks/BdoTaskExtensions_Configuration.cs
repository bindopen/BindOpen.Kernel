using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Scoping;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Meta;

/// <summary>
/// This class represents an application 
/// </summary>
public static class BdoTaskExtensions_Configuration
{
    // Get

    /// <summary>
    /// Gets the properties from the specified set.
    /// </summary>
    /// <param name="set">The set to consider.</param>
    /// <returns>Returns the properties from the set.</returns>
    public static ITBdoSet<IBdoMetaData> Properties(this IBdoMetaSet set)
        => BdoData.NewSet(set?.Where(q => q.IsProperty())?.ToArray());

    /// <summary>
    /// Gets the inputs from the specified set.
    /// </summary>
    /// <param name="set">The set to consider.</param>
    /// <returns>Returns the inputs from the set.</returns>
    public static ITBdoSet<IBdoMetaData> Inputs(this IBdoMetaSet set)
        => BdoData.NewSet(set?.Where(q => q.IsInput())?.ToArray());

    /// <summary>
    /// Gets the outputs from the specified set.
    /// </summary>
    /// <param name="set">The set to consider.</param>
    /// <returns>Returns the outputs from the set.</returns>
    public static ITBdoSet<IBdoMetaData> Outputs(this IBdoMetaSet set)
        => BdoData.NewSet(set?.Where(q => q.IsOutput())?.ToArray());

    // Is

    /// <summary>
    /// Determines whether the specified metadata is a property.
    /// </summary>
    /// <param name="meta">The metadata to consider.</param>
    /// <returns>Returns <c>true</c> if the metadata is a property; otherwise <c>false</c>.</returns>
    public static bool IsProperty(this IBdoMetaData meta)
        => meta.OfGroup(null);

    /// <summary>
    /// Determines whether the specified metadata is an input.
    /// </summary>
    /// <param name="meta">The metadata to consider.</param>
    /// <returns>Returns <c>true</c> if the metadata is an input; otherwise <c>false</c>.</returns>
    public static bool IsInput(this IBdoMetaData meta)
        => meta.OfGroup(IBdoTaskExtensions.__Token_Input);

    /// <summary>
    /// Determines whether the specified metadata is an output.
    /// </summary>
    /// <param name="meta">The metadata to consider.</param>
    /// <returns>Returns <c>true</c> if the metadata is an output; otherwise <c>false</c>.</returns>
    public static bool IsOutput(this IBdoMetaData meta)
        => meta.OfGroup(IBdoTaskExtensions.__Token_Output);

    // As

    /// <summary>
    /// Sets the specified metadata as a property.
    /// </summary>
    /// <param name="meta">The metadata to consider.</param>
    /// <returns>Returns the metadata set as a property.</returns>
    public static IBdoMetaData AsProperty(
        this IBdoMetaData meta)
    {
        meta?.WithGroupId(null);

        return meta;
    }

    /// <summary>
    /// Sets the specified metadata as an input.
    /// </summary>
    /// <param name="meta">The metadata to consider.</param>
    /// <returns>Returns the metadata set as an input.</returns>
    public static IBdoMetaData AsInput(
        this IBdoMetaData meta)
    {
        meta?.WithGroupId(IBdoTaskExtensions.__Token_Input);

        return meta;
    }

    /// <summary>
    /// Sets the specified metadata as an output.
    /// </summary>
    /// <param name="meta">The metadata to consider.</param>
    /// <returns>Returns the metadata set as an output.</returns>
    public static IBdoMetaData AsOutput(
        this IBdoMetaData meta)
    {
        meta?.WithGroupId(IBdoTaskExtensions.__Token_Output);

        return meta;
    }

    // Properties

    /// <summary>
    /// Replaces the properties of the specified object with the specified properties.
    /// </summary>
    /// <typeparam name="T">The type of the object to consider.</typeparam>
    /// <param name="obj">The object to consider.</param>
    /// <param name="props">The properties to set.</param>
    /// <returns>Returns the object with the properties replaced.</returns>
    public static T WithProperties<T>(
        this T obj,
        params IBdoMetaData[] props)
        where T : IBdoMetaObject
    {
        if (obj != null)
        {
            obj.Remove(q => q.OfGroup(null));
            obj.AddProperties(props);
        }

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance.
    /// </summary>
    /// <param name="pairs">The value to add.</param>
    public static T WithProperties<T>(
        this T obj,
        params KeyValuePair<string, object>[] pairs)
        where T : IBdoMetaObject
    {
        obj?.WithProperties(pairs?.Select(q => BdoData.NewMeta(q.Key, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T WithProperties<T>(
        this T obj,
        params (string Name, object Value)[] pairs)
        where T : IBdoMetaObject
    {
        obj?.WithProperties(pairs?.Select(q => BdoData.NewMeta(q.Name, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T WithProperties<T>(
        this T obj,
        params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : IBdoMetaObject
    {
        obj?.WithProperties(pairs?.Select(q => BdoData.NewMeta(q.Name, q.ValueType, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds the specified properties to the specified object.
    /// </summary>
    /// <typeparam name="T">The type of the object to consider.</typeparam>
    /// <param name="obj">The object to consider.</param>
    /// <param name="props">The properties to add.</param>
    /// <returns>Returns the object with the properties added.</returns>
    public static T AddProperties<T>(
        this T obj,
        params IBdoMetaData[] props)
        where T : IBdoMetaObject
    {
        if (obj != null)
        {

            Array.ForEach(props, q => { q.AsProperty(); });
            obj.AddItems(props);
        }

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance.
    /// </summary>
    /// <param name="pairs">The value to add.</param>
    public static T AddProperties<T>(
        this T obj,
        params KeyValuePair<string, object>[] pairs)
        where T : IBdoMetaObject
    {
        obj?.AddProperties(pairs?.Select(q => BdoData.NewMeta(q.Key, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T AddProperties<T>(
        this T obj,
        params (string Name, object Value)[] pairs)
        where T : IBdoMetaObject
    {
        obj?.AddProperties(pairs?.Select(q => BdoData.NewMeta(q.Name, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T AddProperties<T>(
        this T obj,
        params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : IBdoMetaObject
    {
        obj?.AddProperties(pairs?.Select(q => BdoData.NewMeta(q.Name, q.ValueType, q.Value)).ToArray());

        return obj;
    }

    // Inputs

    /// <summary>
    /// Replaces the inputs of the specified object with the specified inputs.
    /// </summary>
    /// <typeparam name="T">The type of the object to consider.</typeparam>
    /// <param name="obj">The object to consider.</param>
    /// <param name="inputs">The inputs to set.</param>
    /// <returns>Returns the object with the inputs replaced.</returns>
    public static T WithInputs<T>(
        this T obj,
        params IBdoMetaData[] inputs)
        where T : IBdoMetaObject
    {
        if (obj != null)
        {
            obj.Remove(q => q.OfGroup(IBdoTaskExtensions.__Token_Input));
            obj.AddInputs(inputs);
        }

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance.
    /// </summary>
    /// <param name="pairs">The value to add.</param>
    public static T WithInputs<T>(
        this T obj,
        params KeyValuePair<string, object>[] pairs)
        where T : IBdoMetaObject
    {
        obj?.WithInputs(pairs?.Select(q => BdoData.NewMeta(q.Key, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T WithInputs<T>(
        this T obj,
        params (string Name, object Value)[] pairs)
        where T : IBdoMetaObject
    {
        obj?.WithInputs(pairs?.Select(q => BdoData.NewMeta(q.Name, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T WithInputs<T>(
        this T obj,
        params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : IBdoMetaObject
    {
        obj?.WithInputs(pairs?.Select(q => BdoData.NewMeta(q.Name, q.ValueType, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds the specified inputs to the specified object.
    /// </summary>
    /// <typeparam name="T">The type of the object to consider.</typeparam>
    /// <param name="obj">The object to consider.</param>
    /// <param name="inputs">The inputs to add.</param>
    /// <returns>Returns the object with the inputs added.</returns>
    public static T AddInputs<T>(
        this T obj,
        params IBdoMetaData[] inputs)
        where T : IBdoMetaObject
    {
        if (obj != null)
        {

            Array.ForEach(inputs, q => { q.AsInput(); });
            obj.AddItems(inputs);
        }

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance.
    /// </summary>
    /// <param name="pairs">The value to add.</param>
    public static T AddInputs<T>(
        this T obj,
        params KeyValuePair<string, object>[] pairs)
        where T : IBdoMetaObject
    {
        obj?.AddInputs(pairs?.Select(q => BdoData.NewMeta(q.Key, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T AddInputs<T>(
        this T obj,
        params (string Name, object Value)[] pairs)
        where T : IBdoMetaObject
    {
        obj?.AddInputs(pairs?.Select(q => BdoData.NewMeta(q.Name, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T AddInputs<T>(
        this T obj,
        params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : IBdoMetaObject
    {
        obj?.AddInputs(pairs?.Select(q => BdoData.NewMeta(q.Name, q.ValueType, q.Value)).ToArray());

        return obj;
    }

    // Outputs

    /// <summary>
    /// Replaces the outputs of the specified object with the specified outputs.
    /// </summary>
    /// <typeparam name="T">The type of the object to consider.</typeparam>
    /// <param name="obj">The object to consider.</param>
    /// <param name="outputs">The outputs to set.</param>
    /// <returns>Returns the object with the outputs replaced.</returns>
    public static T WithOutputs<T>(
        this T obj,
        params IBdoMetaData[] outputs)
        where T : IBdoMetaObject
    {
        if (obj != null)
        {
            obj.Remove(q => q.OfGroup(IBdoTaskExtensions.__Token_Output));
            obj.AddOutputs(outputs);
        }

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance.
    /// </summary>
    /// <param name="pairs">The value to add.</param>
    public static T WithOutputs<T>(
        this T obj,
        params KeyValuePair<string, object>[] pairs)
        where T : IBdoMetaObject
    {
        obj?.WithOutputs(pairs?.Select(q => BdoData.NewMeta(q.Key, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T WithOutputs<T>(
        this T obj,
        params (string Name, object Value)[] pairs)
        where T : IBdoMetaObject
    {
        obj?.WithOutputs(pairs?.Select(q => BdoData.NewMeta(q.Name, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T WithOutputs<T>(
        this T obj,
        params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : IBdoMetaObject
    {
        obj?.WithOutputs(pairs?.Select(q => BdoData.NewMeta(q.Name, q.ValueType, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds the specified outputs to the specified object.
    /// </summary>
    /// <typeparam name="T">The type of the object to consider.</typeparam>
    /// <param name="obj">The object to consider.</param>
    /// <param name="outputs">The outputs to add.</param>
    /// <returns>Returns the object with the outputs added.</returns>
    public static T AddOutputs<T>(
        this T obj,
        params IBdoMetaData[] outputs)
        where T : IBdoMetaObject
    {
        if (obj != null)
        {
            Array.ForEach(outputs, q => { q.AsOutput(); });
            obj.AddItems(outputs);
        }

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance.
    /// </summary>
    /// <param name="pairs">The value to add.</param>
    public static T AddOutputs<T>(
        this T obj,
        params KeyValuePair<string, object>[] pairs)
        where T : IBdoMetaObject
    {
        obj?.AddOutputs(pairs?.Select(q => BdoData.NewMeta(q.Key, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T AddOutputs<T>(
        this T obj,
        params (string Name, object Value)[] pairs)
        where T : IBdoMetaObject
    {
        obj?.AddOutputs(pairs?.Select(q => BdoData.NewMeta(q.Name, q.Value)).ToArray());

        return obj;
    }

    /// <summary>
    /// Adds a new value to this instance with the specified key and text.
    /// </summary>
    /// <param name="text">The text to consider.</param>
    /// <returns>Returns the added data key value.</returns>
    public static T AddOutputs<T>(
        this T obj,
        params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : IBdoMetaObject
    {
        obj?.AddOutputs(pairs?.Select(q => BdoData.NewMeta(q.Name, q.ValueType, q.Value)).ToArray());

        return obj;
    }
}
