using SpotifyPlaylistArchiver.Models.Trakt;
using SpotifyPlaylistArchiver.Repository.Exceptions;
using selaskar.Abstractions.Core.Exceptions;

namespace SpotifyPlaylistArchiver.Repository.Abstract;

public interface ITraktCatalogRepository
{
    /// <exception cref="RepositoryException"/>
    /// <exception cref="BoundedException"/>
    /// <exception cref="OperationCanceledException"/>
    Task<Guid> SaveUser(User user, CancellationToken cancellationToken);

    /// <exception cref="RepositoryException"/>
    /// <exception cref="BoundedException"/>
    /// <exception cref="OperationCanceledException"/>
    Task SaveMetadata(MediaMetadata metadata, CancellationToken cancellationToken);

    /// <exception cref="RepositoryException"/>
    /// <exception cref="BoundedException"/>
    /// <exception cref="OperationCanceledException"/>
    Task SaveCatalog(MediaCatalog catalog, CancellationToken cancellationToken);
}