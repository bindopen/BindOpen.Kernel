using System;

namespace BindOpen.Hosting;

/// <summary>
/// This enumeration lists all the possible kinds of configuration file extension.
/// </summary>
[Flags]
public enum ConfigurationFileExtenions
{
    None = 0,

    Json = 1,

    Xml = 2,

    Any = Json | Xml
}