namespace SpotifyPlaylistArchiver.Models.Spotify;

// Mainly holds Liked Songs list info. Custom playlists could have additional fields.
public class Playlist : NamedSpotifyObject
{
    public required string OwnerSpotifyId { get; set; }

    public required SavedTrack[] SavedTracks { get; set; }
}
