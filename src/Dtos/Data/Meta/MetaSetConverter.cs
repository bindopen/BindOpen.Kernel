using BindOpen.Data.Assemblies;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Data.Schema;
using BindOpen.Scoping.Script;
using System.Linq;

namespace BindOpen.Data.Meta;

/// <summary>
/// This class represents a IO converter of meta nodes.
/// </summary>
public static class MetaSetConverter
{
    /// <summary>
    /// Converts an assembly reference poco into a DTO one.
    /// </summary>
    /// <param name="poco">The poco to consider.</param>
    /// <returns>The DTO object.</returns>
    public static MetaSetDto ToDto(this IBdoMetaSet poco)
    {
        if (poco == null) return null;

        MetaSetDto dto = new();
        dto.UpdateFromPoco(poco);

        return dto;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="poco"></param>
    /// <returns></returns>
    public static MetaSetDto UpdateFromPoco(
        this MetaSetDto dto,
        IBdoMetaSet poco)
    {
        if (dto == null) return null;

        if (poco == null) return dto;

        dto.ClassReference = poco.DataType?.IsSpecified() == true ? poco.DataType.ToDto() : null;
        dto.DefinitionUniqueName = poco?.DataType?.DefinitionUniqueName;
        dto.Index = poco.Index;
        dto.Identifier = poco.Identifier;
        dto.MetaItems = poco.Items?.Select(q => q.ToDto()).ToList();
        dto.Name = poco.Name;
        dto.Reference = poco.Reference.ToDto();
        dto.Schema = poco.Schema.ToDto();
        dto.ValueType = poco.DataType?.ValueType ?? DataValueTypes.Any;
        if (poco.Schema?.DataType.ValueType == poco.DataType?.ValueType)
        {
            dto.ValueType = DataValueTypes.Any;
        }

        return dto;
    }

    /// <summary>
    /// Converts an assembly reference DTO into a poco one.
    /// </summary>
    /// <param name="dto">The DTO to consider.</param>
    /// <returns>The poco object.</returns>
    public static IBdoMetaSet ToPoco(
        this MetaSetDto dto)
    {
        if (dto == null) return null;

        BdoMetaSet poco = [];
        poco.UpdateFromDto(dto);

        return poco;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="poco"></param>
    /// <param name="dto"></param>
    /// <returns></returns>
    public static IBdoMetaSet UpdateFromDto(
        this IBdoMetaSet poco,
        MetaSetDto dto)
    {
        if (poco == null) return null;

        if (dto == null) return poco;

        poco.DataType = dto.ClassReference == null ? null :
            new BdoDataType(dto.ClassReference?.ToPoco())
            {
                DefinitionUniqueName = dto.DefinitionUniqueName,
                Identifier = dto.Identifier,
                ValueType = dto.ValueType
            };
        poco.Index = dto.Index;
        poco.Identifier = dto.Identifier;
        poco.Name = dto.Name;
        poco.Reference = dto.Reference.ToPoco();
        poco.Schema = dto.Schema.ToPoco();
        poco.AddItems(dto.MetaItems?.Select(q => q.ToPoco()).ToArray());

        return poco;
    }
}
