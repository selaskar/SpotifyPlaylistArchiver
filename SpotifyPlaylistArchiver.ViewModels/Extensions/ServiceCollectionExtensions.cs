using Duende.IdentityModel.OidcClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Diagnostics;
using Microsoft.Extensions.Logging;
using OnlineProfile.Archiver.Common;
using SpotifyPlaylistArchiver.ViewModels.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Authentication;
using SpotifyPlaylistArchiver.ViewModels.Services;

namespace SpotifyPlaylistArchiver.ViewModels.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterViewModelsAndServices(this IServiceCollection services)
    {
        services.AddHttpClient(nameof(SupportedPlatforms.Spotify));

        services.AddHttpClient(nameof(SupportedPlatforms.Trakt)).AddExtendedHttpClientLogging(options =>
        {
            options.RequestPathParameterRedactionMode = HttpRouteParameterRedactionMode.None;
        });


        // setting up OIDC clients.
        services.AddKeyedSingleton(nameof(SupportedPlatforms.Spotify), new OidcClient(new OidcClientOptions()
        {
            //TODO: configuration
            Authority = "https://accounts.spotify.com/",

            ClientId = "b710698b21444d6e8c77a863920bfacb",
            LoadProfile = false,
            Scope = "user-read-private user-library-read",
            RedirectUri = "spotifyarchiver://callback",

            Browser = new MauiAuthenticationBrowser()
        }));


        services.AddKeyedSingleton(nameof(SupportedPlatforms.Trakt), (serviceProvider, _) =>
        {
            OidcClientOptions options = new()
            {
                //TODO: configuration
                Authority = "https://trakt.tv/",

                ClientId = "HNkcpGU6O1nx8ZK2w80ZfOX0c7JlevWcu6vgb1iZki0",
                LoadProfile = false,
                Scope = "profile offline_access",
                RedirectUri = "spotifyarchiver://callback",

                Browser = new MauiAuthenticationBrowser(),
            };

            options.LoggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();

            options.HttpClientFactory = (_) =>
            {
                var httpClientFactory = serviceProvider.GetRequiredService<IHttpClientFactory>();
                var httpClient = httpClientFactory.CreateClient(nameof(SupportedPlatforms.Trakt));

                // https://developer.trakt.tv/docs/required-headers
                httpClient.DefaultRequestHeaders.Add("User-Agent", "Online Profile Archiver/1.0.0");

                return httpClient;
            };

            return new OidcClient(options);
        });


        services.AddSingleton<IMusicLibraryClient, SpotifyClient>();

        services.AddSingleton<AuthenticationCodeCarrier>();

        services.AddTransient<MainViewModel>();
        services.AddTransient<AuthenticationCodeViewModel>();

        return services;
    }
}
