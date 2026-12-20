using System.Xml.Serialization;

namespace BindOpen.Data.Meta;

/// <summary>
/// Represents a metadata object DTO whose items are nested metadata sets and objects.
/// </summary>
[XmlType("MetaObject", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel")]
[XmlRoot(ElementName = "object", Namespace = "https://storage.bindopen.org/ress/xsd/bindopen/kernel", IsNullable = false)]
public class MetaObjectDto() : MetaSetDto()
{
}