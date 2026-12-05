using System.ComponentModel.DataAnnotations.Schema;

namespace SpotifyPlaylistArchiver.Repository.Entities.Spotify;

// Spotify allows a user to save the same track to a playlist multiple times.
internal class SavedTrack : TrackedEntity
{
    public Guid TrackId { get; set; }

    [ForeignKey(nameof(TrackId))]
    public Track? Track { get; set; }

    public Guid PlaylistId { get; set; }

    [ForeignKey(nameof(PlaylistId))]
    public Playlist? Playlist { get; set; }
}
