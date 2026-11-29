using BindOpen.Data.Meta;
using BindOpen.Logging;
using BindOpen.Scoping;
using System.Xml.Schema;

namespace BindOpen.Data
{
    /// <summary>
    /// This static class provides extension of.
    /// </summary>
    public static class ConfigurationXmlExtensions
    {
        /// <summary>
        /// Instantiates a new instance of Configuration class from a xml file.
        /// </summary>
        /// <param name="filePath">The file path to consider.</param>
        /// <param name="scope">The scope to consider.</param>
        /// <param name="log">The log to consider.</param>
        /// <param name="xmlSchemaSet">The XML schema set to consider for checking.</param>
        /// <param name="mustFileExist">Indicates whether the file must exist.</param>
        /// <returns>The Xml operation project defined in the Xml file.</returns>
        public static TPoco LoadXml<TPoco, TDto>(
            string filePath,
            IBdoScope scope = null,
            IBdoLog log = null,
            XmlSchemaSet xmlSchemaSet = null,
            bool mustFileExist = true)
            where TPoco : BdoConfiguration, new()
            where TDto : ConfigurationDto, new()
        {
            TPoco unionConfiguration = new();

            XmlHelper.LoadXml<TDto>(filePath, log, xmlSchemaSet, mustFileExist);

            return unionConfiguration;
        }
    }
}
