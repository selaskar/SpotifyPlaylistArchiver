using System.Reflection;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SpotifyPlaylistArchiver.Repository.Extensions;
using SpotifyPlaylistArchiver.ViewModels.Extensions;
using SpotifyPlaylistArchiver.Views;

namespace SpotifyPlaylistArchiver;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            })
            .UseMauiCommunityToolkit();

#if DEBUG
        builder.Logging.AddDebug().SetMinimumLevel(LogLevel.Debug);
#endif

        IConfiguration appConfiguration = GetConfig();

        builder.Configuration.AddConfiguration(appConfiguration);

        builder.Services.ConfigureCoreRepository(appConfiguration);

        builder.Services.RegisterViewModelsAndServices();

        builder.Services.AddSingleton(Clipboard.Default);

        // registering views
        builder.Services.AddTransientPopup<AuthenticationCodePopup>();

        return builder.Build();
    }


    private static IConfiguration GetConfig()
    {
        var assembly = Assembly.GetExecutingAssembly();
        string embeddedConfigFileName = $"{assembly.GetName().Name}.appsettings.json";
        using Stream? stream = assembly.GetManifestResourceStream(embeddedConfigFileName);
        return new ConfigurationBuilder()
            .AddJsonStream(stream!)
            .Build();
    }
}
