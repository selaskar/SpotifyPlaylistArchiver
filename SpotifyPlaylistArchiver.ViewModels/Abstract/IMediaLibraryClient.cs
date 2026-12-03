using SpotifyPlaylistArchiver.Models.Trakt;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels.Abstract;

public interface IMediaLibraryClient
{
    /// <exception cref="MediaLibraryException" />
    /// <exception cref="AbstractLibraryException" />
    /// <exception cref="OperationCanceledException"/>
    Task<TraktUser> GetProfile(string userId, string accessToken, CancellationToken cancellationToken);

    /// <exception cref="MediaLibraryException" />
    /// <exception cref="AbstractLibraryException" />
    /// <exception cref="OperationCanceledException"/>
    Task<object[]> GetWatchedMedia(string accessToken, CancellationToken cancellationToken);
}