using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace BindOpen;

/// <summary>
/// Provides helper methods to serialize, deserialize, and validate objects as XML.
/// </summary>
public static class XmlHelper
{
    private static readonly ConcurrentDictionary<Type, XmlSerializer> _serializerCache = new();

    private static XmlSerializer GetSerializer(Type type) =>
        _serializerCache.GetOrAdd(type, static t => new XmlSerializer(t));

    /// <summary>
    /// Serializes the specified DTO object to an XML string.
    /// </summary>
    /// <param name="dto">The DTO instance to serialize.</param>
    /// <param name="log">The optional log to record exceptions.</param>
    /// <returns>The XML string representation of <paramref name="dto"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static string ToXml(this object dto, IBdoLog log = null)
    {
        if (dto is null)
        {
            return null;
        }

        try
        {
            var serializer = GetSerializer(dto.GetType());
            using var writer = new StringWriter();
            serializer.Serialize(writer, dto);
            return writer.ToString();
        }
        catch (InvalidOperationException ex)
        {
            log?.AddEvent(
                BdoEventKinds.Exception,
                "Exception occurred while serializing object",
                ex.ToString());
            return string.Empty;
        }
    }

    /// <summary>
    /// Saves the specified DTO object as XML to the specified file path.
    /// </summary>
    /// <param name="dto">The DTO instance to save.</param>
    /// <param name="filePath">The destination file path.</param>
    /// <param name="log">The optional log to record exceptions.</param>
    /// <returns><see langword="true"/> if the save operation succeeded; otherwise, <see langword="false"/>.</returns>
    public static bool SaveXml(this object dto, string filePath, IBdoLog log = null)
    {
        if (dto is null || string.IsNullOrEmpty(filePath))
        {
            return false;
        }

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        try
        {
            var serializer = GetSerializer(dto.GetType());
            using var writer = new StreamWriter(filePath, false, Encoding.UTF8);
            serializer.Serialize(writer, dto);
            return true;
        }
        catch (InvalidOperationException ex)
        {
            log?.AddEvent(
                BdoEventKinds.Exception,
                "Exception occurred while serializing object",
                ex.ToString());
            return false;
        }
    }

    /// <summary>
    /// Deserializes a DTO object from the specified XML file path.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="filePath">The path of the XML file to load.</param>
    /// <param name="log">The optional log to record errors or exceptions.</param>
    /// <param name="xmlSchemaSet">The optional XML schema set used to validate the file.</param>
    /// <param name="mustFileExist">Indicates whether a missing file should be logged as an error.</param>
    /// <returns>The deserialized instance, or <see langword="null"/> if loading failed.</returns>
    /// <remarks>If <paramref name="xmlSchemaSet"/> is <see langword="null"/>, the schema is not checked.</remarks>
    public static T LoadXml<T>(
        string filePath,
        IBdoLog log = null,
        XmlSchemaSet xmlSchemaSet = null,
        bool mustFileExist = true)
        where T : class
    {
        if (!File.Exists(filePath))
        {
            if (mustFileExist)
            {
                log?.AddEvent(BdoEventKinds.Error, "File not found");
            }

            return null;
        }

        if (xmlSchemaSet is not null)
        {
            XDocument document = XDocument.Load(filePath);
            document.Validate(xmlSchemaSet, (_, e) =>
                log?.AddEvent(BdoEventKinds.Error, "Invalid file", e.Message));
        }

        try
        {
            var serializer = GetSerializer(typeof(T));
            using var reader = new StreamReader(filePath);
            using var xmlReader = XmlReader.Create(reader);
            return serializer.Deserialize(xmlReader) as T;
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException)
        {
            log?.AddEvent(
                BdoEventKinds.Exception,
                "Exception occurred while deserializing file",
                ex.ToString());
            return null;
        }
    }

    /// <summary>
    /// Deserializes a DTO object from the specified XML string.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="xmlString">The XML string to deserialize.</param>
    /// <param name="log">The optional log to record errors or exceptions.</param>
    /// <param name="xmlSchemaSet">The optional XML schema set used to validate the XML string.</param>
    /// <returns>The deserialized instance, or <see langword="null"/> if <paramref name="xmlString"/> is <see langword="null"/> or deserialization failed.</returns>
    /// <remarks>If <paramref name="xmlSchemaSet"/> is <see langword="null"/>, the schema is not checked.</remarks>
    public static T LoadXmlFromString<T>(
        string xmlString,
        IBdoLog log = null,
        XmlSchemaSet xmlSchemaSet = null)
        where T : class
    {
        if (xmlString is null)
        {
            return null;
        }

        if (xmlSchemaSet is not null)
        {
            XDocument document = XDocument.Parse(xmlString);
            document.Validate(xmlSchemaSet, (_, e) =>
                log?.AddEvent(BdoEventKinds.Error, "Invalid XML string", e.Message));
        }

        try
        {
            var serializer = GetSerializer(typeof(T));
            using var reader = new StringReader(xmlString);
            using var xmlReader = XmlReader.Create(reader);
            return serializer.Deserialize(xmlReader) as T;
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException)
        {
            log?.AddEvent(
                BdoEventKinds.Exception,
                "Exception occurred while deserializing string",
                ex.ToString());
            return null;
        }
    }

    /// <summary>
    /// Loads the specified embedded XSD resources into an <see cref="XmlSchemaSet"/>.
    /// </summary>
    /// <param name="xmlSchemaSet">The schema set to populate, or <see langword="null"/> to create a new one.</param>
    /// <param name="assembly">The assembly containing the embedded XSD resources.</param>
    /// <param name="xsdResources">The resource names to load.</param>
    /// <returns>The populated <see cref="XmlSchemaSet"/>.</returns>
    public static XmlSchemaSet LoadXmlSchemaSet(
        XmlSchemaSet xmlSchemaSet,
        Assembly assembly,
        List<string> xsdResources)
    {
        xmlSchemaSet ??= new XmlSchemaSet();

        foreach (var currentXsdResource in xsdResources)
        {
            using var stream = assembly.GetManifestResourceStream(currentXsdResource);
            using var reader = new StreamReader(stream);
            using var xmlReader = XmlReader.Create(reader);
            xmlSchemaSet.Add("https://storage.bindopen.org/ress/xsd/bindopen/kernel", xmlReader);
        }

        return xmlSchemaSet;
    }
}