namespace SpotifyPlaylistArchiver.Models.Spotify;

// Mainly holds Liked Songs list info. Custom playlists could have additional fields.
public class Playlist
{
    public required string Id { get; set; }

    public required User Owner { get; set; }

    public required string Name { get; set; }

    public required SavedTrack[] SavedTracks { get; set; }
}
