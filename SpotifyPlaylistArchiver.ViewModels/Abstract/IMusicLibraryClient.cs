using SpotifyPlaylistArchiver.Models.Spotify;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels.Abstract;

public interface IMusicLibraryClient
{
    /// <exception cref="MusicLibraryException" />
    /// <exception cref="AbstractLibraryException" />
    /// <exception cref="OperationCanceledException"/>
    Task<User> GetProfile(string accessToken, CancellationToken cancellationToken);

    /// <exception cref="MusicLibraryException" />
    /// <exception cref="AbstractLibraryException" />
    /// <exception cref="OperationCanceledException"/>
    Task<SavedTrack[]> FetchFavoriteTracks(string accessToken, CancellationToken cancellationToken);

    /// <exception cref="MusicLibraryException" />
    /// <exception cref="AbstractLibraryException" />
    /// <exception cref="OperationCanceledException"/>
    Task<SavedAlbum[]> FetchFavoriteAlbums(string accessToken, CancellationToken cancellationToken);
}
