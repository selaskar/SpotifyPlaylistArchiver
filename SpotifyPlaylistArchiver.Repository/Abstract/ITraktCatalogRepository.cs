using SpotifyPlaylistArchiver.Models.Trakt;
using SpotifyPlaylistArchiver.Repository.Exceptions;

namespace SpotifyPlaylistArchiver.Repository.Abstract;

public interface ITraktCatalogRepository
{
    /// <exception cref="OperationCanceledException"/>
    /// <exception cref="RepositoryException"/>
    Task<Guid> SaveUser(User user, CancellationToken cancellationToken);
    
    /// <exception cref="OperationCanceledException"/>
    /// <exception cref="RepositoryException"/>
    Task SaveMetadata(Metadata metadata, CancellationToken cancellationToken);

    /// <exception cref="OperationCanceledException"/>
    /// <exception cref="RepositoryException"/>
    Task SaveCatalog(MediaCatalog catalog, CancellationToken cancellationToken);
}