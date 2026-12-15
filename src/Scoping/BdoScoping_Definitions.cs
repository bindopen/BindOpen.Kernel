using BindOpen.Data;
using BindOpen.Data.Fluent;
using BindOpen.Scoping.Connectors;
using BindOpen.Scoping.Entities;
using BindOpen.Scoping.Functions;
using BindOpen.Scoping.Stores;
using BindOpen.Scoping.Tasks;

namespace BindOpen.Scoping;

/// <summary>
/// This static class provides factory methods to create scoping definitions.
/// </summary>
public static partial class BdoScoping
{
    // Entities ------------------------------------------------

    /// <summary>
    /// Creates a new instance of an entity definition.
    /// </summary>
    public static BdoEntityDefinition NewEntityDefinition(
        this IBdoPackageDefinition packageDefinition,
        string name = null)
    {
        var definition = new BdoEntityDefinition(name, packageDefinition)
        {
            LibraryId = packageDefinition?.Identifier
        };

        if (!string.IsNullOrEmpty(name))
        {
            definition.WithName(name);
        }

        return definition;
    }

    /// <summary>
    /// Creates a new strongly-typed entity definition bound to <typeparamref name="TEntity"/>.
    /// </summary>
    public static BdoEntityDefinition NewEntityDefinition<TEntity>(
        this IBdoPackageDefinition packageDefinition,
        string name = null,
        bool inspectAttributes = true)
        where TEntity : class, IBdoEntity, new()
    {
        var type = typeof(TEntity);
        if (inspectAttributes)
        {
            var built = BdoExtensionStoreLoader.BuildEntityDefinition(type, packageDefinition, dictionary: null) as BdoEntityDefinition;
            if (built != null)
            {
                if (!string.IsNullOrEmpty(name)) built.WithName(name);
                return built;
            }
        }

        var definition = packageDefinition.NewEntityDefinition(name);
        definition.RuntimeType = type;
        return definition;
    }

    // Connectors ------------------------------------------------

    /// <summary>
    /// Creates a new instance of a connector definition.
    /// </summary>
    public static BdoConnectorDefinition NewConnectorDefinition(
        this IBdoPackageDefinition packageDefinition,
        string name = null)
    {
        var definition = new BdoConnectorDefinition(name, packageDefinition)
        {
            LibraryId = packageDefinition?.Identifier
        };

        if (!string.IsNullOrEmpty(name))
        {
            definition.WithName(name);
        }

        return definition;
    }

    /// <summary>
    /// Creates a new strongly-typed connector definition bound to <typeparamref name="TConnector"/>.
    /// </summary>
    public static BdoConnectorDefinition NewConnectorDefinition<TConnector>(
        this IBdoPackageDefinition packageDefinition,
        string name = null,
        bool inspectAttributes = true)
        where TConnector : class, IBdoConnector, new()
    {
        var type = typeof(TConnector);
        if (inspectAttributes)
        {
            var built = BdoExtensionStoreLoader.BuildConnectorDefinition(type, packageDefinition, dictionary: null) as BdoConnectorDefinition;
            if (built != null)
            {
                if (!string.IsNullOrEmpty(name)) built.WithName(name);
                return built;
            }
        }

        var definition = packageDefinition.NewConnectorDefinition(name);
        definition.RuntimeType = type;
        return definition;
    }

    // Functions ------------------------------------------------

    /// <summary>
    /// Creates a new instance of a function definition.
    /// </summary>
    public static BdoFunctionDefinition NewFunctionDefinition(
        this IBdoPackageDefinition packageDefinition,
        string name = null)
    {
        var definition = new BdoFunctionDefinition(name, packageDefinition)
        {
            LibraryId = packageDefinition?.Identifier
        };

        if (!string.IsNullOrEmpty(name))
        {
            definition.WithName(name);
        }

        return definition;
    }

    // Tasks ------------------------------------------------

    /// <summary>
    /// Creates a new instance of a task definition.
    /// </summary>
    public static BdoTaskDefinition NewTaskDefinition(
        this IBdoPackageDefinition packageDefinition,
        string name = null)
    {
        var definition = new BdoTaskDefinition(name, packageDefinition)
        {
            LibraryId = packageDefinition?.Identifier
        };

        if (!string.IsNullOrEmpty(name))
        {
            definition.WithName(name);
        }

        return definition;
    }

    /// <summary>
    /// Creates a new strongly-typed task definition bound to <typeparamref name="TTask"/>.
    /// </summary>
    public static BdoTaskDefinition NewTaskDefinition<TTask>(
        this IBdoPackageDefinition packageDefinition,
        string name = null,
        bool inspectAttributes = true)
        where TTask : class, IBdoTask, new()
    {
        var type = typeof(TTask);
        if (inspectAttributes)
        {
            var built = BdoExtensionStoreLoader.BuildTaskDefinition(type, packageDefinition, dictionary: null) as BdoTaskDefinition;
            if (built != null)
            {
                if (!string.IsNullOrEmpty(name)) built.WithName(name);
                return built;
            }
        }

        var definition = packageDefinition.NewTaskDefinition(name);
        definition.RuntimeType = type;
        return definition;
    }
}