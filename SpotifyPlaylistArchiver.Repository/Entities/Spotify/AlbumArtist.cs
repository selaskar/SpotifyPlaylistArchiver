using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SpotifyPlaylistArchiver.Repository.Entities.Spotify;

[Index(nameof(AlbumId), nameof(ArtistId), IsUnique = true)]
internal class AlbumArtist : BaseEntity
{
    public Guid AlbumId { get; set; }

    [ForeignKey(nameof(AlbumId))]
    public Album? Album { get; set; }

    public Guid ArtistId { get; set; }

    [ForeignKey(nameof(ArtistId))]
    public Artist? Artist { get; set; }

}
