using System.Collections.Concurrent;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;

namespace Softly.Extensions;

internal static class SoftlyJson
{
    public static string Serialize(object? value, NullValueHandling nullValueHandling, Formatting formatting, bool enumNames = true) =>
        JsonSerializer.Serialize(value, CreateOptions(nullValueHandling, formatting, enumNames));

    // JsonSerializerOptions caches type metadata per instance, so instances must be reused.
    private static readonly ConcurrentDictionary<(NullValueHandling, Formatting, bool), JsonSerializerOptions> OptionsCache = new();

    public static JsonSerializerOptions CreateOptions(NullValueHandling nullValueHandling, Formatting formatting, bool enumNames = true) =>
        OptionsCache.GetOrAdd((nullValueHandling, formatting, enumNames), static key =>
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = key.Item2 == Formatting.Indented,
                IncludeFields = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                DefaultIgnoreCondition = key.Item1 == NullValueHandling.Ignore
                    ? JsonIgnoreCondition.WhenWritingNull
                    : JsonIgnoreCondition.Never
            };
            if (key.Item3)
            {
                options.Converters.Add(new JsonStringEnumConverter());
            }

            return options;
        });
}
