namespace SpotifyPlaylistArchiver.Models.Spotify;

public class Track
{
    public required string Id { get; set; }

    public required string Name { get; set; }

    public required bool IsLocal { get; set; }

    public required Album Album { get; set; }

    public required Artist[] Artists { get; set; }
}
