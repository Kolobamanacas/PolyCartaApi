using System.Text.Json;
using System.Text.Json.Serialization;

namespace PolyCartaApi.Modules.Shared.Types;

internal sealed class EmailJsonConverter : JsonConverter<Email>
{
    public override Email Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return Email.TryParse(reader.GetString(), out var email)
            ? email
            : throw new JsonException("Invalid email address.");
    }

    public override void Write(Utf8JsonWriter writer, Email value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.Value);
    }
}
