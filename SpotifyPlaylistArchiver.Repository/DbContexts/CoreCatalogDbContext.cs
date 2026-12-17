using Microsoft.EntityFrameworkCore;
using OnlineProfileArchiver.Common.Enums;
using SpotifyPlaylistArchiver.Repository.Entities.Spotify;

namespace SpotifyPlaylistArchiver.Repository.DbContexts;

//TODO: ren file
internal sealed class SpotifyCatalogDbContext(DbContextOptions<SpotifyCatalogDbContext> options) : DbContext(options)
{
    internal DbSet<Album> Albums { get; set; }

    internal DbSet<AlbumArtist> AlbumArtists { get; set; }

    internal DbSet<Artist> Artists { get; set; }

    internal DbSet<Playlist> Playlists { get; set; }

    internal DbSet<SavedAlbum> SavedAlbums { get; set; }

    internal DbSet<SavedTrack> SavedTracks { get; set; }

    internal DbSet<Track> Tracks { get; set; }

    internal DbSet<TrackArtist> TrackArtists { get; set; }

    internal DbSet<User> Users { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema(nameof(SupportedPlatforms.Spotify));

        // Note that we implicitly use TPC mapping strategy for all entities.
    }
}
