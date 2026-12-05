using SpotifyPlaylistArchiver.Models.Trakt;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels.Abstract;

public interface IMediaLibraryClient
{
    /// <exception cref="MediaLibraryException" />
    /// <exception cref="AbstractLibraryException" />
    /// <exception cref="OperationCanceledException"/>
    Task<User> GetProfile(string userId, string accessToken, CancellationToken cancellationToken);

    /// <exception cref="MediaLibraryException" />
    /// <exception cref="AbstractLibraryException" />
    /// <exception cref="OperationCanceledException"/>
    Task<Metadata> GetMetadata(string accessToken, CancellationToken cancellationToken);

    /// <exception cref="MediaLibraryException" />
    /// <exception cref="AbstractLibraryException" />
    /// <exception cref="OperationCanceledException"/>
    Task<MediaCatalog> GetCatalog(User owner, string accessToken, CancellationToken cancellationToken);
}