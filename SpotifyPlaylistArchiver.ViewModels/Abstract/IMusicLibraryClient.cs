using SpotifyPlaylistArchiver.Models;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels.Abstract;

public interface IMusicLibraryClient
{
    /// <exception cref="MusicLibraryException" />
    /// <exception cref="OperationCanceledException"/>
    Task<User> GetProfile(string accessToken, CancellationToken cancellationToken);

    /// <exception cref="MusicLibraryException" />
    /// <exception cref="OperationCanceledException"/>
    Task<SavedTrack[]> FetchFavorites(string accessToken, CancellationToken cancellationToken);
}
