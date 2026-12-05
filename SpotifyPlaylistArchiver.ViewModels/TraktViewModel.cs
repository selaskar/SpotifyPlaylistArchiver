using CommunityToolkit.Mvvm.ComponentModel;
using Duende.IdentityModel.OidcClient;
using Microsoft.Extensions.DependencyInjection;
using OnlineProfileArchiver.Common;
using SpotifyPlaylistArchiver.Models.Trakt;
using SpotifyPlaylistArchiver.Repository.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels;

public partial class TraktViewModel([FromKeyedServices(nameof(SupportedPlatforms.Trakt))] OidcClient client,
    IMediaLibraryClient libraryClient,
    ITraktCatalogRepository repository)
    : ArchiverViewModelBase(client)
{
    private protected override SupportedPlatforms Platform => SupportedPlatforms.Trakt;


    /// <inheritdoc/>
    private protected override async Task FetchCatalogImp(CancellationToken cancellationToken)
    {
        string? userId = AuthenticationResult?.Subject;

        if (userId == null)
        {
            Message = "User's Trakt Id was expected to be determined during login.";
            return;
        }

        User user = await libraryClient.GetProfile(userId, AuthenticationResult?.AccessToken!, cancellationToken);

        Metadata = await libraryClient.GetMetadata(AuthenticationResult?.AccessToken!, cancellationToken);

        Catalog = await libraryClient.GetCatalog(user, AuthenticationResult?.AccessToken!, cancellationToken);

        //TODO: get seasons of WATCHED shows only, because seasons or episodes cannot be wishlisted ATM. (but our db schema allows)

        //TODO: print media count
        Message = $"Successfully fetched the media catalog.";
    }


    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCatalogCommand))]
    private partial Metadata? Metadata { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCatalogCommand))]
    private partial MediaCatalog? Catalog { get; set; }


    private protected override bool CanSaveCatalog() => Metadata != null && Catalog != null;

    /// <inheritdoc/>
    private protected override async Task SaveCatalogImp(CancellationToken cancellationToken)
    {
        await repository.SaveUser(Catalog!.Owner, cancellationToken);
        await repository.SaveMetadata(Metadata!, cancellationToken);
        await repository.SaveCatalog(Catalog!, cancellationToken);
    }
}
