using System.IdentityModel.Tokens.Jwt;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Duende.IdentityModel.OidcClient;
using Microsoft.Maui.Storage;
using OnlineProfileArchiver.Common;
using SpotifyPlaylistArchiver.Models.Spotify;
using SpotifyPlaylistArchiver.Repository.Exceptions;
using SpotifyPlaylistArchiver.ViewModels.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels;

public abstract partial class ArchiverViewModelBase(OidcClient client) : ObservableObject
{
    private protected abstract SupportedPlatforms Platform { get; }


    [ObservableProperty]
    public partial string? Message { get; set; }

    [RelayCommand]
    public async Task Authenticate()
    {
        string cacheDir = Path.Combine(FileSystem.Current.CacheDirectory, "refresh");
        string cacheFile = Path.Combine(cacheDir, Platform.ToString());
        Directory.CreateDirectory(cacheDir);

        Message = "Login Clicked";

        Result result;
        if (!File.Exists(cacheFile))
            result = await client.LoginAsync();
        else
        {
            string refresh = await File.ReadAllTextAsync(cacheFile);
            result = await client.RefreshTokenAsync(refresh);
        }

        if (result.IsError)
        {
            Message = $"{result.Error} - {result.ErrorDescription}";
            File.Delete(cacheFile);
            return;
        }

        dynamic dynamicResult = result;

        AuthenticationResult = new AuthenticationResult()
        {
            // Login result has a User field, but refresh result doesn't, even though it has identity token field, too.
            Subject = dynamicResult.IdentityToken != null ? new JwtSecurityTokenHandler().ReadJwtToken(dynamicResult.IdentityToken).Subject : null,
            AccessToken = dynamicResult.AccessToken
        };

        if (!string.IsNullOrWhiteSpace(dynamicResult.RefreshToken))
            await File.WriteAllTextAsync(cacheFile, dynamicResult.RefreshToken);

        Message = "Authentication succeeded.";
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(FetchCatalogCommand))]
    private protected partial AuthenticationResult? AuthenticationResult { get; private set; }


    private bool CanFetchCatalog() => !string.IsNullOrEmpty(AuthenticationResult?.AccessToken);

    //TODO: bind the cancelation command to UI.
    [RelayCommand(CanExecute = nameof(CanFetchCatalog), IncludeCancelCommand = true)]
    private async Task FetchCatalog(CancellationToken cancellationToken)
    {
        Message = "Fetching of catalog initiated.";

        try
        {
            await FetchCatalogImp(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            Message = "Fetching of catalog canceled.";
        }
        catch (AbstractLibraryException ex)
        {
            Message = ex.ToString();
        }
    }

    /// <exception cref="AbstractLibraryException" />
    /// <exception cref="OperationCanceledException"/>
    private protected abstract Task FetchCatalogImp(CancellationToken cancellationToken);


    private protected abstract bool CanSaveCatalog();

    [RelayCommand(CanExecute = nameof(CanSaveCatalog), IncludeCancelCommand = true)]
    private async Task SaveCatalog(CancellationToken cancellationToken)
    {
        try
        {
            if (CooldownEnd > DateTimeOffset.UtcNow)
            {
                Message = $"Database authentication cooldown is in effect. Please wait until {CooldownEnd.Value.LocalDateTime:G} (UTC{CooldownEnd.Value.LocalDateTime:%K}) or restart the application.";
                return;
            }

            Message = "Catalog update initiated.";

            await SaveCatalogImp(cancellationToken);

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

    /// <exception cref="OperationCanceledException"/>
    /// <exception cref="RepositoryException"/>
    private protected abstract Task SaveCatalogImp(CancellationToken cancellationToken);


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

public readonly struct AuthenticationResult
{
    public string? Subject { get; init; }

    public string AccessToken { get; init; }
}