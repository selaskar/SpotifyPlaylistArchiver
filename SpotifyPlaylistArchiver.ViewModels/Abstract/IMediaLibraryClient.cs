using selaskar.Abstractions.Core.Exceptions;
using SpotifyPlaylistArchiver.Models.Trakt;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels.Abstract;

public interface IMediaLibraryClient
{
    /// <exception cref="AbstractLibraryException" />
    /// <exception cref="BoundedException" />
    /// <exception cref="OperationCanceledException"/>
    Task<User> GetProfile(string userId, string accessToken, CancellationToken cancellationToken);

    /// <exception cref="AbstractLibraryException" />
    /// <exception cref="BoundedException" />
    /// <exception cref="OperationCanceledException"/>
    Task<MediaMetadata> GetMetadata(string accessToken, CancellationToken cancellationToken);

    /// <exception cref="AbstractLibraryException" />
    /// <exception cref="BoundedException" />
    /// <exception cref="OperationCanceledException"/>
    Task<MediaCatalog> GetCatalog(User owner, string accessToken, CancellationToken cancellationToken);
}