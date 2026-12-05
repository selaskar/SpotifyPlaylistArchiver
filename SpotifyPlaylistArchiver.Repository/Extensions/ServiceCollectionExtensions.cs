using Azure.Core;
using Azure.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SpotifyPlaylistArchiver.Repository.Abstract;
using SpotifyPlaylistArchiver.Repository.DbContexts;
using SpotifyPlaylistArchiver.Repository.Mappers;
using SpotifyPlaylistArchiver.Repository.Options;

namespace SpotifyPlaylistArchiver.Repository.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection ConfigureCoreRepository(this IServiceCollection services, IConfiguration configuration)
    {
        // Used, if interactive flow is specified in connection string.
        SqlAuthenticationProvider.SetProvider(SqlAuthenticationMethod.ActiveDirectoryInteractive, new CustomAuthenticationProvider());

        // Used, if device code flow is specified in connection string.
        ActiveDirectoryAuthenticationProvider deviceFlow = new(new ActiveDirectoryAuthenticationProviderOptions());
        SqlAuthenticationProvider.SetProvider(SqlAuthenticationMethod.ActiveDirectoryDeviceCodeFlow, deviceFlow);
        services.AddSingleton(deviceFlow);


        services.AddOptions<SpotifyCatalogOptions>()
            .Bind(configuration.GetRequiredSection(SpotifyCatalogOptions.Section), binderOptions => binderOptions.ErrorOnUnknownConfiguration = true)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<TraktCatalogOptions>()
            .Bind(configuration.GetRequiredSection(TraktCatalogOptions.Section), binderOptions => binderOptions.ErrorOnUnknownConfiguration = true)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddDbContext<SpotifyCatalogDbContext>((serviceProvider, builder) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<SpotifyCatalogOptions>>().Value;

            builder.UseAzureSql(options.ConnectionString);
        });

        services.AddDbContext<TraktCatalogDbContext>((serviceProvider, builder) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<TraktCatalogOptions>>().Value;

            builder.UseAzureSql(options.ConnectionString);
        });

        services.AddAutoMapper(cfg => cfg.AddProfile<SpotifyEntityModelMappings>());
        services.AddAutoMapper(cfg => cfg.AddProfile<TraktEntityModelMappings>());

        services.AddScoped<ISpotifyCatalogRepository, SpotifyCatalogRepository>();
        services.AddScoped<ITraktCatalogRepository, TraktCatalogRepository>();

        return services;
    }
}

internal class CustomAuthenticationProvider : SqlAuthenticationProvider
{
    // This method lets us implement our preferred way of token acquisition for a given SQL authentication method.
    public override async Task<SqlAuthenticationToken> AcquireTokenAsync(SqlAuthenticationParameters parameters)
    {
        // https://database.windows.net/.default
        string scope = parameters.Resource.EndsWith("/.default", StringComparison.Ordinal)
            ? parameters.Resource
            : parameters.Resource + ".default";

        var context = new TokenRequestContext([scope]);

        InteractiveBrowserCredential credential = new(new InteractiveBrowserCredentialOptions());

        CancellationTokenSource cancellationTokenSource = new(TimeSpan.FromSeconds(parameters.ConnectionTimeout));

        var token = await credential.GetTokenAsync(context, cancellationTokenSource.Token);

        return new SqlAuthenticationToken(token.Token, token.ExpiresOn);
    }

    public override bool IsSupported(SqlAuthenticationMethod authenticationMethod)
        => authenticationMethod.Equals(SqlAuthenticationMethod.ActiveDirectoryInteractive);
}
