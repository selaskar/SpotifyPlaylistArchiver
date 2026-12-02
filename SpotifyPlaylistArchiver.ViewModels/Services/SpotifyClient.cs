using System.Text.Json;
using System.Text.Json.Serialization;
using Duende.IdentityModel.Client;
using Microsoft.AspNetCore.Http.Extensions;
using OnlineProfile.Archiver.Common;
using SpotifyPlaylistArchiver.Models;
using SpotifyPlaylistArchiver.ViewModels.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels.Services;

internal sealed class SpotifyClient(IHttpClientFactory httpClientFactory) : IMusicLibraryClient
{
    private const string ApiBaseUrl = "https://api.spotify.com/v1/";

    private const string MePath = "me";

    /// <inheritdoc/>
    public async Task<User> GetProfile(string accessToken, CancellationToken cancellationToken)
    {
        HttpRequestMessage requestMessage = new(HttpMethod.Get, $"{ApiBaseUrl}/{MePath}");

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
    public async Task<SavedTrack[]> FetchFavoriteTracks(string accessToken, CancellationToken cancellationToken) 
        => await FetchInLoop<SavedTrack, TracksResponse>(accessToken, "tracks", cancellationToken);

    /// <inheritdoc/>
    public async Task<SavedAlbum[]> FetchFavoriteAlbums(string accessToken, CancellationToken cancellationToken)
        => await FetchInLoop<SavedAlbum, AlbumsResponse>(accessToken, "albums", cancellationToken);


    /// <exception cref="MusicLibraryException" />
    /// <exception cref="OperationCanceledException" />
    private async Task<TResult[]> FetchInLoop<TResult, TResponse>(string accessToken, string path, CancellationToken cancellationToken)
        where TResponse: ResponseBase<TResult>
    {
        int offset = 0, limit = 50;

        TResponse? response;
        TResult[]? results = null;

        do
        {
            cancellationToken.ThrowIfCancellationRequested();

            QueryBuilder query = new()
            {
                { "offset", offset.ToString() },
                { "limit", limit.ToString() }
            };

            HttpRequestMessage requestMessage = new(HttpMethod.Get, $"{ApiBaseUrl}/{MePath}/{path}{query.ToQueryString().Value}");

            try
            {
                response = await Request<TResponse>(accessToken, requestMessage, cancellationToken);

                if (response == null)
                    break;

                results ??= new TResult[response.Total];

                Array.Copy(response.Items, 0, results, offset, response.Items.Length);
            }
            catch (Exception ex) when (ex is not OperationCanceledException and not MusicLibraryException)
            {
                throw new MusicLibraryException($"An error occurred while fetching from {path}.", ex);
            }

            offset += limit;
        }
        while (response.Offset + response.Limit < response.Total);

        return results!;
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
        HttpClient client = httpClientFactory.CreateClient(nameof(SupportedPlatforms.Spotify));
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

internal class ResponseBase<T>
{
    public int Offset { get; set; }

    public int Limit { get; set; }

    public int Total { get; set; }

    public required T[] Items { get; set; }
}

internal class TracksResponse : ResponseBase<SavedTrack>
{
}

internal class AlbumsResponse : ResponseBase<SavedAlbum>
{
}
