using System.Text.Json.Serialization;

namespace SpotifyPlaylistArchiver.Models;

public class SavedAlbum
{
    [JsonPropertyName("added_at")]
    public DateTimeOffset AddedAt { get; set; }

    public required Album Album { get; set; }
}