namespace SpotifyPlaylistArchiver.Models.Spotify;

public class Album : NamedSpotifyObject
{
    public required Artist[] Artists { get; set; }
}
