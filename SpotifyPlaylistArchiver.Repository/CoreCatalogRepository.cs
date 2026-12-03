using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SpotifyPlaylistArchiver.Repository.Abstract;
using SpotifyPlaylistArchiver.Repository.DbContexts;
using SpotifyPlaylistArchiver.Repository.Entities.Spotify;
using SpotifyPlaylistArchiver.Repository.Exceptions;

namespace SpotifyPlaylistArchiver.Repository;

internal sealed class CoreCatalogRepository(CoreCatalogDbContext dbContext, IMapper mapper) : ICoreCatalogRepository
{
    /// <inheritdoc/>
    public async Task SavePlaylist(Models.Spotify.Playlist playlist, CancellationToken cancellationToken)
    {
        try
        {
            IExecutionStrategy executionStrategy = dbContext.Database.CreateExecutionStrategy();

            await executionStrategy.ExecuteInTransactionAsync(async (ct) =>
            {
                User userEntity = await AddOrUpdateUser(playlist.Owner, ct);

                Playlist playlistEntity = await AddOrUpdatePlaylist(userEntity, playlist, ct);

                List<Guid> currentTrackIds = [];
                foreach (Models.Spotify.SavedTrack track in playlist.SavedTracks)
                {
                    Album albumEntity = await AddOrUpdateAlbum(track.Track.Album, ct);

                    Track trackEntity = await AddOrUpdateTrack(albumEntity.Id, track, ct);

                    SavedTrack savedTrackEntity = await AddOrUpdateSavedTrack(playlistEntity.Id, trackEntity.Id, track.AddedAt, ct);

                    currentTrackIds.Add(savedTrackEntity.Id);
                }

                await RemoveMissingSavedTracks(currentTrackIds, ct);

            }, (_) => Task.FromResult(false), cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new RepositoryException($"An error occurred while saving playlist ({playlist.Id}, {playlist.Name}) for user ({playlist.Owner.Id}).", ex);
        }
    }

    /// <inheritdoc/>
    public async Task SaveFavoriteAlbums(Models.Spotify.User user, Models.Spotify.SavedAlbum[] albums, CancellationToken cancellationToken)
    {
        try
        {
            IExecutionStrategy executionStrategy = dbContext.Database.CreateExecutionStrategy();

            await executionStrategy.ExecuteInTransactionAsync(async (ct) =>
            {
                User userEntity = await AddOrUpdateUser(user, ct);

                foreach (Models.Spotify.SavedAlbum album in albums)
                {
                    Album albumEntity = await AddOrUpdateAlbum(album.Album, ct);

                    await AddOrUpdateSavedAlbum(userEntity.Id, albumEntity.Id, album.AddedAt, ct);
                }
            }, (_) => Task.FromResult(false), cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new RepositoryException($"An error occurred while saving favorite albums of user ({user.Id}).", ex);
        }
    }


    /// <exception cref="RepositoryException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<User> AddOrUpdateUser(Models.Spotify.User user, CancellationToken cancellationToken)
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
    private async Task<Playlist> AddOrUpdatePlaylist(User userEntity, Models.Spotify.Playlist playlist, CancellationToken cancellationToken)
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
    private async Task<Album> AddOrUpdateAlbum(Models.Spotify.Album album, CancellationToken cancellationToken)
    {
        try
        {
            Album? albumEntity = await dbContext.Albums.SingleOrDefaultAsync(a => a.SpotifyId == album.Id && a.RemovedAt == null, cancellationToken);

            if (albumEntity == null)
            {
                albumEntity = mapper.Map<Album>(album);
                albumEntity.AddedAt = DateTimeOffset.UtcNow;

                await dbContext.Albums.AddAsync(albumEntity, cancellationToken);

                foreach (Models.Spotify.Artist artist in album.Artists)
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
    private async Task<AlbumArtist> AddOrUpdateAlbumArtist(Guid albumId, Models.Spotify.Artist artist, CancellationToken cancellationToken)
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
    private async Task<Track> AddOrUpdateTrack(Guid albumId, Models.Spotify.SavedTrack track, CancellationToken cancellationToken)
    {
        try
        {
            Track? trackEntity = await dbContext.Tracks.SingleOrDefaultAsync(t => t.SpotifyId == track.Track.Id && t.RemovedAt == null, cancellationToken);

            if (trackEntity == null)
            {
                trackEntity = mapper.Map<Track>(track.Track);
                trackEntity.AlbumId = albumId;

                await dbContext.Tracks.AddAsync(trackEntity, cancellationToken);

                foreach (Models.Spotify.Artist artist in track.Track.Artists)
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
    private async Task<SavedTrack> AddOrUpdateSavedTrack(Guid playlistId, Guid trackId, DateTimeOffset addedAt, CancellationToken cancellationToken)
    {
        try
        {
            SavedTrack? savedTrackEntity = await dbContext.SavedTracks.SingleOrDefaultAsync(st => st.TrackId == trackId && st.RemovedAt == null, cancellationToken);

            if (savedTrackEntity != null)
            {
                // If an existing track is removed and re-added between executions (without the opportunity to set a removal date), it makes sense to update its added date here.
                savedTrackEntity.AddedAt = savedTrackEntity.AddedAt;
            }
            else
            {
                savedTrackEntity = new()
                {
                    Id = Guid.NewGuid(),
                    TrackId = trackId,
                    PlaylistId = playlistId,
                    AddedAt = addedAt
                };

                await dbContext.SavedTracks.AddAsync(savedTrackEntity, cancellationToken);
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return savedTrackEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new RepositoryException($"Failed to add/update saved track ({trackId}) for playlist ({playlistId}).", ex);
        }
    }

    /// <exception cref="RepositoryException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<Artist> AddOrUpdateArtist(Models.Spotify.Artist artist, CancellationToken cancellationToken)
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

    /// <exception cref="RepositoryException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<SavedAlbum> AddOrUpdateSavedAlbum(Guid userId, Guid albumId, DateTimeOffset addedAt, CancellationToken cancellationToken)
    {
        try
        {
            SavedAlbum? savedAlbumEntity = await dbContext.SavedAlbums.SingleOrDefaultAsync(a => a.UserId == userId && a.AlbumId == albumId && a.RemovedAt == null, cancellationToken);

            if (savedAlbumEntity != null)
            {
                // If an existing favorite album is removed and re-added between executions (without the opportunity to set a removal date), it makes sense to update its added date here.
                savedAlbumEntity.AddedAt = savedAlbumEntity.AddedAt;
            }
            else
            {
                savedAlbumEntity = new()
                {
                    Id = Guid.NewGuid(),
                    AlbumId = albumId,
                    UserId = userId,
                    AddedAt = addedAt
                };

                await dbContext.SavedAlbums.AddAsync(savedAlbumEntity, cancellationToken);
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return savedAlbumEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new RepositoryException($"Failed to add/update saved album ({albumId}) for user ({userId}).", ex);
        }
    }

    /// <exception cref="OperationCanceledException"/>
    private async Task RemoveMissingSavedTracks(List<Guid> trackIds, CancellationToken cancellationToken)
    {
        SavedTrack[] missingTracks = await dbContext.SavedTracks.Where(t => !trackIds.Contains(t.Id) && t.RemovedAt == null)
            .ToArrayAsync(cancellationToken);

        if (missingTracks.Length == 0)
            return;

        DateTimeOffset now = DateTimeOffset.UtcNow;

        foreach (SavedTrack track in missingTracks)
            track.RemovedAt = now;

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
