using System.ComponentModel.DataAnnotations.Schema;

namespace SpotifyPlaylistArchiver.Repository.Entities;

internal class Track : NamedTrackedEntity
{
    public Guid PlaylistId { get; set; }

    [ForeignKey(nameof(PlaylistId))]
    public Playlist? Playlist { get; set; }

    public Guid AlbumId { get; set; }

    [ForeignKey(nameof(AlbumId))]
    public Album? Album { get; set; }

    public IList<TrackArtist> Artists { get; set; } = [];
}
