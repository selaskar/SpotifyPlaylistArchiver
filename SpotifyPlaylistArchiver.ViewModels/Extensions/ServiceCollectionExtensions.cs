using Microsoft.Extensions.DependencyInjection;
using SpotifyPlaylistArchiver.ViewModels.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Services;

namespace SpotifyPlaylistArchiver.ViewModels.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterViewModelsAndServices(this IServiceCollection services)
    {
        services.AddHttpClient();

        services.AddSingleton<IMusicLibraryClient, SpotifyClient>();

        services.AddSingleton<AuthenticationCodeCarrier>();

        services.AddTransient<MainViewModel>();
        services.AddTransient<AuthenticationCodeViewModel>();

        return services;
    }
}
