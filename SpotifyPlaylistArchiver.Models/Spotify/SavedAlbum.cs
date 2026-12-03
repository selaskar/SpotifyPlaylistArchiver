namespace SpotifyPlaylistArchiver.Models.Spotify;

public class SavedAlbum
{
    public DateTimeOffset AddedAt { get; set; }

    public required Album Album { get; set; }
}