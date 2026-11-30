using SpotifyPlaylistArchiver.Models;

namespace SpotifyPlaylistArchiver.ViewModels.Abstract;

public interface IMusicLibraryClient
{
    /// <exception cref="OperationCanceledException"/>
    Task<(string? ErrorMessage, SavedTrack[]? savedTracks)> FetchFavorites(string accessToken, CancellationToken cancellationToken);
}
