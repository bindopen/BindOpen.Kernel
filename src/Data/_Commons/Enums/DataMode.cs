using System;
using System.Xml.Serialization;

namespace BindOpen.Data;

/// <summary>
/// This enumerates the possible data modes.
/// </summary>
[Flags]
[XmlType("DataMode", Namespace = "https://bindopen.blob.core.windows.net/ress/xsd/bindopen/kernel")]
public enum DataMode
{
    /// <summary>
    /// None.
    /// </summary>
    None = 0,

    /// <summary>
    /// Any.
    /// </summary>
    Any = Value | Reference,

    /// <summary>
    /// Value.
    /// </summary>
    Value = 0x01 << 0,

    /// <summary>
    /// Reference.
    /// </summary>
    Reference = 0x01 << 1
}
