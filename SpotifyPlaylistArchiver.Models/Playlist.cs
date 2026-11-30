namespace SpotifyPlaylistArchiver.Models;

public class Playlist
{
    public string? Id { get; set; }

    public required User Owner { get; set; }

    public required string Name { get; set; }

    public required SavedTrack[] SavedTracks { get; set; }
}
