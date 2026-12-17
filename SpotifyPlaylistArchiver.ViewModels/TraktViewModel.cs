using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineProfileArchiver.Common.Enums;
using SpotifyPlaylistArchiver.Models.Trakt;
using SpotifyPlaylistArchiver.Repository.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Abstract;

namespace SpotifyPlaylistArchiver.ViewModels;

public partial class TraktViewModel(ILoggerFactory loggerFactory,
    [FromKeyedServices(nameof(SupportedPlatforms.Trakt))] IAuthenticationClient authenticationClient,
    IMediaLibraryClient libraryClient,
    ITraktCatalogRepository repository)
    : ArchiverViewModelBase(loggerFactory, authenticationClient)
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


        //TODO: print media count
        Message = $"Successfully fetched the media catalog.";
    }


    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCatalogCommand))]
    private partial MediaMetadata? Metadata { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCatalogCommand))]
    private partial MediaCatalog? Catalog { get; set; }


    private protected override bool CanSaveCatalog() => Metadata != null && Catalog != null;

    /// <inheritdoc/>
    private protected override async Task SaveCatalogImp(CancellationToken cancellationToken)
    {
        await repository.SaveUser(Catalog!.Owner, cancellationToken);

        // Converting Trakt's data model to ours.


        await repository.SaveMetadata(Metadata!, cancellationToken);
        await repository.SaveCatalog(Catalog!, cancellationToken);
    }
}
