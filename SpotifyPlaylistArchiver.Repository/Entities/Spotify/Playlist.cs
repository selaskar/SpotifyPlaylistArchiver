using System.ComponentModel.DataAnnotations.Schema;

namespace SpotifyPlaylistArchiver.Repository.Entities.Spotify;

// Spotify allows a user to create multiple playlists with the same name.
internal class Playlist : NamedTrackedEntity
{
    public Guid OwnerId { get; set; }

    [ForeignKey(nameof(OwnerId))]
    public User? Owner { get; set; }

    public IList<SavedTrack> Tracks { get; set; } = [];
}
