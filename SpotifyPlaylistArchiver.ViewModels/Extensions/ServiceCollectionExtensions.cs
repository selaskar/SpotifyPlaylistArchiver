using Duende.IdentityModel.OidcClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Diagnostics;
using Microsoft.Extensions.Logging;
using OnlineProfileArchiver.Common;
using SpotifyPlaylistArchiver.ViewModels.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Authentication;
using SpotifyPlaylistArchiver.ViewModels.Services;

namespace SpotifyPlaylistArchiver.ViewModels.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterViewModelsAndServices(this IServiceCollection services)
    {
        services.AddHttpClient(nameof(SupportedPlatforms.Spotify));

        services.AddHttpClient(nameof(SupportedPlatforms.Trakt), client =>
        {
            //TODO: config
            client.DefaultRequestHeaders.Add("User-Agent", "Online Profile Archiver/1.0.0");
            client.DefaultRequestHeaders.Add("trakt-api-version", "2");
            client.DefaultRequestHeaders.Add("trakt-api-key", "HNkcpGU6O1nx8ZK2w80ZfOX0c7JlevWcu6vgb1iZki0");
        })
            .AddExtendedHttpClientLogging(options => options.RequestPathParameterRedactionMode = HttpRouteParameterRedactionMode.None);


        // setting up OIDC clients.
        services.AddKeyedSingleton(nameof(SupportedPlatforms.Spotify), new OidcClient(new OidcClientOptions()
        {
            //TODO: configuration
            Authority = "https://accounts.spotify.com/",
            ClientId = "b710698b21444d6e8c77a863920bfacb",
            Scope = "user-read-private user-library-read",
            RedirectUri = "spotifyarchiver://callback",
            LoadProfile = false,
            Browser = new MauiAuthenticationBrowser()
        }));


        services.AddKeyedSingleton(nameof(SupportedPlatforms.Trakt), (serviceProvider, _) =>
        {
            OidcClientOptions options = new()
            {
                //TODO: configuration
                Authority = "https://trakt.tv/",
                ClientId = "HNkcpGU6O1nx8ZK2w80ZfOX0c7JlevWcu6vgb1iZki0",

                // openid scope is necessary for identity token retrieval.
                Scope = "profile openid offline_access",
                RedirectUri = "spotifyarchiver://callback",

                // The API's profile endpoint doesn't return Trakt id. Therefore, we need to load it from the user info endpoint.
                LoadProfile = true,
                Browser = new MauiAuthenticationBrowser(),
                LoggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>(),

                HttpClientFactory = (_) =>
                {
                    var httpClientFactory = serviceProvider.GetRequiredService<IHttpClientFactory>();
                    HttpClient httpClient = httpClientFactory.CreateClient(nameof(SupportedPlatforms.Trakt));

                    // https://developer.trakt.tv/docs/required-headers
                    httpClient.DefaultRequestHeaders.Add("User-Agent", "Online Profile Archiver/1.0.0");

                    return httpClient;
                }
            };

            return new OidcClient(options);
        });


        services.AddSingleton<IMusicLibraryClient, SpotifyClient>();
        services.AddSingleton<IMediaLibraryClient, TraktClient>();

        services.AddSingleton<AuthenticationCodeCarrier>();

        services.AddTransient<SpotifyViewModel>();
        services.AddTransient<AuthenticationCodeViewModel>();
        services.AddTransient<TraktViewModel>();

        return services;
    }
}
