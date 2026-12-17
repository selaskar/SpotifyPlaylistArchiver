using Microsoft.EntityFrameworkCore;
using OnlineProfileArchiver.Common.Enums;
using SpotifyPlaylistArchiver.Repository.Entities.Trakt;

namespace SpotifyPlaylistArchiver.Repository.DbContexts;

internal sealed class TraktCatalogDbContext(DbContextOptions<TraktCatalogDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema(nameof(SupportedPlatforms.Trakt));

        //TODO: indices

        // Note that we implicitly use TPC mapping strategy for all entities.
    }
}
