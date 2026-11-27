using System;
using System.Xml.Serialization;

namespace BindOpen.Data;

/// <summary>
/// This enumerates the possible the specification levels.
/// </summary>
[Flags]
[XmlType("SpecificationLevels", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel")]
public enum SpecificationLevels
{
    /// <summary>
    /// None.
    /// </summary>
    None = 0,

    /// <summary>
    /// Undefined.
    /// </summary>
    Undefined = 0x01 << 0,

    /// <summary>
    /// Definition.
    /// </summary>
    Definition = 0x01 << 1,

    /// <summary>
    /// Design.
    /// </summary>
    Design = 0x01 << 2,

    /// <summary>
    /// Configuration.
    /// </summary>
    Configuration = 0x01 << 3,

    /// <summary>
    /// Runtime.
    /// </summary>
    Runtime = 0x01 << 4,

    /// <summary>
    /// Any schema level.
    /// </summary>
    Any = Definition | Design | Configuration | Runtime
}
