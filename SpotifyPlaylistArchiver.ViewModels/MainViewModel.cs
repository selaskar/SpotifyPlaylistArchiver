using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Duende.IdentityModel.OidcClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Storage;
using OnlineProfile.Archiver.Common;
using SpotifyPlaylistArchiver.Models;
using SpotifyPlaylistArchiver.Repository.Abstract;
using SpotifyPlaylistArchiver.Repository.Exceptions;
using SpotifyPlaylistArchiver.ViewModels.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels;

public sealed partial class MainViewModel([FromKeyedServices(nameof(SupportedPlatforms.Spotify))] OidcClient client,
    IMusicLibraryClient musicLibraryClient,
    ICoreCatalogRepository coreCatalogRepository)
    : ObservableObject
{
    [ObservableProperty]
    public partial string? Message { get; set; }

    [RelayCommand]
    public async Task Authenticate()
    {
        string cacheDir = Path.Combine(FileSystem.Current.CacheDirectory, "spotify-refresh");

        Message = "Login Clicked";

        dynamic result;
        if (!File.Exists(cacheDir))
            result = await client.LoginAsync();
        else
        {
            var refresh = await File.ReadAllTextAsync(cacheDir);
            result = await client.RefreshTokenAsync(refresh);
        }

        if (result.IsError)
        {
            Message = result.Error;
            File.Delete(cacheDir);
            return;
        }

        CurrentAccessToken = result.AccessToken;

        if (!string.IsNullOrWhiteSpace(result.RefreshToken))
            await File.WriteAllTextAsync(cacheDir, result.RefreshToken);

        Message = "Music library authentication succeeded.";
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(FetchFavoritesCommand))]
    private partial string? CurrentAccessToken { get; set; }


    private bool CanFetchFavorites() => !string.IsNullOrEmpty(CurrentAccessToken);

    //TODO: bind the cancelation command to UI.
    [RelayCommand(CanExecute = nameof(CanFetchFavorites), IncludeCancelCommand = true)]
    public async Task FetchFavorites(CancellationToken cancellationToken)
    {
        Message = "Fetching of favorites from music library initiated.";

        try
        {
            User user = await musicLibraryClient.GetProfile(CurrentAccessToken!, cancellationToken);


            SavedTrack[] savedTracks = await musicLibraryClient.FetchFavoriteTracks(CurrentAccessToken!, cancellationToken);

            Favorites = new Playlist()
            {
                Id = "",
                Owner = user,
                Name = "Liked Songs",
                SavedTracks = savedTracks.Where(t => !t.Track.IsLocal).ToArray()
            };


            SavedAlbums = await musicLibraryClient.FetchFavoriteAlbums(CurrentAccessToken!, cancellationToken);

            Message = $"Fetched {Favorites.SavedTracks.Length} tracks and {SavedAlbums.Length} albums.";
        }
        catch (OperationCanceledException)
        {
            Message = "Fetching of favorites canceled.";
        }
        catch (MusicLibraryException ex)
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


    private bool CanSaveCatalog() => Favorites != null && SavedAlbums != null;

    [RelayCommand(CanExecute = nameof(CanSaveCatalog), IncludeCancelCommand = true)]
    public async Task SaveCatalog(CancellationToken cancellationToken)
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
