using System.Text.Json.Serialization;

namespace SpotifyPlaylistArchiver.Models.Trakt;

public class Metadata
{
    public required Movie[] Movies { get; init; }

    public required TvShow[] TvShows { get; init; }
}

public class MediaCatalog
{
    public required User Owner { get; init; }

    public required List WatchedMovies { get; init; }

    public required List WatchedTvShows { get; init; }

    public required List WishlistMovies { get; init; }

    public required List WishlistTvShows { get; init; }
}

public class MediaId
{
    [JsonConverter(typeof(TraktIdJsonConverter))]
    public required string Trakt { get; init; }

    public string? Imdb { get; init; }
}

public abstract class MediaItem
{
    public required string Title { get; init; }

    public int Year { get; init; }

    public required MediaId Ids { get; init; }
}

public class TvShow : MediaItem
{
    public required Season[] Seasons { get; init; }
}

public class Season : MediaItem
{
    //public required string TvShowId { get; init; }

    //TODO: non-negative
    public int Number { get; init; }

    //TODO: first_aired
    public required Season[] Episodes { get; init; }
}

public class Episode : MediaItem
{
    public int Season { get; init; }

    public int Number { get; init; }
}


public class List
{
    public required string Id { get; init; }

    public required string OwnerId { get; init; }

    public required string Name { get; init; }

    public string? Description { get; init; }

    public DateTimeOffset CreatedAt { get; init; }

    public required ListItem[] Items { get; set; }
}

public class ListItem
{
    public required string Id { get; init; }

    public required string ListId { get; init; }

    public required MediaId MediaItemId { get; init; }

    public DateTimeOffset AddedAt { get; init; }

    //TODO: make sure to map from API
    public string? Notes { get; init; }
}
