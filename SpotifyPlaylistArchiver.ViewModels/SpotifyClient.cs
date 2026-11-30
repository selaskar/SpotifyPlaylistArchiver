using System.Text.Json;
using Duende.IdentityModel.Client;
using Microsoft.AspNetCore.Http.Extensions;
using SpotifyPlaylistArchiver.Models;
using SpotifyPlaylistArchiver.ViewModels.Abstract;

namespace SpotifyPlaylistArchiver.ViewModels;

internal sealed class SpotifyClient(IHttpClientFactory httpClientFactory) : IMusicLibraryClient
{
    /// <inheritdoc/>
    public async Task<(string? ErrorMessage, SavedTrack[]? savedTracks)> FetchFavorites(string accessToken, CancellationToken cancellationToken)
    {
        HttpClient client = httpClientFactory.CreateClient();
        client.SetBearerToken(accessToken);

        var serializerOptions = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true
        };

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

            var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"https://api.spotify.com/v1/me/tracks{query.ToQueryString().Value}");

            var response = await client.SendAsync(requestMessage, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return (response.ReasonPhrase, null);
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            try
            {
                tracksResponse = JsonSerializer.Deserialize<TracksResponse>(content, serializerOptions);

                if (tracksResponse == null)
                    break;

                savedTracks ??= new SavedTrack[tracksResponse.Total];

                Array.Copy(tracksResponse.Items, 0, savedTracks, offset, tracksResponse.Items.Length);
            }
            catch (Exception ex)
            {
                return (ex.ToString(), null);
            }

            offset += limit;
        }
        while (tracksResponse.Offset + tracksResponse.Limit < tracksResponse.Total);

        return (null, savedTracks);
    }
}

internal class TracksResponse
{
    public int Offset { get; set; }

    public int Limit { get; set; }

    public int Total { get; set; }

    public required SavedTrack[] Items { get; set; }
}
