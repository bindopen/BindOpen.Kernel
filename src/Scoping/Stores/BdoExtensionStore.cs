using BindOpen.Data.Objects;
using BindOpen.Scoping.Connectors;
using BindOpen.Scoping.Entities;
using BindOpen.Scoping.Functions;
using BindOpen.Scoping.Tasks;
using System;
using System.Collections.Generic;

namespace BindOpen.Scoping.Stores;

/// <summary>
/// This class represents a BindOpen extension store, managing specialized dictionaries 
/// for connectors, entities, functions, and tasks with O(1) name and runtime-type lookups.
/// </summary>
public class BdoExtensionStore : BdoObject, IBdoExtensionStore
{
    // ------------------------------------------
    // VARIABLES
    // ------------------------------------------

    #region Variables

    private readonly Dictionary<string, IBdoConnectorDefinition> _connectorDictionary = [with(StringComparer.OrdinalIgnoreCase)];
    private readonly Dictionary<string, IBdoEntityDefinition> _entityDictionary = [with(StringComparer.OrdinalIgnoreCase)];
    private readonly Dictionary<string, IBdoFunctionDefinition> _functionDictionary = [with(StringComparer.OrdinalIgnoreCase)];
    private readonly Dictionary<string, IBdoTaskDefinition> _taskDictionary = [with(StringComparer.OrdinalIgnoreCase)];
    private readonly Dictionary<Type, IBdoExtensionDefinition> _typeDictionary = [];

    #endregion

    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="BdoExtensionStore"/> class.
    /// </summary>
    public BdoExtensionStore() : base()
    {
    }

    #endregion

    // ------------------------------------------
    // IBdoExtensionStore Implementation
    // ------------------------------------------

    #region IBdoExtensionStore

    /// <summary>
    /// Gets the definitions of the specified kind.
    /// </summary>
    /// <param name="kind">The kind of extensions to retrieve.</param>
    /// <returns>An enumeration of extension definitions.</returns>
    public IEnumerable<IBdoExtensionDefinition> GetDefinitions(BdoExtensionKinds kind = BdoExtensionKinds.Any)
    {
        bool includeAll = kind == BdoExtensionKinds.Any;
        bool includeConnectors = includeAll || (kind & BdoExtensionKinds.Connector) != 0;
        bool includeEntities = includeAll || (kind & BdoExtensionKinds.Entity) != 0;
        bool includeFunctions = includeAll || (kind & BdoExtensionKinds.Function) != 0;
        bool includeTasks = includeAll || (kind & BdoExtensionKinds.Task) != 0;

        int capacity =
            (includeConnectors ? _connectorDictionary.Count : 0) +
            (includeEntities ? _entityDictionary.Count : 0) +
            (includeFunctions ? _functionDictionary.Count : 0) +
            (includeTasks ? _taskDictionary.Count : 0);

        if (capacity == 0)
            return [];

        var list = new List<IBdoExtensionDefinition>(capacity);

        if (includeConnectors)
            list.AddRange(_connectorDictionary.Values);

        if (includeEntities)
            list.AddRange(_entityDictionary.Values);

        if (includeFunctions)
            list.AddRange(_functionDictionary.Values);

        if (includeTasks)
            list.AddRange(_taskDictionary.Values);

        return list;
    }

    /// <summary>
    /// Gets the extension definition with the specified unique name.
    /// </summary>
    /// <param name="kind">The kind of extension.</param>
    /// <param name="uniqueName">The unique name/ID of the definition.</param>
    /// <returns>The matching definition if found; otherwise, null.</returns>
    public IBdoExtensionDefinition GetDefinition(BdoExtensionKinds kind, string uniqueName)
    {
        if (string.IsNullOrEmpty(uniqueName)) return null;

        if (kind == BdoExtensionKinds.Any)
        {
            if (_connectorDictionary.TryGetValue(uniqueName, out var connector)) return connector;
            if (_entityDictionary.TryGetValue(uniqueName, out var entity)) return entity;
            if (_functionDictionary.TryGetValue(uniqueName, out var function)) return function;
            if (_taskDictionary.TryGetValue(uniqueName, out var task)) return task;
            return null;
        }

        return kind switch
        {
            BdoExtensionKinds.Connector => _connectorDictionary.TryGetValue(uniqueName, out var val) ? val : null,
            BdoExtensionKinds.Entity => _entityDictionary.TryGetValue(uniqueName, out var val) ? val : null,
            BdoExtensionKinds.Function => _functionDictionary.TryGetValue(uniqueName, out var val) ? val : null,
            BdoExtensionKinds.Task => _taskDictionary.TryGetValue(uniqueName, out var val) ? val : null,
            _ => null
        };
    }

    /// <summary>
    /// Gets the extension definition associated with the specified runtime type in O(1).
    /// </summary>
    /// <param name="type">The runtime type to look for.</param>
    /// <returns>The matching definition; otherwise, null.</returns>
    public IBdoExtensionDefinition GetDefinitionFromType(Type type)
    {
        if (type == null) return null;

        return _typeDictionary.TryGetValue(type, out var definition) ? definition : null;
    }

    /// <summary>
    /// Clears all stored definitions in this instance.
    /// </summary>
    /// <returns>Returns this instance.</returns>
    public IBdoExtensionStore Clear()
    {
        _connectorDictionary.Clear();
        _entityDictionary.Clear();
        _functionDictionary.Clear();
        _taskDictionary.Clear();
        _typeDictionary.Clear();
        return this;
    }

    /// <summary>
    /// Adds a definition to the store based on its type.
    /// </summary>
    /// <param name="definition">The definition to add.</param>
    /// <returns>Returns this instance.</returns>
    public IBdoExtensionStore Add(IBdoExtensionDefinition definition)
    {
        if (definition == null) return this;

        string key = definition.UniqueName;
        if (string.IsNullOrEmpty(key)) return this;

        Type runtimeType = null;
        bool added = false;

        switch (definition)
        {
            case IBdoConnectorDefinition connector:
                added = _connectorDictionary.TryAdd(key, connector);
                runtimeType = connector.RuntimeType;
                break;
            case IBdoEntityDefinition entity:
                added = _entityDictionary.TryAdd(key, entity);
                runtimeType = entity.RuntimeType;
                break;
            case IBdoFunctionDefinition function:
                added = _functionDictionary.TryAdd(key, function);
                break;
            case IBdoTaskDefinition task:
                added = _taskDictionary.TryAdd(key, task);
                runtimeType = task.RuntimeType;
                break;
        }

        if (added && runtimeType != null)
        {
            _typeDictionary.TryAdd(runtimeType, definition);
        }

        return this;
    }

    #endregion

    // ------------------------------------------
    // IIdentified Implementation
    // ------------------------------------------

    #region IIdentified

    /// <summary>
    /// Gets or sets the identifier of this store.
    /// </summary>
    public string Identifier { get; set; }

    #endregion

    // ------------------------------------------
    // IDisposable Implementation
    // ------------------------------------------

    #region IDisposable

    private bool _isDisposed;

    protected override void Dispose(bool isDisposing)
    {
        if (_isDisposed) return;
        _isDisposed = true;

        if (isDisposing)
        {
            Clear();
        }

        base.Dispose(isDisposing);
    }

    #endregion
}