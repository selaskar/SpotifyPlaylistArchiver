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
    public async Task<User> GetProfile(string userId, string accessToken, CancellationToken cancellationToken)
    {
        HttpRequestMessage requestMessage = new(HttpMethod.Get, $"{ApiBaseUrl}/users/{MePath}");

        try
        {
            ProfileResponse profile = await Request<ProfileResponse>(accessToken, requestMessage, cancellationToken);

            return new User()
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
    public async Task<Metadata> GetMetadata(string accessToken, CancellationToken cancellationToken)
    {
        HttpRequestMessage requestMessageMoviesMetadata = new(HttpMethod.Get, $"{ApiBaseUrl}/sync/watched/movies");
        HttpRequestMessage requestMessageShowsMetadata = new(HttpMethod.Get, $"{ApiBaseUrl}/sync/watched/shows");

        try
        {
            MovieMetadataResponse[] movies = await Request<MovieMetadataResponse[]>(accessToken, requestMessageMoviesMetadata, cancellationToken);
            TvShowMetadataResponse[] tvShows = await Request<TvShowMetadataResponse[]>(accessToken, requestMessageShowsMetadata, cancellationToken);

            //TODO: get these two for wish too. sort columns are not mandatory on those endpoints either.
            //They can most probably can be extracted from catalog wish lists too.

            return new Metadata()
            {
                Movies = movies.Select(m => m.Movie).ToArray(),
                TvShows = tvShows.Select(ts => ts.Show).ToArray()
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not AbstractLibraryException)
        {
            throw new MediaLibraryException("An error occurred while fetching the metadata of concerned movies and TV shows.", ex);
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
            WatchedMovie[] watchedMovies = await Request<WatchedMovie[]>(accessToken, requestMessageWatchedMovies, cancellationToken);
            WatchedEpisode[] watchedEpisodes = await Request<WatchedEpisode[]>(accessToken, requestMessageWatchedEpisodes, cancellationToken);

            // Since these don't include duplicate metadata, we can directly use them instead of combining with metadata lists.
            WatchlistMovie[] watchlistMovies = await Request<WatchlistMovie[]>(accessToken, requestMessageWatchlistMovies, cancellationToken);
            WatchlistTvShow[] watchlistTvShows = await Request<WatchlistTvShow[]>(accessToken, requestMessageWatchlistShows, cancellationToken);

            const string watchedMoviesId = "watched-movies";
            const string watchedTvShowsId = "watched-shows";
            const string wishedMoviesId = "wished-movies";
            const string wishedTvShowsId = "wished-tv-shows";

            // These copyings are not good candidates for mapping, since we need to inject some required id values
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
                    Name = "Wishlisted Movies",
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
                    Name = "Wishlisted TV Shows",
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
            throw new MediaLibraryException("An error occurred while fetching the watched media list.", ex);
        }
    }
}

file class ProfileResponse
{
    public required string Username { get; init; }

    public bool Deleted { get; init; }
}

file class MovieMetadataResponse
{
    public required Movie Movie { get; init; }
}

file class TvShowMetadataResponse
{
    public required TvShow Show { get; init; }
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
    public required TvShow Show { get; init; }

    public required Episode Episode { get; init; }
}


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
    public required TvShow Show { get; init; }
}
