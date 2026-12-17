using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineProfileArchiver.Common.Enums;
using SpotifyPlaylistArchiver.Models.Spotify;
using SpotifyPlaylistArchiver.Repository.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Abstract;

namespace SpotifyPlaylistArchiver.ViewModels;

public sealed partial class SpotifyViewModel(ILoggerFactory loggerFactory,
    [FromKeyedServices(nameof(SupportedPlatforms.Spotify))] IAuthenticationClient authenticationClient,
    IMusicLibraryClient musicLibraryClient,
    ISpotifyCatalogRepository spotifyCatalogRepository)
    : ArchiverViewModelBase(loggerFactory, authenticationClient)
{
    private protected override SupportedPlatforms Platform => SupportedPlatforms.Spotify;


    /// <inheritdoc/>
    private protected override async Task FetchCatalogImp(CancellationToken cancellationToken)
    {
        User = await musicLibraryClient.GetProfile(AuthenticationResult?.AccessToken!, cancellationToken);


        SavedTrack[] savedTracks = await musicLibraryClient.FetchFavoriteTracks(AuthenticationResult?.AccessToken!, cancellationToken);

        Favorites = new Playlist()
        {
            SpotifyId = "",
            OwnerSpotifyId = User.SpotifyId,
            Name = "Liked Songs",
            SavedTracks = savedTracks.Where(t => !t.Track.IsLocal).ToArray()
        };


        SavedAlbums = await musicLibraryClient.FetchFavoriteAlbums(AuthenticationResult?.AccessToken!, cancellationToken);

        Message = $"Fetched {Favorites.SavedTracks.Length} tracks and {SavedAlbums.Length} albums.";
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCatalogCommand))]
    private partial User? User { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCatalogCommand))]
    private partial Playlist? Favorites { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCatalogCommand))]
    private partial SavedAlbum[]? SavedAlbums { get; set; }


    private protected override bool CanSaveCatalog() => User!= null && Favorites != null && SavedAlbums != null;


    /// <inheritdoc/>
    private protected override async Task SaveCatalogImp(CancellationToken cancellationToken)
    {
        Guid userId = await spotifyCatalogRepository.SaveUser(User!, cancellationToken);
        await spotifyCatalogRepository.SavePlaylist(userId, Favorites!, cancellationToken);
        await spotifyCatalogRepository.SaveFavoriteAlbums(userId, SavedAlbums!, cancellationToken);
    }
}
