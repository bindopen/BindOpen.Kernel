using BindOpen.Data.Assemblies;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using System;

namespace BindOpen.Scoping.Functions;

/// <summary>
/// This class represents a function definition.
/// </summary>
/// <remarks>
/// Instantiates a new instance of the FunctionDefinition class. 
/// </remarks>
/// <param name="name">The name to consider.</param>
/// <param name="extensionDefinition">The extension definition to consider.</param>
public class BdoFunctionDefinition(
    string name,
    IBdoPackageDefinition extensionDefinition,
    string namePrefix = "functionDef_") : BdoExtensionDefinition(name, namePrefix, extensionDefinition), IBdoFunctionDefinition
{
    // ------------------------------------------
    // PROPERTIES
    // ------------------------------------------

    #region Properties

    /// <summary>
    /// Gets or sets the additional schemas associated with this function definition.
    /// </summary>
    public IBdoSet<IBdoSchema> AdditionalSchemas { get; set; }

    /// <summary>
    /// Gets or sets the parent data type of this instance.
    /// </summary>
    public IBdoDataType ParentDataType { get; set; }

    /// <summary>
    /// Gets or sets the output data type of this instance.
    /// </summary>
    public IBdoDataType OutputDataType { get; set; }

    /// <summary>
    /// Gets or sets the runtime class type of this instance.
    /// </summary>
    public Type RuntimeClassType { get; set; }

    /// <summary>
    /// Gets or sets the runtime function of this instance.
    /// </summary>
    public Delegate RuntimeFunction { get; set; }

    /// <summary>
    /// Gets or sets the runtime scoped function of this instance.
    /// </summary>
    public BdoFunctionDomainedDelegate RuntimeScopedFunction { get; set; }

    /// <summary>
    /// Gets or sets the runtime basic function of this instance.
    /// </summary>
    public BdoFunctionDelegate RuntimeBasicFunction { get; set; }

    #endregion
    #region Constructors

    #endregion
}