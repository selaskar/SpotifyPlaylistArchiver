using System.Text.Json;
using System.Text.Json.Serialization;
using Duende.IdentityModel.Client;
using Microsoft.AspNetCore.Http.Extensions;
using SpotifyPlaylistArchiver.Models;
using SpotifyPlaylistArchiver.ViewModels.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels.Services;

internal sealed class SpotifyClient(IHttpClientFactory httpClientFactory) : IMusicLibraryClient
{
    private const string SpotifyApiBaseUrl = "https://api.spotify.com/v1/";

    /// <inheritdoc/>
    public async Task<User> GetProfile(string accessToken, CancellationToken cancellationToken)
    {
        HttpRequestMessage requestMessage = new(HttpMethod.Get, $"{SpotifyApiBaseUrl}/me");

        try
        {
            ProfileResponse profile = await Request<ProfileResponse>(accessToken, requestMessage, cancellationToken)
                ?? throw new MusicLibraryException("The basic user info returned empty.");

            return new User
            {
                Id = profile.AccountId,
                Username = profile.Id
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not MusicLibraryException)
        {
            throw new MusicLibraryException("An error occurred while fetching the basic using info.", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<SavedTrack[]> FetchFavorites(string accessToken, CancellationToken cancellationToken)
    {
        int offset = 0, limit = 50;

        TracksResponse? tracksResponse;
        SavedTrack[]? savedTracks = null;
        do
        {
            cancellationToken.ThrowIfCancellationRequested();

            QueryBuilder query = new()
            {
                { "offset", offset.ToString() },
                { "limit", limit.ToString() }
            };

            HttpRequestMessage requestMessage = new(HttpMethod.Get, $"{SpotifyApiBaseUrl}/me/tracks{query.ToQueryString().Value}");

            try
            {
                tracksResponse = await Request<TracksResponse>(accessToken, requestMessage, cancellationToken);

                if (tracksResponse == null)
                    break;

                savedTracks ??= new SavedTrack[tracksResponse.Total];

                Array.Copy(tracksResponse.Items, 0, savedTracks, offset, tracksResponse.Items.Length);
            }
            catch (Exception ex) when (ex is not OperationCanceledException and not MusicLibraryException)
            {
                throw new MusicLibraryException("An error occurred while fetching the favorites.", ex);
            }

            offset += limit;
        }
        while (tracksResponse.Offset + tracksResponse.Limit < tracksResponse.Total);

        return savedTracks!;
    }



    /// <exception cref="MusicLibraryException" />
    /// <exception cref="OperationCanceledException" />
    private async Task<T?> Request<T>(string accessToken, HttpRequestMessage requestMessage, CancellationToken cancellationToken)
    {
        HttpClient client = GetHttpClient(accessToken);

        HttpResponseMessage response = await client.SendAsync(requestMessage, cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new MusicLibraryException(response.ReasonPhrase!);

        string content = await response.Content.ReadAsStringAsync(cancellationToken);

        return Deserialize<T>(content);
    }

    private HttpClient GetHttpClient(string accessToken)
    {
        HttpClient client = httpClientFactory.CreateClient();
        client.SetBearerToken(accessToken);

        return client;
    }


    private static readonly JsonSerializerOptions serializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static T? Deserialize<T>(string content)
    {
        return JsonSerializer.Deserialize<T>(content, serializerOptions);
    }
}

internal class ProfileResponse
{
    [JsonPropertyName("account_id")]
    public required string AccountId { get; set; }

    public required string Id { get; set; }
}

internal class TracksResponse
{
    public int Offset { get; set; }

    public int Limit { get; set; }

    public int Total { get; set; }

    public required SavedTrack[] Items { get; set; }
}
