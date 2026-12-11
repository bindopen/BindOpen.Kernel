using BindOpen.Data.Fluent;
using BindOpen.Data.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Data.Objects;

/// <summary>
/// This class specifies the data value filter.
/// </summary>
public class BdoMerger : BdoObject, IBdoMerger
{
    /// <summary>
    /// Instantiates a new instance of the <see cref="BdoMerger"/> class.
    /// </summary>
    public BdoMerger()
    {
    }

    /// <summary>
    /// Gets the key identifying this instance.
    /// </summary>
    public string Key() => Identifier;

    /// <summary>
    /// Gets or sets the unique identifier of this instance.
    /// </summary>
    public string Identifier { get; set; }

    /// <summary>
    /// The added values of this instance.
    /// </summary>
    /// <remarks>If empty then all the values are added.</remarks>
    public IList<string> AddedValues { get; set; }

    /// <summary>
    /// The removed values of this instance.
    /// </summary>
    /// <remarks>If empty then no value is removed.</remarks>
    public IList<string> RemovedValues { get; set; }

    /// <summary>
    /// Gets the values allowed by this instance.
    /// </summary>
    /// <returns>Returns all the values allowed by this instance.</returns>
    public IList<string> ToList()
    {
        return new List<string>().Merge(this)?.ToList();
    }

    /// <summary>
    /// Gets the values allowed by this instance as an array.
    /// </summary>
    /// <returns>Returns all the values allowed by this instance.</returns>
    public string[] ToArray()
    {
        return [.. ToList()];
    }

    /// <summary>
    /// Indicates whether the value is allowed by this instance.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <returns>Returns <see langword="true"/> if the specified value is allowed by this instance; otherwise, <see langword="false"/>.</returns>
    public bool Contains(string value)
    {
        return new List<string>().Contains(value, this);
    }

    /// <summary>
    /// Repairs and deduplicates this instance against a reference list of values.
    /// </summary>
    /// <param name="allValues">All the values to consider.</param>
    public void UpdateFromAll(List<string> allValues = null)
    {
        AddedValues = AddedValues?
            .Where(p => allValues?.Any(q => p.BdoKeyEquals(q)) != true)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        RemovedValues = RemovedValues?
            .Where(p => allValues?.Any(q => p.BdoKeyEquals(q)) != true)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>
    /// Clones this instance.
    /// </summary>
    /// <returns>Returns a cloned instance.</returns>
    public override object Clone()
    {
        var obj = new BdoMerger()
        {
            Identifier = Identifier,
            AddedValues = AddedValues != null ? [.. AddedValues] : null,
            RemovedValues = RemovedValues != null ? [.. RemovedValues] : null,
        };

        return obj;
    }
}