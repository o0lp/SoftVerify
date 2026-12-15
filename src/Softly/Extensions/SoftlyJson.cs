using System.Text.Encodings.Web;
using System.Text.Json.Serialization;

namespace Softly.Extensions;

internal static class SoftlyJson
{
    public static string Serialize(object? value, NullValueHandling nullValueHandling, Formatting formatting) =>
        JsonSerializer.Serialize(value, CreateOptions(nullValueHandling, formatting));

    public static JsonSerializerOptions CreateOptions(NullValueHandling nullValueHandling, Formatting formatting) => new()
    {
        WriteIndented = formatting == Formatting.Indented,
        IncludeFields = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        DefaultIgnoreCondition = nullValueHandling == NullValueHandling.Ignore
            ? JsonIgnoreCondition.WhenWritingNull
            : JsonIgnoreCondition.Never
    };
}
