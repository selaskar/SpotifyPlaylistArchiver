using System.IdentityModel.Tokens.Jwt;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Duende.IdentityModel.OidcClient;
using Microsoft.Maui.Storage;
using OnlineProfileArchiver.Common;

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
    [NotifyCanExecuteChangedFor(nameof(FetchProfileCommand))]
    private protected partial AuthenticationResult? AuthenticationResult { get; private set; }


    //TODO: ren to Catalog
    private bool CanFetchProfile() => !string.IsNullOrEmpty(AuthenticationResult?.AccessToken);

    //TODO: bind the cancelation command to UI.
    [RelayCommand(CanExecute = nameof(CanFetchProfile), IncludeCancelCommand = true)]
    private protected abstract Task FetchProfile(CancellationToken cancellationToken);


    private protected abstract bool CanSaveCatalog();

    [RelayCommand(CanExecute = nameof(CanSaveCatalog), IncludeCancelCommand = true)]
    private protected abstract Task SaveCatalog(CancellationToken cancellationToken);
}

public readonly struct AuthenticationResult
{
    public string? Subject { get; init; }

    public string AccessToken { get; init; }
}