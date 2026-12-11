using BindOpen.Data.Meta;
using System;
namespace BindOpen.Scoping.Functions;

/// <summary>
/// Represents an attribute used to identify method parameters that are intended 
/// to be populated by script-based metadata.
/// This specialization allows the script interpreter to prioritize or 
/// pre-process these parameters before method invocation.
/// </summary>
[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = true)]
public class BdoFunctionParameterAttribute : BdoParameterAttribute
{
    /// <summary>
    /// Initializes a new instance of the BdoFunctionParameterAttribute class.
    /// </summary>
    public BdoFunctionParameterAttribute() : base()
    {
    }
}
