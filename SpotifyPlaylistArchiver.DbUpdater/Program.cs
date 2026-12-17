using Microsoft.Extensions.Hosting;
using SpotifyPlaylistArchiver.Repository.Extensions;

namespace SpotifyPlaylistArchiver.DbUpdater;

internal class Program
{
    internal static async Task Main(string[] args)
    {
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

        builder.Services.ConfigureCoreRepository(builder.Configuration);

        using IHost host = builder.Build();

        await host.RunAsync();
    }
}
