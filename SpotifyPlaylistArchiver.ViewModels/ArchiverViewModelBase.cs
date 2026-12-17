using System.IdentityModel.Tokens.Jwt;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Storage;
using OnlineProfileArchiver.Common.Enums;
using selaskar.Abstractions.Core.Exceptions;
using SpotifyPlaylistArchiver.Repository.Exceptions;
using SpotifyPlaylistArchiver.ViewModels.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels;

public abstract partial class ArchiverViewModelBase(ILoggerFactory loggerFactory, IAuthenticationClient authenticationClient) : ObservableObject
{
    private const string RefreshTokenFolderName = "refresh";

    private readonly ILogger<ArchiverViewModelBase> _logger = loggerFactory.CreateLogger<ArchiverViewModelBase>();

    private protected abstract SupportedPlatforms Platform { get; }


    [ObservableProperty]
    public partial string? Message { get; set; }


    //TODO: bind the cancelation command to UI.
    /// <exception cref="BoundedException" />
    [RelayCommand(IncludeCancelCommand = true)]
    public async Task Authenticate(CancellationToken cancellationToken)
    {
        string cacheDir = Path.Combine(FileSystem.Current.CacheDirectory, RefreshTokenFolderName);
        string cacheFilePath = Path.Combine(cacheDir, Platform.ToString());
        Directory.CreateDirectory(cacheDir);

        Message = "Login Clicked";

        dynamic? dynamicResult;
        try
        {
            dynamicResult = await authenticationClient.AcquireToken(cacheFilePath, Platform, cancellationToken);
        }
        catch (AuthenticationException ex)
        {
            Message = ex.Message;

#if DEBUG
            Message = ex.ToString();
#endif

            LogAcquireTokenFailed(ex.ToSuggestedLogLevel(), ex.Message);

            return;
        }

        
        AuthenticationResult = new AuthenticationResult()
        {
            // Login result has a User field, but refresh result doesn't, even though it has an identity token field, too.
            Subject = dynamicResult.IdentityToken != null ? new JwtSecurityTokenHandler().ReadJwtToken(dynamicResult.IdentityToken).Subject : null,
            AccessToken = dynamicResult.AccessToken
        };

        if (!string.IsNullOrWhiteSpace(dynamicResult.RefreshToken))
        {
            await File.WriteAllTextAsync(cacheFilePath, dynamicResult.RefreshToken, cancellationToken);
            //TODO: log 
        }

        Message = "Authentication succeeded.";
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(FetchCatalogCommand))]
    private protected partial AuthenticationResult? AuthenticationResult { get; private set; }


    [LoggerMessage()]
    private partial void LogAcquireTokenFailed(LogLevel logLevel, string message);


    private bool CanFetchCatalog() => !string.IsNullOrEmpty(AuthenticationResult?.AccessToken);

    //TODO: bind the cancelation command to UI.
    /// <exception cref="BoundedException" />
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
    /// <exception cref="BoundedException" />
    /// <exception cref="OperationCanceledException"/>
    private protected abstract Task FetchCatalogImp(CancellationToken cancellationToken);


    private protected abstract bool CanSaveCatalog();

    /// <exception cref="BoundedException" />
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

    /// <exception cref="RepositoryException"/>
    /// <exception cref="BoundedException"/>
    /// <exception cref="OperationCanceledException"/>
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
