using selaskar.Abstractions.Core.Exceptions;
using SpotifyPlaylistArchiver.Models.Spotify;
using SpotifyPlaylistArchiver.Repository.Exceptions;

namespace SpotifyPlaylistArchiver.Repository.Abstract;

//TODO: ren file
public interface ISpotifyCatalogRepository
{
    /// <exception cref="RepositoryException"/>
    /// <exception cref="BoundedException"/>
    /// <exception cref="OperationCanceledException"/>
    Task<Guid> SaveUser(User user, CancellationToken cancellationToken);

    /// <exception cref="RepositoryException"/>
    /// <exception cref="BoundedException"/>
    /// <exception cref="OperationCanceledException"/>
    Task SavePlaylist(Guid userId, Playlist playlist, CancellationToken cancellationToken);

    /// <exception cref="BoundedException"/>
    /// <exception cref="RepositoryException"/>
    /// <exception cref="OperationCanceledException"/>
    Task SaveFavoriteAlbums(Guid userId, SavedAlbum[] albums, CancellationToken cancellationToken);
}
