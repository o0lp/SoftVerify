using Newtonsoft.Json;

namespace SoftVerify.Extensions;

/// <summary>
/// Provides extension methods for object serialization to JSON strings with configurable formatting and null value handling.
/// </summary>
public static class ObjectExtensions
{
    extension(object value)
    {
        /// <summary>
        /// Serializes an object to a JSON string using the specified null value handling and formatting options.
        /// </summary>
        /// <param name="nullValueHandling">Specifies how null values are handled during serialization. Default is <see cref="NullValueHandling.Ignore"/>.</param>
        /// <param name="formatting">Specifies formatting options for the resulting JSON string. Default is <see cref="Formatting.Indented"/>.</param>
        /// <returns>A JSON string representation of the object, or a message indicating failure if serialization is unsuccessful.</returns>
        public string GetJsonFromObject(
            NullValueHandling nullValueHandling = NullValueHandling.Ignore,
            Formatting formatting = Formatting.Indented)
        {
            return value.SerializeObject(nullValueHandling, formatting);
        }

        /// <summary>
        /// Serializes an object to a JSON string using the specified null value handling and formatting options.
        /// </summary>
        /// <param name="nullValueHandling">Specifies how null values are handled during serialization. Default is <see cref="NullValueHandling.Ignore"/>.</param>
        /// <param name="formatting">Specifies formatting options for the resulting JSON string. Default is <see cref="Formatting.Indented"/>.</param>
        /// <returns>A JSON string representation of the object, or a message indicating failure if serialization is unsuccessful.</returns>
        public string SerializeObject(
            NullValueHandling nullValueHandling = NullValueHandling.Ignore,
            Formatting formatting = Formatting.Indented)
        {
            try
            {
                return JsonConvert.SerializeObject(value, formatting,
                    new JsonSerializerSettings
                    {
                        NullValueHandling = nullValueHandling
                    });
            } catch (Exception)
            {
                return "Unable to get json from object model";
            }
        }
    }
}