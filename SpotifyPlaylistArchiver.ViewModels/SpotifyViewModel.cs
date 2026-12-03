using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Duende.IdentityModel.OidcClient;
using Microsoft.Extensions.DependencyInjection;
using OnlineProfileArchiver.Common;
using SpotifyPlaylistArchiver.Models.Spotify;
using SpotifyPlaylistArchiver.Repository.Abstract;
using SpotifyPlaylistArchiver.Repository.Exceptions;
using SpotifyPlaylistArchiver.ViewModels.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels;

public sealed partial class SpotifyViewModel([FromKeyedServices(nameof(SupportedPlatforms.Spotify))] OidcClient client,
    IMusicLibraryClient musicLibraryClient,
    ICoreCatalogRepository coreCatalogRepository)
    : ArchiverViewModelBase(client)
{
    private protected override SupportedPlatforms Platform => SupportedPlatforms.Spotify;

    private protected override async Task FetchProfile(CancellationToken cancellationToken)
    {
        Message = "Fetching of favorites from music library initiated.";

        try
        {
            User user = await musicLibraryClient.GetProfile(AuthenticationResult?.AccessToken!, cancellationToken);


            SavedTrack[] savedTracks = await musicLibraryClient.FetchFavoriteTracks(AuthenticationResult?.AccessToken!, cancellationToken);

            Favorites = new Playlist()
            {
                Id = "",
                Owner = user,
                Name = "Liked Songs",
                SavedTracks = savedTracks.Where(t => !t.Track.IsLocal).ToArray()
            };


            SavedAlbums = await musicLibraryClient.FetchFavoriteAlbums(AuthenticationResult?.AccessToken!, cancellationToken);

            Message = $"Fetched {Favorites.SavedTracks.Length} tracks and {SavedAlbums.Length} albums.";
        }
        catch (OperationCanceledException)
        {
            Message = "Fetching of favorites canceled.";
        }
        catch (AbstractLibraryException ex)
        {
            Message = ex.ToString();
        }
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCatalogCommand))]
    private partial Playlist? Favorites { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCatalogCommand))]
    private partial SavedAlbum[]? SavedAlbums { get; set; }


    private protected override bool CanSaveCatalog() => Favorites != null && SavedAlbums != null;

    private protected override async Task SaveCatalog(CancellationToken cancellationToken)
    {
        try
        {
            if (CooldownEnd > DateTimeOffset.UtcNow)
            {
                Message = $"Database authentication cooldown is in effect. Please wait until {CooldownEnd.Value.LocalDateTime:G} (UTC{CooldownEnd.Value.LocalDateTime:%K}) or restart the application.";
                return;
            }

            Message = "Catalog update initiated.";

            await coreCatalogRepository.SavePlaylist(Favorites!, cancellationToken);
            await coreCatalogRepository.SaveFavoriteAlbums(Favorites!.Owner, SavedAlbums!, cancellationToken);

            Message = "Catalog updated.";
        }
        catch (OperationCanceledException)
        {
            Message = "Catalog update canceled.";
        }
        catch (RepositoryException ex)
        {
            Message = ex.ToString();
        }
    }


    // Device code flow authentication process cannot be properly canceled at the moment.
    // This variable holds the earliest time it can be re-attempted.
    // 
    // However, if the user completes the authentication despite canceling the save catalog attempt, the actual authentication will go through.
    // In that case, this flag will wrongfully delay the next attempt. 
    // The user has the option to restart the application or wait for the cooldown to end.
    // After that, the next save catalog attempt will go through without prompting authentication.
    private DateTimeOffset? CooldownEnd;

    public void SetCooldown(DateTimeOffset end) => CooldownEnd = end;
}
