using SpotifyPlaylistArchiver.Models.Spotify;
using SpotifyPlaylistArchiver.Repository.Exceptions;

namespace SpotifyPlaylistArchiver.Repository.Abstract;

//TODO: ren file
public interface ISpotifyCatalogRepository
{
    /// <exception cref="OperationCanceledException"/>
    /// <exception cref="RepositoryException"/>
    Task<Guid> SaveUser(User user, CancellationToken cancellationToken);

    /// <exception cref="OperationCanceledException"/>
    /// <exception cref="RepositoryException"/>
    Task SavePlaylist(Guid userId, Playlist playlist, CancellationToken cancellationToken);

    /// <exception cref="OperationCanceledException"/>
    /// <exception cref="RepositoryException"/>
    Task SaveFavoriteAlbums(Guid userId, SavedAlbum[] albums, CancellationToken cancellationToken);
}
