namespace SpotifyPlaylistArchiver.Models.Spotify;

public abstract class NamedSpotifyObject : SpotifyObject
{
    public required string Name { get; set; }
}