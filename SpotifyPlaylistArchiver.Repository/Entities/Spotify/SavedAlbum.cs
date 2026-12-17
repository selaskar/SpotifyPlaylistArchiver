using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using SpotifyPlaylistArchiver.Repository.EntityConfigurations.Spotify;

namespace SpotifyPlaylistArchiver.Repository.Entities.Spotify;

[EntityTypeConfiguration(typeof(SavedAlbumConfiguration))]
internal class SavedAlbum : TrackedEntity
{
    public Guid AlbumId { get; set; }

    [ForeignKey(nameof(AlbumId))]
    public Album? Album { get; set; }

    public Guid UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }
}
