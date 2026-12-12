using BindOpen.Data;
using BindOpen.Data.Assemblies;
using BindOpen.Data.Objects;
using BindOpen.Data.Stores;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace BindOpen.Scoping.Stores;

/// <summary>
/// This class represents the options for loading extensions within the BindOpen kernel.
/// </summary>
/// <remarks>
/// It specifies which sources, assembly references, explicit runtime types, pre-built definitions,
/// and kinds of extensions should be considered during the discovery process.
/// </remarks>
[XmlType("ExtensionLoadOptions", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
public class ExtensionLoadOptions : BdoObject, IExtensionLoadOptions
{
    // --------------------------------------------------
    // PROPERTIES
    // --------------------------------------------------

    #region Properties

    /// <summary>
    /// Gets or sets the list of data source locations to scan.
    /// </summary>
    /// <value>A list of tuples containing the datasource kind and its URI.</value>
    [XmlIgnore]
    public IList<(DatasourceKind Kind, string Uri)> Sources { get; set; } = [];

    /// <summary>
    /// Gets or sets the specific extension kinds to filter during loading.
    /// </summary>
    /// <value>A list of <see cref="BdoExtensionKinds"/> (e.g., Connector, Task, Function).</value>
    [XmlElement("extensionKind")]
    public IList<BdoExtensionKinds> ExtensionKinds { get; set; } = [];

    /// <summary>
    /// Gets or sets the assembly references to be loaded and scanned.
    /// </summary>
    /// <value>A list of <see cref="IBdoAssemblyReference"/>.</value>
    [XmlElement("reference")]
    public IList<IBdoAssemblyReference> References { get; set; } = [];

    /// <summary>
    /// Gets or sets explicit runtime types to inspect directly without full-assembly reflection scans.
    /// </summary>
    [XmlIgnore]
    public IList<Type> Types { get; set; } = [];

    /// <summary>
    /// Gets or sets pre-built extension definitions to register directly without any reflection.
    /// </summary>
    [XmlIgnore]
    public IList<IBdoExtensionDefinition> Definitions { get; set; } = [];

    #endregion

    // --------------------------------------------------
    // CONSTRUCTORS
    // --------------------------------------------------

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ExtensionLoadOptions"/> class.
    /// </summary>
    public ExtensionLoadOptions() : base()
    {
    }

    #endregion
}