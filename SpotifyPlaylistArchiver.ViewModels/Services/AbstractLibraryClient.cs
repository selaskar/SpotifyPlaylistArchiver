using System.Text.Json;
using Duende.IdentityModel.Client;
using OnlineProfileArchiver.Common.Enums;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels.Services;

internal abstract class AbstractLibraryClient(IHttpClientFactory httpClientFactory)
{
    private protected abstract SupportedPlatforms Platform { get; }
   
    private protected abstract string ApiBaseUrl { get; }

    private protected abstract string MePath { get; }

    //TODO: handle some of these exceptions
    /// <exception cref="AbstractLibraryException" />
    /// <exception cref="OperationCanceledException" />
    /// <exception cref="ArgumentNullException" />
    /// <exception cref="InvalidOperationException" />
    /// <exception cref="HttpRequestException" />
    /// <exception cref="JsonException" />
    /// <exception cref="NotSupportedException" />
    private protected async Task<T> Request<T>(string accessToken, HttpRequestMessage requestMessage, CancellationToken cancellationToken)
    {
        HttpClient client = GetHttpClient(accessToken);

        HttpResponseMessage response = await client.SendAsync(requestMessage, cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new AbstractLibraryException(response.ReasonPhrase!);

        string content = await response.Content.ReadAsStringAsync(cancellationToken);

        return Deserialize<T>(content);
    }

    private protected HttpClient GetHttpClient(string accessToken)
    {
        HttpClient client = httpClientFactory.CreateClient(Platform.ToString());
        client.SetBearerToken(accessToken);

        return client;
    }


    private protected static readonly JsonSerializerOptions serializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    };

    /// <exception cref="ArgumentNullException" />
    /// <exception cref="JsonException" />
    /// <exception cref="NotSupportedException" />
    private protected static T Deserialize<T>(string content)
    {
        return JsonSerializer.Deserialize<T>(content, serializerOptions)!;
    }
}
