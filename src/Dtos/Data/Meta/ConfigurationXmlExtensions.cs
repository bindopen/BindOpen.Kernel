using BindOpen.Data.Meta;
using BindOpen.Logging.Logs;
using BindOpen.Scoping;
using System.Xml.Schema;

namespace BindOpen.Data;

/// <summary>
/// Provides XML loading extensions for <see cref="BdoConfiguration"/> instances.
/// </summary>
public static class ConfigurationXmlExtensions
{
    /// <summary>
    /// Instantiates a new <typeparamref name="TPoco"/> configuration from an XML file.
    /// </summary>
    /// <typeparam name="TPoco">The domain configuration type.</typeparam>
    /// <typeparam name="TDto">The DTO configuration type.</typeparam>
    /// <param name="filePath">The XML file path to load.</param>
    /// <param name="scope">The optional scope context.</param>
    /// <param name="log">The optional log for diagnostics.</param>
    /// <param name="xmlSchemaSet">The optional XML schema set used for validation.</param>
    /// <param name="mustFileExist">Indicates whether the file must exist.</param>
    /// <returns>The loaded <typeparamref name="TPoco"/> instance, or <see langword="null"/> if the DTO could not be loaded.</returns>
    public static TPoco LoadXml<TPoco, TDto>(
        string filePath,
        IBdoScope scope = null,
        IBdoLog log = null,
        XmlSchemaSet xmlSchemaSet = null,
        bool mustFileExist = true)
        where TPoco : BdoConfiguration, new()
        where TDto : ConfigurationDto, new()
    {
        var dto = XmlHelper.LoadXml<TDto>(filePath, log, xmlSchemaSet, mustFileExist);
        if (dto is null)
        {
            return null;
        }

        TPoco configuration = new();
        return configuration.UpdateFromDto(dto);
    }
}