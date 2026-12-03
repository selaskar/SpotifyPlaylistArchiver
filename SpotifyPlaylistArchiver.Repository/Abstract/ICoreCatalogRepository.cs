using SpotifyPlaylistArchiver.Models.Spotify;
using SpotifyPlaylistArchiver.Repository.Exceptions;

namespace SpotifyPlaylistArchiver.Repository.Abstract;

public interface ICoreCatalogRepository
{
    /// <exception cref="OperationCanceledException"/>
    /// <exception cref="RepositoryException"/>
    Task SavePlaylist(Playlist playlist, CancellationToken cancellationToken);

    /// <exception cref="OperationCanceledException"/>
    /// <exception cref="RepositoryException"/>
    Task SaveFavoriteAlbums(User user, SavedAlbum[] albums, CancellationToken cancellationToken);
}