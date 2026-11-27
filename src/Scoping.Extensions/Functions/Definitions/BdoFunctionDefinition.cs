using BindOpen.Data.Assemblies;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using System;

namespace BindOpen.Scoping.Functions;

/// <summary>
/// This class represents a function definition.
/// </summary>
public class BdoFunctionDefinition : BdoExtensionDefinition, IBdoFunctionDefinition
{
    // ------------------------------------------
    // PROPERTIES
    // ------------------------------------------

    #region Properties

    /// <summary>
    /// Gets or sets the additional schemas associated with this function definition.
    /// </summary>
    public ITBdoSet<IBdoSchema> AdditionalSchemas { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public IBdoDataType ParentDataType { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public IBdoDataType OutputDataType { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public Type RuntimeClassType { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public Delegate RuntimeFunction { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public BdoFunctionDomainedDelegate RuntimeScopedFunction { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public BdoFunctionDelegate RuntimeBasicFunction { get; set; }

    #endregion

    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the FunctionDefinition class. 
    /// </summary>
    /// <param name="name">The name to consider.</param>
    /// <param name="extensionDefinition">The extensition definition to consider.</param>
    public BdoFunctionDefinition(
        string name,
        IBdoPackageDefinition extensionDefinition,
        string namePreffix = "functionDef_")
        : base(name, namePreffix, extensionDefinition)
    {
    }

    #endregion
}