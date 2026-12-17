using System.Text.Json.Serialization;

namespace SpotifyPlaylistArchiver.Models.Trakt;

public class MediaId
{
    [JsonConverter(typeof(TraktIdJsonConverter))]
    public required string Trakt { get; init; }

    public string? Imdb { get; init; }
}
