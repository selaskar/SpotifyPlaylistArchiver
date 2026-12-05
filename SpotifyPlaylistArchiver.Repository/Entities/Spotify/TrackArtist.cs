using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SpotifyPlaylistArchiver.Repository.Entities.Spotify;

[Index(nameof(TrackId), nameof(ArtistId), IsUnique = true)]
internal class TrackArtist : BaseEntity
{
    public Guid TrackId { get; set; }

    [ForeignKey(nameof(TrackId))]
    public Track? Track { get; set; }

    public Guid ArtistId { get; set; }

    [ForeignKey(nameof(ArtistId))]
    public Artist? Artist { get; set; }

}
