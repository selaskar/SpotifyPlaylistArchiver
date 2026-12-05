using System.Text.Json.Serialization;

namespace SpotifyPlaylistArchiver.Models.Spotify;

public abstract class SpotifyObject
{
    [JsonPropertyName("id")]
    public required string SpotifyId { get; set; }
}
