using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SpotifyPlaylistArchiver.Repository.Entities.Spotify;

namespace SpotifyPlaylistArchiver.Repository.EntityConfigurations.Spotify;

internal sealed class SavedAlbumConfiguration : IEntityTypeConfiguration<SavedAlbum>
{
    public void Configure(EntityTypeBuilder<SavedAlbum> builder)
    {
        // A user shouldn't be able to simultaneously save the same album more than once.
        // However, they can add and remove the same album multiple times.
        builder.HasIndex(x => new { x.AlbumId, x.UserId, x.RemovedAt })
            .IsUnique()
            .HasFilter("[RemovedAt] IS NULL");
    }
}
