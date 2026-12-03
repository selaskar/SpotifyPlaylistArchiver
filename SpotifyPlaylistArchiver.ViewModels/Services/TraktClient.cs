using OnlineProfileArchiver.Common;
using SpotifyPlaylistArchiver.Models.Trakt;
using SpotifyPlaylistArchiver.ViewModels.Abstract;
using SpotifyPlaylistArchiver.ViewModels.Exceptions;

namespace SpotifyPlaylistArchiver.ViewModels.Services;

internal sealed class TraktClient(IHttpClientFactory httpClientFactory) : AbstractLibraryClient(httpClientFactory), IMediaLibraryClient
{
    private protected override SupportedPlatforms Platform => SupportedPlatforms.Trakt;

    private protected override string ApiBaseUrl => "https://api.trakt.tv";

    private protected override string MePath => "me";


    /// <inheritdoc/>
    public async Task<TraktUser> GetProfile(string userId, string accessToken, CancellationToken cancellationToken)
    {
        HttpRequestMessage requestMessage = new(HttpMethod.Get, $"{ApiBaseUrl}/users/{MePath}");

        try
        {
            ProfileResponse profile = await Request<ProfileResponse>(accessToken, requestMessage, cancellationToken);

            return new TraktUser()
            {
                Id = userId,
                Username = profile.Username,
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not AbstractLibraryException)
        {
            throw new MediaLibraryException("An error occurred while fetching the basic using info.", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<object[]> GetWatchedMedia(string accessToken, CancellationToken cancellationToken)
    {
        HttpRequestMessage requestMessageMoviesMetadata = new(HttpMethod.Get, $"{ApiBaseUrl}/sync/watched/movies");
        HttpRequestMessage requestMessageShowsMetadata = new(HttpMethod.Get, $"{ApiBaseUrl}/sync/watched/shows");

        HttpRequestMessage requestMessageMovies = new(HttpMethod.Get, $"{ApiBaseUrl}/users/me/history/movies");
        HttpRequestMessage requestMessageEpisodes = new(HttpMethod.Get, $"{ApiBaseUrl}/users/me/history/episodes");

        try
        {
            MovieMetadataResponse[] movies = await Request<MovieMetadataResponse[]>(accessToken, requestMessageMoviesMetadata, cancellationToken);
            TvShowMetadataResponse[] tvShows = await Request<TvShowMetadataResponse[]>(accessToken, requestMessageShowsMetadata, cancellationToken);

            WatchedMovie[] watchedMovies = await Request<WatchedMovie[]>(accessToken, requestMessageMovies, cancellationToken);
            WatchedEpisode[] watchedEpisodes = await Request<WatchedEpisode[]>(accessToken, requestMessageEpisodes, cancellationToken);

            return null;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not AbstractLibraryException)
        {
            throw new MediaLibraryException("An error occurred while fetching the watched media list.", ex);
        }
    }
}

file class ProfileResponse
{
    public required string Username { get; init; }

    public bool Deleted { get; init; }
}


file class Id
{
    public int Trakt { get; init; }

    public string? Imdb { get; init; }

}

file class WatchedMovie
{
    public long Id { get; init; }

    public DateTimeOffset WatchedAt { get; init; }

    public required Movie Movie { get; init; }
}

file class WatchedEpisode
{
    public long Id { get; init; }

    public DateTimeOffset WatchedAt { get; init; }

    public required TvShow Show { get; init; }

    public required Episode Episode { get; init; }
}

file class Movie
{
    public required string Title { get; init; }

    public int Year { get; init; }

    public required Id Ids { get; init; }
}

file class TvShow
{
    public required string Title { get; init; }

    public int Year { get; init; }

    public required Id Ids { get; init; }
}

file class Episode
{
    public required string Title { get; init; }

    public int Season { get; init; }

    public int Number { get; init; }

    public required Id Ids { get; init; }
}


file class MovieMetadataResponse
{
    public required Movie Movie { get; init; }
}

file class TvShowMetadataResponse
{
    public required TvShow Show { get; init; }
}
