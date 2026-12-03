using Duende.IdentityModel.OidcClient;
using Microsoft.Extensions.DependencyInjection;
using OnlineProfileArchiver.Common;
using SpotifyPlaylistArchiver.Models.Trakt;
using SpotifyPlaylistArchiver.ViewModels.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels;

public partial class TraktViewModel([FromKeyedServices(nameof(SupportedPlatforms.Trakt))] OidcClient client,
    IMediaLibraryClient libraryClient)
    : ArchiverViewModelBase(client)
{
    private protected override SupportedPlatforms Platform => SupportedPlatforms.Trakt;

    private protected override async Task FetchCatalog(CancellationToken cancellationToken)
    {
        Message = "Fetching of media catalog initiated.";

        try
        {
            string? userId = AuthenticationResult?.Subject;

            if (userId == null)
            {
                Message = "User's Trakt Id was expected to be determined during login.";
                return;
            }

            TraktUser user = await libraryClient.GetProfile(userId, AuthenticationResult?.AccessToken!, cancellationToken);

            await libraryClient.GetWatchedMedia(AuthenticationResult?.AccessToken!, cancellationToken);

            Message = $"Successfully fetched the media catalog.";
        }
        catch (OperationCanceledException)
        {
            Message = "Fetching of media catalog canceled.";
        }
        catch (AbstractLibraryException ex)
        {
            Message = ex.ToString();
        }
    }

    private protected override bool CanSaveCatalog() => false;

    private protected override async Task SaveCatalog(CancellationToken cancellationToken)
    {
    }
}
