using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SpotifyPlaylistArchiver.Models.Trakt;

public sealed class TraktIdJsonConverter : JsonConverter<string>
{
    /// <exception cref="JsonException" />
    public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString()!,

            //TODO: shouldn't be long to be safe?
            JsonTokenType.Number => reader.GetInt32().ToString(CultureInfo.InvariantCulture),
            _ => throw new JsonException($"Unexpected token {reader.TokenType} when parsing a Trakt ID.")
        };
    }

    /// <exception cref="ArgumentException" />
    /// <exception cref="InvalidOperationException" />
    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value);
    }
}
