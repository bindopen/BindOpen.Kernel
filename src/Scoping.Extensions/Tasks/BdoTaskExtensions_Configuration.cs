using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Scoping.Tasks;

/// <summary>
/// Provides extension methods for configuring task properties, inputs, and outputs on <see cref="IBdoMetaSet"/>.
/// </summary>
public static class BdoTaskExtensions_Configuration
{
    // Get ---------------------------------------------

    /// <summary>
    /// Gets the properties from the specified set.
    /// </summary>
    /// <param name="set">The metadata set to read properties from.</param>
    /// <returns>A new set containing only the property entries of the specified set, or an empty set when it is <see langword="null"/>.</returns>
    public static IBdoSet<IBdoMetaData> Properties(this IBdoMetaSet set)
        => BdoData.NewSet(set?.Where(static q => q.IsProperty()).ToArray());

    /// <summary>
    /// Gets the inputs from the specified set.
    /// </summary>
    /// <param name="set">The metadata set to read inputs from.</param>
    /// <returns>A new set containing only the input entries of the specified set, or an empty set when it is <see langword="null"/>.</returns>
    public static IBdoSet<IBdoMetaData> Inputs(this IBdoMetaSet set)
        => BdoData.NewSet(set?.Where(static q => q.IsInput()).ToArray());

    /// <summary>
    /// Gets the outputs from the specified set.
    /// </summary>
    /// <param name="set">The metadata set to read outputs from.</param>
    /// <returns>A new set containing only the output entries of the specified set, or an empty set when it is <see langword="null"/>.</returns>
    public static IBdoSet<IBdoMetaData> Outputs(this IBdoMetaSet set)
        => BdoData.NewSet(set?.Where(static q => q.IsOutput()).ToArray());

    // Is ----------------------------------------------

    /// <summary>
    /// Determines whether the specified metadata is a property.
    /// </summary>
    /// <param name="meta">The metadata entry to inspect.</param>
    /// <returns><see langword="true"/> when the entry is a property; otherwise <see langword="false"/>.</returns>
    public static bool IsProperty(this IBdoMetaData meta)
        => meta != null && meta.OfGroup(null);

    /// <summary>
    /// Determines whether the specified metadata is an input.
    /// </summary>
    /// <param name="meta">The metadata entry to inspect.</param>
    /// <returns><see langword="true"/> when the entry is an input; otherwise <see langword="false"/>.</returns>
    public static bool IsInput(this IBdoMetaData meta)
        => meta != null && meta.OfGroup(IBdoTaskExtensions.__Token_Input);

    /// <summary>
    /// Determines whether the specified metadata is an output.
    /// </summary>
    /// <param name="meta">The metadata entry to inspect.</param>
    /// <returns><see langword="true"/> when the entry is an output; otherwise <see langword="false"/>.</returns>
    public static bool IsOutput(this IBdoMetaData meta)
        => meta != null && meta.OfGroup(IBdoTaskExtensions.__Token_Output);

    // As ----------------------------------------------

    /// <summary>
    /// Sets the specified metadata as a property.
    /// </summary>
    /// <param name="meta">The metadata entry to mark as a property.</param>
    /// <returns>The same entry, now marked as a property.</returns>
    public static IBdoMetaData AsProperty(this IBdoMetaData meta)
    {
        meta?.WithGroupId(null);
        return meta;
    }

    /// <summary>
    /// Sets the specified metadata as an input.
    /// </summary>
    /// <param name="meta">The metadata entry to mark as an input.</param>
    /// <returns>The same entry, now marked as an input.</returns>
    public static IBdoMetaData AsInput(this IBdoMetaData meta)
    {
        meta?.WithGroupId(IBdoTaskExtensions.__Token_Input);
        return meta;
    }

    /// <summary>
    /// Sets the specified metadata as an output.
    /// </summary>
    /// <param name="meta">The metadata entry to mark as an output.</param>
    /// <returns>The same entry, now marked as an output.</returns>
    public static IBdoMetaData AsOutput(this IBdoMetaData meta)
    {
        meta?.WithGroupId(IBdoTaskExtensions.__Token_Output);
        return meta;
    }

    // Properties --------------------------------------

    /// <summary>
    /// Replaces the properties of the specified object with the specified properties.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="props">The property entries to apply.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithProperties<T>(
        this T obj,
        params IBdoMetaData[] props)
        where T : IBdoMetaSet
    {
        if (obj != null)
        {
            obj.Remove(static q => q.OfGroup(null));
            obj.AddProperties(props);
        }

        return obj;
    }

    /// <summary>
    /// Replaces the properties of the specified object with the specified key-value pairs.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to apply as properties.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithProperties<T>(
        this T obj,
        params KeyValuePair<string, object>[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.WithProperties(ToMetaArray(pairs));

    /// <summary>
    /// Replaces the properties of the specified object with the specified name-value pairs.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to apply as properties.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithProperties<T>(
        this T obj,
        params (string Name, object Value)[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.WithProperties(ToMetaArray(pairs));

    /// <summary>
    /// Replaces the properties of the specified object with the specified typed name-value pairs.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to apply as properties.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithProperties<T>(
        this T obj,
        params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.WithProperties(ToMetaArray(pairs));

    /// <summary>
    /// Adds the specified properties to the specified object.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="props">The property entries to add.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddProperties<T>(
        this T obj,
        params IBdoMetaData[] props)
        where T : IBdoMetaSet
    {
        if (obj != null && props is { Length: > 0 })
        {
            for (int i = 0; i < props.Length; i++)
            {
                props[i]?.AsProperty();
            }
            obj.AddItems(props);
        }

        return obj;
    }

    /// <summary>
    /// Adds the specified key-value pairs as properties to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to add as properties.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddProperties<T>(
        this T obj,
        params KeyValuePair<string, object>[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.AddProperties(ToMetaArray(pairs));

    /// <summary>
    /// Adds the specified name-value pairs as properties to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to add as properties.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddProperties<T>(
        this T obj,
        params (string Name, object Value)[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.AddProperties(ToMetaArray(pairs));

    /// <summary>
    /// Adds the specified typed name-value pairs as properties to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to add as properties.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddProperties<T>(
        this T obj,
        params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.AddProperties(ToMetaArray(pairs));

    // Inputs ------------------------------------------

    /// <summary>
    /// Replaces the inputs of the specified object with the specified inputs.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="inputs">The input entries to apply.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithInputs<T>(
        this T obj,
        params IBdoMetaData[] inputs)
        where T : IBdoMetaSet
    {
        if (obj != null)
        {
            obj.Remove(static q => q.OfGroup(IBdoTaskExtensions.__Token_Input));
            obj.AddInputs(inputs);
        }

        return obj;
    }

    /// <summary>
    /// Replaces the inputs of the specified object with the specified key-value pairs.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to apply as inputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithInputs<T>(
        this T obj,
        params KeyValuePair<string, object>[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.WithInputs(ToMetaArray(pairs));

    /// <summary>
    /// Replaces the inputs of the specified object with the specified name-value pairs.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to apply as inputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithInputs<T>(
        this T obj,
        params (string Name, object Value)[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.WithInputs(ToMetaArray(pairs));

    /// <summary>
    /// Replaces the inputs of the specified object with the specified typed name-value pairs.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to apply as inputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithInputs<T>(
        this T obj,
        params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.WithInputs(ToMetaArray(pairs));

    /// <summary>
    /// Adds the specified inputs to the specified object.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="inputs">The input entries to add.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddInputs<T>(
        this T obj,
        params IBdoMetaData[] inputs)
        where T : IBdoMetaSet
    {
        if (obj != null && inputs is { Length: > 0 })
        {
            for (int i = 0; i < inputs.Length; i++)
            {
                inputs[i]?.AsInput();
            }
            obj.AddItems(inputs);
        }

        return obj;
    }

    /// <summary>
    /// Adds the specified key-value pairs as inputs to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to add as inputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddInputs<T>(
        this T obj,
        params KeyValuePair<string, object>[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.AddInputs(ToMetaArray(pairs));

    /// <summary>
    /// Adds the specified name-value pairs as inputs to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to add as inputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddInputs<T>(
        this T obj,
        params (string Name, object Value)[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.AddInputs(ToMetaArray(pairs));

    /// <summary>
    /// Adds the specified typed name-value pairs as inputs to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to add as inputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddInputs<T>(
        this T obj,
        params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.AddInputs(ToMetaArray(pairs));

    // Outputs -----------------------------------------

    /// <summary>
    /// Replaces the outputs of the specified object with the specified outputs.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="outputs">The output entries to apply.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithOutputs<T>(
        this T obj,
        params IBdoMetaData[] outputs)
        where T : IBdoMetaSet
    {
        if (obj != null)
        {
            obj.Remove(static q => q.OfGroup(IBdoTaskExtensions.__Token_Output));
            obj.AddOutputs(outputs);
        }

        return obj;
    }

    /// <summary>
    /// Replaces the outputs of the specified object with the specified key-value pairs.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to apply as outputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithOutputs<T>(
        this T obj,
        params KeyValuePair<string, object>[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.WithOutputs(ToMetaArray(pairs));

    /// <summary>
    /// Replaces the outputs of the specified object with the specified name-value pairs.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to apply as outputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithOutputs<T>(
        this T obj,
        params (string Name, object Value)[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.WithOutputs(ToMetaArray(pairs));

    /// <summary>
    /// Replaces the outputs of the specified object with the specified typed name-value pairs.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to apply as outputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T WithOutputs<T>(
        this T obj,
        params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.WithOutputs(ToMetaArray(pairs));

    /// <summary>
    /// Adds the specified outputs to the specified object.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="outputs">The output entries to add.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddOutputs<T>(
        this T obj,
        params IBdoMetaData[] outputs)
        where T : IBdoMetaSet
    {
        if (obj != null && outputs is { Length: > 0 })
        {
            for (int i = 0; i < outputs.Length; i++)
            {
                outputs[i]?.AsOutput();
            }
            obj.AddItems(outputs);
        }

        return obj;
    }

    /// <summary>
    /// Adds the specified key-value pairs as outputs to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to add as outputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddOutputs<T>(
        this T obj,
        params KeyValuePair<string, object>[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.AddOutputs(ToMetaArray(pairs));

    /// <summary>
    /// Adds the specified name-value pairs as outputs to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to add as outputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddOutputs<T>(
        this T obj,
        params (string Name, object Value)[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.AddOutputs(ToMetaArray(pairs));

    /// <summary>
    /// Adds the specified typed name-value pairs as outputs to this instance.
    /// </summary>
    /// <typeparam name="T">The type of the metadata set to configure, constrained to <see cref="IBdoMetaSet"/>.</typeparam>
    /// <param name="obj">The metadata set to configure.</param>
    /// <param name="pairs">The name/value pairs to add as outputs.</param>
    /// <returns>The specified set after the operation.</returns>
    public static T AddOutputs<T>(
        this T obj,
        params (string Name, DataValueTypes ValueType, object Value)[] pairs)
        where T : IBdoMetaSet
        => obj == null ? obj : obj.AddOutputs(ToMetaArray(pairs));

    // Internal Conversion Helpers ---------------------

    private static IBdoMetaData[] ToMetaArray(KeyValuePair<string, object>[] pairs)
    {
        if (pairs is not { Length: > 0 }) return null;

        var items = new IBdoMetaData[pairs.Length];
        for (int i = 0; i < pairs.Length; i++)
        {
            items[i] = BdoData.NewMeta(pairs[i].Key, pairs[i].Value);
        }
        return items;
    }

    private static IBdoMetaData[] ToMetaArray((string Name, object Value)[] pairs)
    {
        if (pairs is not { Length: > 0 }) return null;

        var items = new IBdoMetaData[pairs.Length];
        for (int i = 0; i < pairs.Length; i++)
        {
            items[i] = BdoData.NewMeta(pairs[i].Name, pairs[i].Value);
        }
        return items;
    }

    private static IBdoMetaData[] ToMetaArray((string Name, DataValueTypes ValueType, object Value)[] pairs)
    {
        if (pairs is not { Length: > 0 }) return null;

        var items = new IBdoMetaData[pairs.Length];
        for (int i = 0; i < pairs.Length; i++)
        {
            items[i] = BdoData.NewMeta(pairs[i].Name, pairs[i].ValueType, pairs[i].Value);
        }
        return items;
    }
}