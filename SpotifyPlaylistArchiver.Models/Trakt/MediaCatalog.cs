namespace SpotifyPlaylistArchiver.Models.Trakt;

public class MediaCatalog
{
    public required User Owner { get; init; }

    public required List WatchedMovies { get; init; }

    public required List WatchedTvShows { get; init; }

    public required List WishlistMovies { get; init; }

    public required List WishlistTvShows { get; init; }
}
