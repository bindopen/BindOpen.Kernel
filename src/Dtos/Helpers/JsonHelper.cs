using BindOpen.Logging;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BindOpen.Data
{
    /// <summary>
    /// This static class provides methods to serailize and deserialize objects into Json.
    /// </summary>
    public static class JsonHelper
    {
        /// <summary>
        /// Converts the specified DTO object to the JSON string.
        /// </summary>
        /// <param name="dto">The DTO to consider.</param>
        /// <param name="log">The log to update.</param>
        /// <returns>The Json string of this instance.</returns>
        public static string ToJson<T>(this T dto, IBdoLog log = null) where T : class
        {
            if (dto == null) return null;

            var st = string.Empty;

            var options = new JsonSerializerOptions()
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault
            };
            options.Converters.Add(new JsonStringEnumConverter());

            try
            {
                st = JsonSerializer.Serialize(dto, options);
            }
            catch (JsonException ex)
            {
                log?.AddEvent(BdoEventKinds.Exception,
                    "Exception occured while serializing object",
                    ex.ToString());
            }

            return st;
        }

        /// <summary>
        /// Saves the specified DTO object to the specified file path.
        /// </summary>
        /// <param name="dto">The DTO to consider.</param>
        /// <param name="filePath">The path of the file to save.</param>
        /// <param name="log">The log to update.</param>
        /// <returns>True if the saving operation has been done. False otherwise.</returns>
        public static bool SaveJson<T>(this T dto, string filePath, IBdoLog log = null) where T : class
        {
            if (dto == null) return false;

            if (!string.IsNullOrEmpty(filePath))
            {
                if (!Directory.Exists(Path.GetDirectoryName(filePath)))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(filePath));
                }

                var options = new JsonSerializerOptions()
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };
                options.Converters.Add(new JsonStringEnumConverter());

                try
                {
                    using var createStream = File.Create(filePath);
                    using var utf8JsonWriter = new Utf8JsonWriter(createStream);

                    JsonSerializer.Serialize(utf8JsonWriter, dto, options);
                }
                catch (JsonException ex)
                {
                    log?.AddEvent(BdoEventKinds.Exception,
                        "Exception occured while serializing object",
                        ex.ToString());
                }

                return true;
            }

            return false;
        }

        /// <summary>
        /// Loads a data item from the specified file path.
        /// </summary>
        /// <param name="filePath">The path of the Json file to load.</param>
        /// <param name="log">The output log of the method.</param>
        /// <param name="mustFileExist">Indicates whether the file must exist.</param>
        /// <returns>The loaded log.</returns>
        public static T LoadJson<T>(
            string filePath,
            IBdoLog log = null,
            bool mustFileExist = true) where T : class
        {
            T dto = default;

            if (!File.Exists(filePath))
            {
                if (mustFileExist)
                {
                    log?.AddEvent(BdoEventKinds.Error, "File not found");
                }
            }
            else
            {
                var options = new JsonSerializerOptions()
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };
                options.Converters.Add(new JsonStringEnumConverter());

                try
                {
                    using FileStream openStream = File.OpenRead(filePath);
                    dto = JsonSerializer.Deserialize<T>(openStream, options);
                }
                catch (JsonException ex)
                {
                    log?.AddEvent(BdoEventKinds.Exception,
                        "Exception occured while deserializing file",
                        ex.ToString());
                }
            }

            return dto;
        }

        /// <summary>
        /// Loads the data item from the specified file path.
        /// </summary>
        /// <typeparam name="T">The data item class to consider.</typeparam>
        /// <param name="jsonString">The Json string to load.</param>
        /// <param name="log">The output log of the load method.</param>
        /// <returns>The loaded log.</returns>
        /// <remarks>If the XML schema set is null then the schema is not checked.</remarks>
        public static T LoadJsonFromString<T>(
            string jsonString,
            IBdoLog log = null) where T : class
        {
            T dto = default;

            if (jsonString != null)
            {
                var options = new JsonSerializerOptions()
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault
                };
                options.Converters.Add(new JsonStringEnumConverter());

                try
                {
                    dto = JsonSerializer.Deserialize<T>(jsonString, options);
                }
                catch (JsonException ex)
                {
                    log?.AddEvent(BdoEventKinds.Exception,
                        "Exception occured while deserializing string",
                        ex.ToString());
                }
            }

            return dto;
        }
    }
}