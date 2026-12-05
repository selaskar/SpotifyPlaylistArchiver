using System.ComponentModel.DataAnnotations.Schema;

namespace SpotifyPlaylistArchiver.Repository.Entities.Spotify;

// Probably, it's a good idea to not limit the number of allowed tracks with the same name under the same album.
internal class Track : NamedTrackedEntity
{
    public Guid AlbumId { get; set; }

    [ForeignKey(nameof(AlbumId))]
    public Album? Album { get; set; }

    public IList<TrackArtist> Artists { get; set; } = [];
}
