using Microsoft.AspNetCore.Http.Extensions;
using OnlineProfileArchiver.Common.Enums;
using selaskar.Abstractions.Core.Exceptions;
using SpotifyPlaylistArchiver.Models.Spotify;
using SpotifyPlaylistArchiver.ViewModels.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels.Services;

internal sealed class SpotifyClient(IHttpClientFactory httpClientFactory) : AbstractLibraryClient(httpClientFactory), IMusicLibraryClient
{
    private protected override SupportedPlatforms Platform => SupportedPlatforms.Spotify;

    private protected override string ApiBaseUrl => "https://api.spotify.com/v1";

    private protected override string MePath => "me";

    /// <inheritdoc/>
    public async Task<User> GetProfile(string accessToken, CancellationToken cancellationToken)
    {
        HttpRequestMessage requestMessage = new(HttpMethod.Get, $"{ApiBaseUrl}/{MePath}");

        try
        {
            ProfileResponse profile = await Request<ProfileResponse>(accessToken, requestMessage, cancellationToken);

            return new User
            {
                SpotifyId = profile.AccountId,
                Username = profile.Id
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not AbstractLibraryException)
        {
            throw new BoundedException("An error occurred while fetching the basic using info.", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<SavedTrack[]> FetchFavoriteTracks(string accessToken, CancellationToken cancellationToken)
        => await FetchInLoop<SavedTrack, TracksResponse>(accessToken, "tracks", cancellationToken);

    /// <inheritdoc/>
    public async Task<SavedAlbum[]> FetchFavoriteAlbums(string accessToken, CancellationToken cancellationToken)
        => await FetchInLoop<SavedAlbum, AlbumsResponse>(accessToken, "albums", cancellationToken);


    /// <exception cref="AbstractLibraryException" />
    /// <exception cref="BoundedException" />
    /// <exception cref="OperationCanceledException" />
    private async Task<TResult[]> FetchInLoop<TResult, TResponse>(string accessToken, string path, CancellationToken cancellationToken)
        where TResponse : ResponseBase<TResult>
    {
        int offset = 0, limit = 50;

        TResponse? response;
        TResult[] results = []; // if there will be no favorites at all, this empty value will be returned.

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

                if (!response.Items.Any())
                    break;

                // initializing the results array to its full length, once we know the total.
                if (!results.Any())
                    results = new TResult[response.Total];

                Array.Copy(response.Items, 0, results, offset, response.Items.Length);
            }
            catch (Exception ex) when (ex is not OperationCanceledException and not AbstractLibraryException)
            {
                throw new BoundedException($"An error occurred while fetching from {path}.", ex);
            }

            offset += limit;
        }
        while (response.Offset + response.Limit < response.Total);

        return results;
    }
}

file class ProfileResponse
{
    public required string AccountId { get; init; }

    public required string Id { get; init; }
}

internal class ResponseBase<T>
{
    public int Offset { get; init; }

    public int Limit { get; init; }

    public int Total { get; init; }

    public required T[] Items { get; init; }
}

file class TracksResponse : ResponseBase<SavedTrack>
{
}

file class AlbumsResponse : ResponseBase<SavedAlbum>
{
}
