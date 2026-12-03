namespace SpotifyPlaylistArchiver.Models.Spotify;

public class SavedTrack
{
    public DateTimeOffset AddedAt { get; set; }

    public required Track Track { get; set; }
}
