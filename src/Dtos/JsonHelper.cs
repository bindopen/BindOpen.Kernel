using BindOpen.Logging.Events;
using BindOpen.Logging.Logs;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BindOpen;

/// <summary>
/// Provides helper methods to serialize and deserialize objects to and from JSON.
/// </summary>
public static class JsonHelper
{
    private static readonly JsonSerializerOptions _options = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>
    /// Serializes the specified DTO object to a JSON string.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The DTO instance to serialize.</param>
    /// <param name="log">The optional log to record exceptions.</param>
    /// <returns>The JSON string representation of <paramref name="dto"/>, or <see langword="null"/> if <paramref name="dto"/> is <see langword="null"/>.</returns>
    public static string ToJson<T>(this T dto, IBdoLog log = null)
        where T : class
    {
        if (dto is null)
        {
            return null;
        }

        try
        {
            return JsonSerializer.Serialize(dto, _options);
        }
        catch (JsonException ex)
        {
            log?.AddEvent(
                BdoEventKinds.Exception,
                "Exception occurred while serializing object",
                ex.ToString());
            return string.Empty;
        }
    }

    /// <summary>
    /// Saves the specified DTO object as JSON to the specified file path.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="dto">The DTO instance to save.</param>
    /// <param name="filePath">The destination file path.</param>
    /// <param name="log">The optional log to record exceptions.</param>
    /// <returns><see langword="true"/> if the save operation succeeded; otherwise, <see langword="false"/>.</returns>
    public static bool SaveJson<T>(this T dto, string filePath, IBdoLog log = null)
        where T : class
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
            using var createStream = File.Create(filePath);
            using var utf8JsonWriter = new Utf8JsonWriter(createStream);
            JsonSerializer.Serialize(utf8JsonWriter, dto, _options);
            return true;
        }
        catch (JsonException ex)
        {
            log?.AddEvent(
                BdoEventKinds.Exception,
                "Exception occurred while serializing object",
                ex.ToString());
            return false;
        }
    }

    /// <summary>
    /// Deserializes a DTO object from the specified JSON file path.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="filePath">The path of the JSON file to load.</param>
    /// <param name="log">The optional log to record errors or exceptions.</param>
    /// <param name="mustFileExist">Indicates whether a missing file should be logged as an error.</param>
    /// <returns>The deserialized instance, or <see langword="null"/> if loading failed.</returns>
    public static T LoadJson<T>(
        string filePath,
        IBdoLog log = null,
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

        try
        {
            using FileStream openStream = File.OpenRead(filePath);
            return JsonSerializer.Deserialize<T>(openStream, _options);
        }
        catch (JsonException ex)
        {
            log?.AddEvent(
                BdoEventKinds.Exception,
                "Exception occurred while deserializing file",
                ex.ToString());
            return null;
        }
    }

    /// <summary>
    /// Deserializes a DTO object from the specified JSON string.
    /// </summary>
    /// <typeparam name="T">The DTO type.</typeparam>
    /// <param name="jsonString">The JSON string to deserialize.</param>
    /// <param name="log">The optional log to record exceptions.</param>
    /// <returns>The deserialized instance, or <see langword="null"/> if <paramref name="jsonString"/> is <see langword="null"/> or deserialization failed.</returns>
    public static T LoadJsonFromString<T>(
        string jsonString,
        IBdoLog log = null)
        where T : class
    {
        if (jsonString is null)
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(jsonString, _options);
        }
        catch (JsonException ex)
        {
            log?.AddEvent(
                BdoEventKinds.Exception,
                "Exception occurred while deserializing string",
                ex.ToString());
            return null;
        }
    }
}