using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SpotifyPlaylistArchiver.Repository.Abstract;
using SpotifyPlaylistArchiver.Repository.DbContexts;
using SpotifyPlaylistArchiver.Repository.Entities;
using SpotifyPlaylistArchiver.Repository.Exceptions;

namespace SpotifyPlaylistArchiver.Repository;

internal sealed class CoreCatalogRepository(CoreCatalogDbContext dbContext, IMapper mapper) : ICoreCatalogRepository
{
    /// <inheritdoc/>
    public async Task SaveCatalog(Models.Playlist playlist, CancellationToken cancellationToken)
    {
        try
        {
            IExecutionStrategy executionStrategy = dbContext.Database.CreateExecutionStrategy();

            await executionStrategy.ExecuteInTransactionAsync(async (ct) =>
            {
                User userEntity = await AddOrUpdateUser(playlist.Owner, ct);

                Playlist playlistEntity = await AddOrUpdatePlaylist(userEntity, playlist, ct);

                List<Guid> currentTrackIds = [];
                foreach (Models.SavedTrack track in playlist.SavedTracks)
                {
                    Album albumEntity = await AddOrUpdateAlbum(track.Track.Album, ct);

                    Track trackEntity = await AddOrUpdateTrack(albumEntity.Id, playlistEntity.Id, track, ct);

                    currentTrackIds.Add(trackEntity.Id);
                }

                await RemoveMissingTracks(currentTrackIds, ct);

            }, (_) => Task.FromResult(false), cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new RepositoryException("An error occurred while saving catalog.", ex);
        }
    }

    /// <exception cref="RepositoryException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<User> AddOrUpdateUser(Models.User user, CancellationToken cancellationToken)
    {
        try
        {
            User? userEntity = await dbContext.Users.SingleOrDefaultAsync(u => u.SpotifyId == user.Id && u.RemovedAt == null, cancellationToken);

            if (userEntity != null)
                userEntity.Username = user.Username;
            else
            {
                userEntity = mapper.Map<User>(user);
                userEntity.AddedAt = DateTimeOffset.UtcNow;

                await dbContext.Users.AddAsync(userEntity, cancellationToken);
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return userEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new RepositoryException($"Failed to add/update user ({user.Id}, {user.Username}).", ex);
        }
    }

    /// <exception cref="RepositoryException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<Playlist> AddOrUpdatePlaylist(User userEntity, Models.Playlist playlist, CancellationToken cancellationToken)
    {
        try
        {
            Playlist? playlistEntity = await dbContext.Playlists.SingleOrDefaultAsync(p => p.SpotifyId == playlist.Id && p.RemovedAt == null, cancellationToken);

            if (playlistEntity != null)
                playlistEntity.Name = playlist.Name;
            else
            {
                playlistEntity = mapper.Map<Playlist>(playlist);
                playlistEntity.AddedAt = DateTimeOffset.UtcNow;
                playlistEntity.OwnerId = userEntity.Id;

                await dbContext.Playlists.AddAsync(playlistEntity, cancellationToken);
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return playlistEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new RepositoryException($"Failed to add/update playlist ({playlist.Id}, {playlist.Name}).", ex);
        }
    }

    /// <exception cref="RepositoryException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<Album> AddOrUpdateAlbum(Models.Album album, CancellationToken cancellationToken)
    {
        try
        {
            Album? albumEntity = await dbContext.Albums.SingleOrDefaultAsync(a => a.SpotifyId == album.Id && a.RemovedAt == null, cancellationToken);

            if (albumEntity == null)
            {
                albumEntity = mapper.Map<Album>(album);
                albumEntity.AddedAt = DateTimeOffset.UtcNow;

                await dbContext.Albums.AddAsync(albumEntity, cancellationToken);

                foreach (Models.Artist artist in album.Artists)
                    await AddOrUpdateAlbumArtist(albumEntity.Id, artist, cancellationToken);

                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return albumEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new RepositoryException($"Failed to add/update album ({album.Id}, {album.Name}).", ex);
        }
    }

    /// <exception cref="RepositoryException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<AlbumArtist> AddOrUpdateAlbumArtist(Guid albumId, Models.Artist artist, CancellationToken cancellationToken)
    {
        try
        {
            Artist artistEntity = await AddOrUpdateArtist(artist, cancellationToken);

            AlbumArtist? albumArtistEntity = await dbContext.AlbumArtists.SingleOrDefaultAsync(aa => aa.AlbumId == albumId && aa.ArtistId == artistEntity.Id, cancellationToken);

            if (albumArtistEntity == null)
            {
                albumArtistEntity = new AlbumArtist()
                {
                    Id = Guid.NewGuid(),
                    AlbumId = albumId,
                    ArtistId = artistEntity.Id,
                };

                await dbContext.AlbumArtists.AddAsync(albumArtistEntity, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return albumArtistEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new RepositoryException($"Failed to add/update artist ({artist.Id}, {artist.Name}) for album ({albumId}).", ex);
        }
    }

    /// <exception cref="RepositoryException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<Track> AddOrUpdateTrack(Guid albumId, Guid playlistId, Models.SavedTrack track, CancellationToken cancellationToken)
    {
        try
        {
            Track? trackEntity = await dbContext.Tracks.SingleOrDefaultAsync(t => t.SpotifyId == track.Track.Id && t.RemovedAt == null, cancellationToken);

            if (trackEntity != null)
            {
                // If an existing track is removed and re-added between executions (without the opportunity to set a remove date), it makes sense to update its added date here.
                trackEntity.AddedAt = track.AddedAt;
            }
            else
            {
                trackEntity = mapper.Map<Track>(track);
                trackEntity.AlbumId = albumId;
                trackEntity.PlaylistId = playlistId;

                await dbContext.Tracks.AddAsync(trackEntity, cancellationToken);

                foreach (Models.Artist artist in track.Track.Artists)
                {
                    Artist artistEntity = await AddOrUpdateArtist(artist, cancellationToken);

                    await AddTrackArtist(trackEntity.Id, artistEntity.Id, cancellationToken);
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return trackEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new RepositoryException($"Failed to add/update track ({track.Track.Id}).", ex);
        }
    }

    /// <exception cref="RepositoryException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<Artist> AddOrUpdateArtist(Models.Artist artist, CancellationToken cancellationToken)
    {
        try
        {
            Artist? artistEntity = await dbContext.Artists.SingleOrDefaultAsync(a => a.SpotifyId == artist.Id, cancellationToken);

            if (artistEntity == null)
            {
                artistEntity = mapper.Map<Artist>(artist);
                artistEntity.AddedAt = DateTimeOffset.UtcNow;

                await dbContext.Artists.AddAsync(artistEntity, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return artistEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new RepositoryException($"Failed to add/update artist ({artist.Id}, {artist.Name}).", ex);
        }
    }

    /// <exception cref="RepositoryException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<TrackArtist> AddTrackArtist(Guid trackId, Guid artistId, CancellationToken cancellationToken)
    {
        try
        {
            TrackArtist trackArtistEntity = new()
            {
                Id = Guid.NewGuid(),
                TrackId = trackId,
                ArtistId = artistId,
            };

            await dbContext.TrackArtists.AddAsync(trackArtistEntity, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            return trackArtistEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new RepositoryException($"Failed to add track artist ({artistId} for track {trackId}).", ex);
        }
    }


    /// <exception cref="OperationCanceledException"/>
    private async Task RemoveMissingTracks(List<Guid> trackIds, CancellationToken cancellationToken)
    {
        Track[] missingTracks = await dbContext.Tracks.Where(t => !trackIds.Contains(t.Id) && t.RemovedAt == null)
            .ToArrayAsync(cancellationToken);

        if (missingTracks.Length == 0)
            return;

        DateTimeOffset now = DateTimeOffset.UtcNow;

        foreach (Track track in missingTracks)
            track.RemovedAt = now;

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
