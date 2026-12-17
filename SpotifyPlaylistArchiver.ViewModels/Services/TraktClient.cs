using Microsoft.AspNetCore.Http.Extensions;
using OnlineProfileArchiver.Common.Enums;
using selaskar.Abstractions.Core.Exceptions;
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
    public async Task<User> GetProfile(string userId, string accessToken, CancellationToken cancellationToken)
    {
        QueryBuilder query = new()
        {
            { "extended", "full" },
        };
        HttpRequestMessage requestMessage = new(HttpMethod.Get, $"{ApiBaseUrl}/users/{MePath}{query.ToQueryString().Value}");

        try
        {
            ProfileResponse profile = await Request<ProfileResponse>(accessToken, requestMessage, cancellationToken);

            return new User()
            {
                Id = userId,
                Username = profile.Username,
                JoinedAt = profile.JoinedAt
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not AbstractLibraryException)
        {
            throw new BoundedException("An error occurred while fetching the basic using info.", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<Models.Trakt.MediaMetadata> GetMetadata(string accessToken, CancellationToken cancellationToken)
    {
        HttpRequestMessage requestMessageMoviesMetadata = new(HttpMethod.Get, $"{ApiBaseUrl}/sync/watched/movies");
        HttpRequestMessage requestMessageShowsMetadata = new(HttpMethod.Get, $"{ApiBaseUrl}/sync/watched/shows");

        try
        {
            var movies = await Request<MovieMetadataResponse[]>(accessToken, requestMessageMoviesMetadata, cancellationToken);
            var tvShows = await Request<TvShowMetadataResponse[]>(accessToken, requestMessageShowsMetadata, cancellationToken);

            foreach (TvShowMetadataResponse tvShowMetadata in tvShows)
            {
                HttpRequestMessage requestMessageSeasonsMetadata = new(HttpMethod.Get, $"{ApiBaseUrl}/shows/{tvShowMetadata.Show.Ids.Trakt}/seasons?extended=episodes,full");

                tvShowMetadata.Show.Seasons = await Request<SeasonMetadata[]>(accessToken, requestMessageSeasonsMetadata, cancellationToken);
            }

            //TODO: get seasons of WATCHED shows only, because seasons or episodes cannot be wishlist-ed ATM. (but our db schema allows it.)

            //TODO: get these two for wish too.
            //sort columns are not mandatory on those endpoints either.
            //They can most probably be extracted from catalog wish lists too.
            // Since this movie list doesn't include duplicate metadata, we can directly use them instead of combining with metadata lists.

            //TODO: auto-map
            return new Models.Trakt.MediaMetadata()
            {
                Movies = movies.Select(m => m.Movie).ToArray(),
                TvShows = tvShows.Select(ts => new TvShow()
                {
                    Ids = ts.Show.Ids,
                    Title = ts.Show.Title,
                    Year = ts.Show.Year,
                    Seasons = ts.Show.Seasons!.Select(s => new Season()
                    {
                        Ids = s.Ids,
                        Title = s.Title,
                        Year = s.FirstAired?.Year ?? default,
                        Number = s.Number,
                        Episodes = s.Episodes.Select(e => new Episode()
                        {
                            Ids = s.Ids,
                            Title = e.Title,
                            Year = e.Released?.Year ?? e.FirstReleased?.Year ?? default,
                            Number = e.Number,
                        }).ToArray(),
                    }).ToArray()
                }).ToArray()
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not AbstractLibraryException)
        {
            throw new BoundedException("An error occurred while fetching the metadata of concerned movies and TV shows.", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<MediaCatalog> GetCatalog(User owner, string accessToken, CancellationToken cancellationToken)
    {
        HttpRequestMessage requestMessageWatchedMovies = new(HttpMethod.Get, $"{ApiBaseUrl}/users/{MePath}/history/movies");
        HttpRequestMessage requestMessageWatchedEpisodes = new(HttpMethod.Get, $"{ApiBaseUrl}/users/{MePath}/history/episodes");

        HttpRequestMessage requestMessageWatchlistMovies = new(HttpMethod.Get, $"{ApiBaseUrl}/sync/watchlist/movie/listed_at/asc");
        HttpRequestMessage requestMessageWatchlistShows = new(HttpMethod.Get, $"{ApiBaseUrl}/sync/watchlist/shows/listed_at/asc");

        try
        {
            var watchedMovies = await Request<WatchedMovie[]>(accessToken, requestMessageWatchedMovies, cancellationToken);
            var watchedEpisodes = await Request<WatchedEpisode[]>(accessToken, requestMessageWatchedEpisodes, cancellationToken);

            var watchlistMovies = await Request<WatchlistMovie[]>(accessToken, requestMessageWatchlistMovies, cancellationToken);
            var watchlistTvShows = await Request<WatchlistTvShow[]>(accessToken, requestMessageWatchlistShows, cancellationToken);

            const string watchedMoviesId = "watched-movies";
            const string watchedTvShowsId = "watched-shows";
            const string wishedMoviesId = "wished-movies";
            const string wishedTvShowsId = "wished-tv-shows";

            // These copy operations are not good candidates for auto-mapping, since we need to inject some required id values.
            return new MediaCatalog()
            {
                Owner = owner,

                WatchedMovies = new List()
                {
                    Id = watchedMoviesId,
                    OwnerId = owner.Id,
                    Name = "Watched Movies",
                    CreatedAt = owner.JoinedAt,
                    Items = watchedMovies.Select(wm => new ListItem()
                    {
                        Id = wm.Id.ToString(),
                        ListId = watchedMoviesId,
                        MediaItemId = wm.Movie.Ids,
                        AddedAt = wm.WatchedAt,
                    }).ToArray()
                },
                WatchedTvShows = new List()
                {
                    Id = watchedTvShowsId,
                    OwnerId = owner.Id,
                    Name = "Watched TV Shows",
                    CreatedAt = owner.JoinedAt,
                    Items = watchedEpisodes.Select(we => new ListItem()
                    {
                        Id = we.Id.ToString(),
                        ListId = watchedTvShowsId,
                        MediaItemId = we.Show.Ids,
                        AddedAt = we.WatchedAt,
                    }).ToArray()
                },
                WishlistMovies = new List()
                {
                    Id = wishedMoviesId,
                    OwnerId = owner.Id,
                    Name = "Wishlist-ed Movies",
                    CreatedAt = owner.JoinedAt,
                    Items = watchlistMovies.Select(wm => new ListItem()
                    {
                        Id = wm.Id.ToString(),
                        ListId = wishedMoviesId,
                        MediaItemId = wm.Movie.Ids,
                        AddedAt = wm.ListedAt,
                    }).ToArray()
                },
                WishlistTvShows = new List()
                {
                    Id = wishedTvShowsId,
                    OwnerId = owner.Id,
                    Name = "Wishlist-ed TV Shows",
                    CreatedAt = owner.JoinedAt,
                    Items = watchlistTvShows.Select(wts => new ListItem()
                    {
                        Id = wts.Id.ToString(),
                        ListId = wishedTvShowsId,
                        MediaItemId = wts.Show.Ids,
                        AddedAt = wts.ListedAt,
                    }).ToArray()
                }
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not AbstractLibraryException)
        {
            throw new BoundedException("An error occurred while fetching the watched media list.", ex);
        }
    }
}

file class ProfileResponse
{
    public required string Username { get; init; }

    public DateTimeOffset JoinedAt { get; set; }

    public bool Deleted { get; init; }
}

file class MovieMetadataResponse
{
    public required Movie Movie { get; init; }
}

file class TvShowMetadataResponse
{
    public required TvShowMetadata Show { get; init; }
}

file class MediaMetadata
{
    public required MediaId Ids { get; init; }

    // For episodes, there is also an 'original title' field in response data.
    public required string Title { get; init; }
}

file class TvShowMetadata : MediaMetadata
{
    public int Year { get; init; }

    public SeasonMetadata[]? Seasons { get; set; }
}

file class SeasonMetadata : MediaMetadata
{
    public int Number { get; init; }

    public DateTimeOffset? FirstAired { get; init; }

    public required EpisodeMetadata[] Episodes { get; init; }
}

file class EpisodeMetadata : MediaMetadata
{
    public int Number { get; init; }

    public int Season { get; init; }

    public DateTimeOffset? Released { get; init; }

    public DateTimeOffset? FirstReleased { get; init; }
}

file abstract class WatchedItem
{
    public long Id { get; init; }

    public DateTimeOffset WatchedAt { get; init; }
}

file class WatchedMovie : WatchedItem
{
    public required Movie Movie { get; init; }
}

file class WatchedEpisode : WatchedItem
{
    public required TvShowMetadata Show { get; init; }

    public required EpisodeMetadata Episode { get; init; }
}


//TODO: ren to ListItem
file abstract class WatchlistItem
{
    public long Id { get; init; }

    public DateTimeOffset ListedAt { get; init; }

    public string? Notes { get; init; }
}

file class WatchlistMovie : WatchlistItem
{
    public required Movie Movie { get; init; }
}

file class WatchlistTvShow : WatchlistItem
{
    public required TvShowMetadata Show { get; init; }
}
