namespace SpotifyPlaylistArchiver.Models.Spotify;

public class Track : NamedSpotifyObject
{
    public required bool IsLocal { get; set; }

    public required Album Album { get; set; }

    public required Artist[] Artists { get; set; }
}
