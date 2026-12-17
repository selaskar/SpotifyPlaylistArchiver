

using Duende.IdentityModel.Client;
using Duende.IdentityModel.OidcClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.ApplicationModel;
using OnlineProfileArchiver.Common.Enums;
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
            // https://developer.trakt.tv/docs/required-headers
            client.DefaultRequestHeaders.Add("User-Agent", "Online Profile Archiver/1.0.0");
            client.DefaultRequestHeaders.Add("trakt-api-version", "2");
            client.DefaultRequestHeaders.Add("trakt-api-key", "HNkcpGU6O1nx8ZK2w80ZfOX0c7JlevWcu6vgb1iZki0");
        }).AddExtendedHttpClientLogging(options => options.RequestPathParameterRedactionMode = HttpRouteParameterRedactionMode.None);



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
                Authority = "https://auth.trakt.tv/",
                ClientId = "HNkcpGU6O1nx8ZK2w80ZfOX0c7JlevWcu6vgb1iZki0",

                // 'openid' scope is necessary for identity token retrieval.
                Scope = "profile openid offline_access",
                RedirectUri = "spotifyarchiver://callback",
                //DisablePushedAuthorization = true,
                //RefreshDiscoveryDocumentForLogin = true,
                //RefreshDiscoveryOnSignatureFailure = true,
                TokenClientCredentialStyle = ClientCredentialStyle.PostBody,
                //FilterClaims = true,
                //FilteredClaims = ["sid"],
                //ClockSkew = TimeSpan.FromMinutes(1),
                //ProviderInformation = new ProviderInformation()
                //{
                //    IssuerName = "https://trakt.tv/",
                //    AuthorizeEndpoint = "https://auth.trakt.tv/api/auth/oauth2/authorize",
                //    TokenEndpoint = "https://auth.trakt.tv/oauth/token",
                //    KeySet = new Duende.IdentityModel.Jwk.JsonWebKeySet(@"{""keys"":[{""alg"":""RS256"",""kty"":""RSA"",""n"":""sjfUPtTNQp4PGGKSHoK6r0K6zUNneKcJ4OAjwkouFGjA4DJMRVXo3nwXnkHI68SR_oNrI4nWcehUPiTNPP614HNzCAeT5vJBv02XtG7K6pnXFg0ZB5paJoQ26wU7aK1wLWGWnoTdegOV0g3ZUUYRC9hODhHrlFLEF3gX6x1TXRgQmmcnZzdy7H_Nlqjk41mGJoEg8pExTxfAhD7fYLdssQo5I8yLm3eHDuHDftWzGQvs5WL7e5hzClhasg-fLttjWSKY_WtnHqWKUaRfXIVYYu_-0Yo4jOOOBr29pBjIGQkLf7ggM_Ny03jeUZkOarpoih1rqwlHIT0e56sGDTv3NQ"",""e"":""AQAB"",""kid"":""xGhyAbwh2T1qGTUWB3ma0IW7Z2xl0xkc""}]}"),
                //},

                // The API's profile endpoint doesn't return Trakt id. Therefore, we need to load it from the user info endpoint.
                LoadProfile = true,
                Browser = new MauiAuthenticationBrowser(),
                LoggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>(),

                HttpClientFactory = (_) =>
                {
                    var httpClientFactory = serviceProvider.GetRequiredService<IHttpClientFactory>();
                    HttpClient httpClient = httpClientFactory.CreateClient(nameof(SupportedPlatforms.Trakt));

                    return httpClient;
                }
            };

            // Trakt's IdP issues the tokens with a different authority name ('https://trakt.tv/').
            // Alternative to disabling this validation is to fill in the OidcClientOptions.ProviderInformation
            // with IssuerName, AuthorizeEndpoint, TokenEndpoint, and KeySet json.
            options.Policy.Discovery.ValidateIssuerName = false;

            return new OidcClient(options);
        });


        services.AddKeyedTransient<IAuthenticationClient, AuthenticationClient>(nameof(SupportedPlatforms.Spotify), (serviceProvider, _) =>
        {
            var oidcClient = serviceProvider.GetRequiredKeyedService<OidcClient>(nameof(SupportedPlatforms.Spotify));
            return new AuthenticationClient(oidcClient);
        });

        services.AddKeyedTransient<IAuthenticationClient, AuthenticationClient>(nameof(SupportedPlatforms.Trakt), (serviceProvider, _) =>
        {
            var oidcClient = serviceProvider.GetRequiredKeyedService<OidcClient>(nameof(SupportedPlatforms.Trakt));
            return new AuthenticationClient(oidcClient);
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
