using BindOpen.Data.Assemblies;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using System;

namespace BindOpen.Scoping.Tasks;

/// <summary>
/// This class represents a task definition.
/// </summary>
/// <seealso cref="BdoConfiguration"/>
/// <remarks>
/// Instantiates a new instance of the TaskDefinition class. 
/// </remarks>
/// <param name="name">The name to consider.</param>
/// <param name="extensionDefinition">The extension definition to consider.</param>
public class BdoTaskDefinition(
    string name,
    IBdoPackageDefinition extensionDefinition) : BdoExtensionDefinition(name, "task_", extensionDefinition), IBdoTaskDefinition
{
    // ------------------------------------------
    // PROPERTIES
    // ------------------------------------------

    #region Properties

    /// <summary>
    /// The class reference of this instance.
    /// </summary>
    public IBdoClassReference ClassReference { get; set; }

    /// <summary>
    /// Indicates whether this instance is executable.
    /// </summary>
    public bool IsExecutable { get; set; } = true;

    /// <summary>
    /// Maximum index of this instance.
    /// </summary>
    public float MaximumIndex { get; set; } = 100;

    /// <summary>
    /// Output schema of this instance.
    /// </summary>
    public IBdoSet<IBdoSchema> Outputs { get; set; }

    /// <summary>
    /// The runtime type of this instance.
    /// </summary>
    public Type RuntimeType { get; set; }

    #endregion
    #region Constructors

    #endregion

    // ------------------------------------------
    // ACCESSORS
    // ------------------------------------------

    #region Accessors

    /// <summary>
    /// Returns the key of this instance.
    /// </summary>
    /// <returns></returns>
    public override string Key()
    {
        return UniqueName;
    }

    #endregion

    // --------------------------------------------------
    // CHECK
    // --------------------------------------------------

    #region Check

    /// <summary>
    /// Repairs this instance basing on the specified definition task.
    /// </summary>
    /// <param name="taskDefinition">The definition task to consider.</param>
    public void Repair(IBdoTaskDefinition taskDefinition)
    {
        if (taskDefinition != null)
        {
            if (taskDefinition.Title != null)
                Title = taskDefinition.Title.Clone() as BdoDictionary<string>;
            if (taskDefinition.Description != null)
                Description = taskDefinition.Description.Clone() as BdoDictionary<string>;

            //InputSpecification.Repair(
            //    taskDefinition.InputSpecification,
            //    BdoElementSpec.__Arenames.ToList().Excluding(new[] { nameof(DataAreaKind.Items) }).ToArray());
            //OutputSpecification.Repair(
            //    taskDefinition.OutputSpecification,
            //    BdoElementSpec.__Arenames.ToList().Excluding(new[] { nameof(DataAreaKind.Items) }).ToArray());
        }
    }
    #endregion

    // ------------------------------------------
    // IDISPOSABLE METHODS
    // ------------------------------------------

    #region IDisposable_Methods

    private bool _isDisposed = false;

    /// <summary>
    /// Disposes this instance. 
    /// </summary>
    /// <param name="isDisposing">Indicates whether this instance is disposing</param>
    protected override void Dispose(bool isDisposing)
    {
        if (_isDisposed)
        {
            return;
        }

        Outputs?.Dispose();

        _isDisposed = true;

        base.Dispose(isDisposing);
    }

    #endregion
}