using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using selaskar.Abstractions.Core.Exceptions;
using SpotifyPlaylistArchiver.Repository.Abstract;
using SpotifyPlaylistArchiver.Repository.DbContexts;
using SpotifyPlaylistArchiver.Repository.Entities.Spotify;
using SpotifyPlaylistArchiver.Repository.Exceptions;

namespace SpotifyPlaylistArchiver.Repository;

//TODO: ren file
internal sealed class SpotifyCatalogRepository(SpotifyCatalogDbContext dbContext, IMapper mapper) : ISpotifyCatalogRepository
{
    /// <inheritdoc/>
    public async Task<Guid> SaveUser(Models.Spotify.User user, CancellationToken cancellationToken)
    {
        User userEntity = await AddOrUpdateUser(user, cancellationToken);
        return userEntity.Id;
    }

    /// <inheritdoc/>
    public async Task SavePlaylist(Guid userId, Models.Spotify.Playlist playlist, CancellationToken cancellationToken)
    {
        try
        {
            IExecutionStrategy executionStrategy = dbContext.Database.CreateExecutionStrategy();

            await executionStrategy.ExecuteInTransactionAsync(async (ct) =>
            {
                Playlist playlistEntity = await AddOrUpdatePlaylist(userId, playlist, ct);

                List<Guid> currentTrackIds = [];
                foreach (Models.Spotify.SavedTrack track in playlist.SavedTracks)
                {
                    Album albumEntity = await AddOrUpdateAlbum(track.Track.Album, ct);

                    Track trackEntity = await AddOrUpdateTrack(albumEntity.Id, track, ct);

                    SavedTrack savedTrackEntity = await AddOrUpdateSavedTrack(playlistEntity.Id, trackEntity.Id, track, ct);

                    currentTrackIds.Add(savedTrackEntity.Id);
                }

                await RemoveMissingSavedTracks(currentTrackIds, ct);

            }, (_) => Task.FromResult(false), cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new BoundedException($"An error occurred while saving playlist ({playlist.SpotifyId}, {playlist.Name}) for user ({playlist.OwnerSpotifyId}).", ex);
        }
    }

    /// <inheritdoc/>
    public async Task SaveFavoriteAlbums(Guid userId, Models.Spotify.SavedAlbum[] albums, CancellationToken cancellationToken)
    {
        try
        {
            IExecutionStrategy executionStrategy = dbContext.Database.CreateExecutionStrategy();

            await executionStrategy.ExecuteInTransactionAsync(async (ct) =>
            {
                List<Guid> currentAlbumIds = [];
                foreach (Models.Spotify.SavedAlbum album in albums)
                {
                    Album albumEntity = await AddOrUpdateAlbum(album.Album, ct);

                    await AddOrUpdateSavedAlbum(userId, albumEntity.Id, album, ct);
                }

                await RemoveMissingSavedAlbums(currentAlbumIds, ct);
            }, (_) => Task.FromResult(false), cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new BoundedException($"An error occurred while saving favorite albums of user ({userId}).", ex);
        }
    }


    /// <exception cref="RepositoryException"/>
    /// <exception cref="BoundedException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<User> AddOrUpdateUser(Models.Spotify.User user, CancellationToken cancellationToken)
    {
        try
        {
            User? userEntity = await dbContext.Users.SingleOrDefaultAsync(u => u.ExternalId == user.SpotifyId, cancellationToken);

            if (userEntity != null)
            {
                userEntity.Username = user.Username;
                userEntity.RemovedAt = null;
            }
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
            throw new BoundedException($"Failed to add/update user ({user.SpotifyId}, {user.Username}).", ex);
        }
    }

    /// <exception cref="RepositoryException"/>
    /// <exception cref="BoundedException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<Playlist> AddOrUpdatePlaylist(Guid userId, Models.Spotify.Playlist playlist, CancellationToken cancellationToken)
    {
        try
        {
            Playlist? playlistEntity = await dbContext.Playlists.SingleOrDefaultAsync(p => p.ExternalId == playlist.SpotifyId, cancellationToken);

            if (playlistEntity != null)
            {
                playlistEntity.Name = playlist.Name;
                playlistEntity.RemovedAt = null;
            }
            else
            {
                playlistEntity = mapper.Map<Playlist>(playlist);
                playlistEntity.AddedAt = DateTimeOffset.UtcNow;
                playlistEntity.OwnerId = userId;

                await dbContext.Playlists.AddAsync(playlistEntity, cancellationToken);
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return playlistEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new BoundedException($"Failed to add/update playlist ({playlist.SpotifyId}, {playlist.Name}).", ex);
        }
    }

    /// <exception cref="RepositoryException"/>
    /// <exception cref="BoundedException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<Album> AddOrUpdateAlbum(Models.Spotify.Album album, CancellationToken cancellationToken)
    {
        try
        {
            Album? albumEntity = await dbContext.Albums.SingleOrDefaultAsync(a => a.ExternalId == album.SpotifyId, cancellationToken);

            if (albumEntity != null)
            {
                albumEntity.Name = album.Name;
                albumEntity.RemovedAt = null;
            }
            else
            {
                albumEntity = mapper.Map<Album>(album);
                albumEntity.AddedAt = DateTimeOffset.UtcNow;

                await dbContext.Albums.AddAsync(albumEntity, cancellationToken);
            }
            await dbContext.SaveChangesAsync(cancellationToken);

            //TODO: we need to be able to remove artists from albums, when they are done so in the platform.
            foreach (Models.Spotify.Artist artist in album.Artists)
            {
                Artist artistEntity = await AddOrUpdateArtist(artist, cancellationToken);

                await EnsureAlbumArtist(albumEntity.Id, artistEntity.Id, cancellationToken);
            }

            return albumEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new BoundedException($"Failed to add/update album ({album.SpotifyId}, {album.Name}).", ex);
        }
    }

    /// <exception cref="RepositoryException"/>
    /// <exception cref="BoundedException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<Track> AddOrUpdateTrack(Guid albumId, Models.Spotify.SavedTrack track, CancellationToken cancellationToken)
    {
        try
        {
            Track? trackEntity = await dbContext.Tracks.SingleOrDefaultAsync(t => t.ExternalId == track.Track.SpotifyId, cancellationToken);

            if (trackEntity != null)
            {
                trackEntity.Name = trackEntity.Name;
                trackEntity.RemovedAt = null;
            }
            else
            {
                trackEntity = mapper.Map<Track>(track.Track);
                trackEntity.AlbumId = albumId;

                await dbContext.Tracks.AddAsync(trackEntity, cancellationToken);
            }
            await dbContext.SaveChangesAsync(cancellationToken);

            //TODO: we need to be able to remove artists from tracks, when they are done so in the platform.
            foreach (Models.Spotify.Artist artist in track.Track.Artists)
            {
                Artist artistEntity = await AddOrUpdateArtist(artist, cancellationToken);

                await EnsureTrackArtist(trackEntity.Id, artistEntity.Id, cancellationToken);
            }


            return trackEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new BoundedException($"Failed to add/update track ({track.Track.SpotifyId}).", ex);
        }
    }

    /// <exception cref="RepositoryException"/>
    /// <exception cref="BoundedException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<AlbumArtist> EnsureAlbumArtist(Guid albumId, Guid artistId, CancellationToken cancellationToken)
    {
        try
        {
            AlbumArtist? albumArtistEntity = await dbContext.AlbumArtists.SingleOrDefaultAsync(aa => aa.AlbumId == albumId && aa.ArtistId == artistId, cancellationToken);

            if (albumArtistEntity == null)
            {
                albumArtistEntity = new AlbumArtist()
                {
                    Id = Guid.NewGuid(),
                    AlbumId = albumId,
                    ArtistId = artistId,
                };

                await dbContext.AlbumArtists.AddAsync(albumArtistEntity, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return albumArtistEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new BoundedException($"Failed to ensure existence of album artist ({artistId}) for album ({albumId}).", ex);
        }
    }

    /// <exception cref="RepositoryException"/>
    /// <exception cref="BoundedException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<TrackArtist> EnsureTrackArtist(Guid trackId, Guid artistId, CancellationToken cancellationToken)
    {
        try
        {
            TrackArtist? trackArtistEntity = await dbContext.TrackArtists.SingleOrDefaultAsync(ta => ta.TrackId == trackId && ta.ArtistId == artistId, cancellationToken);

            if (trackArtistEntity == null)
            {
                trackArtistEntity = new()
                {
                    Id = Guid.NewGuid(),
                    TrackId = trackId,
                    ArtistId = artistId,
                };

                await dbContext.TrackArtists.AddAsync(trackArtistEntity, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return trackArtistEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new RepositoryException($"Failed to ensure existence of track artist ({artistId} for track {trackId}).", ex);
        }
    }

    /// <exception cref="RepositoryException"/>
    /// <exception cref="BoundedException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<Artist> AddOrUpdateArtist(Models.Spotify.Artist artist, CancellationToken cancellationToken)
    {
        try
        {
            Artist? artistEntity = await dbContext.Artists.SingleOrDefaultAsync(a => a.ExternalId == artist.SpotifyId, cancellationToken);

            if (artistEntity != null)
            {
                artistEntity.Name = artist.Name;
                artistEntity.RemovedAt = null;
            }
            else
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
            throw new BoundedException($"Failed to add/update artist ({artist.SpotifyId}, {artist.Name}).", ex);
        }
    }

    /// <exception cref="RepositoryException"/>
    /// <exception cref="BoundedException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<SavedAlbum> AddOrUpdateSavedAlbum(Guid userId, Guid albumId, Models.Spotify.SavedAlbum savedAlbum, CancellationToken cancellationToken)
    {
        try
        {
            SavedAlbum? savedAlbumEntity = await dbContext.SavedAlbums.SingleOrDefaultAsync(a => a.UserId == userId && a.AlbumId == albumId && a.RemovedAt == null, cancellationToken);

            if (savedAlbumEntity != null)
            {
                // If an existing favorite album is removed and re-added between executions (without the opportunity to set a removal date), it makes sense to update its added date here.
                // See the unique key constraint on the SavedAlbum entity.
                savedAlbumEntity.AddedAt = savedAlbum.AddedAt;
            }
            else
            {
                savedAlbumEntity = new()
                {
                    Id = Guid.NewGuid(),
                    AlbumId = albumId,
                    UserId = userId,
                    AddedAt = savedAlbum.AddedAt
                };

                await dbContext.SavedAlbums.AddAsync(savedAlbumEntity, cancellationToken);
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return savedAlbumEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new BoundedException($"Failed to add/update saved album ({albumId}) for user ({userId}).", ex);
        }
    }

    /// <exception cref="RepositoryException"/>
    /// <exception cref="BoundedException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task<SavedTrack> AddOrUpdateSavedTrack(Guid playlistId, Guid trackId, Models.Spotify.SavedTrack savedTrack, CancellationToken cancellationToken)
    {
        try
        {
            SavedTrack? savedTrackEntity = await dbContext.SavedTracks.SingleOrDefaultAsync(st => st.PlaylistId == playlistId && st.TrackId == trackId && st.RemovedAt == null, cancellationToken);

            if (savedTrackEntity != null)
            {
                // If an existing track is removed and re-added between executions (without the opportunity to set a removal date), it makes sense to update its added date here.
                // See the uniqueness decision note on the entity class.
                savedTrackEntity.AddedAt = savedTrack.AddedAt;
            }
            else
            {
                savedTrackEntity = new()
                {
                    Id = Guid.NewGuid(),
                    TrackId = trackId,
                    PlaylistId = playlistId,
                    AddedAt = savedTrack.AddedAt
                };

                await dbContext.SavedTracks.AddAsync(savedTrackEntity, cancellationToken);
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return savedTrackEntity;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not RepositoryException)
        {
            throw new BoundedException($"Failed to add/update saved track ({trackId}) for playlist ({playlistId}).", ex);
        }
    }


    /// <exception cref="DbUpdateException"/>
    /// <exception cref="DbUpdateConcurrencyException"/>
    /// <exception cref="OperationCanceledException"/>
    private async Task RemoveMissingSavedAlbums(List<Guid> albumIds, CancellationToken cancellationToken)
    {
        SavedAlbum[] missingAlbums = await dbContext.SavedAlbums.Where(t => !albumIds.Contains(t.Id) && t.RemovedAt == null)
            .ToArrayAsync(cancellationToken);

        if (missingAlbums.Length == 0)
            return;

        DateTimeOffset now = DateTimeOffset.UtcNow;

        foreach (SavedAlbum album in missingAlbums)
            album.RemovedAt = now;

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <exception cref="DbUpdateException"/>
    /// <exception cref="DbUpdateConcurrencyException"/>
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
