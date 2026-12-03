namespace SpotifyPlaylistArchiver.Models.Trakt;

public class MediaCatalog
{
    public required Movie[] Movies { get; set; }

    public required TvShow[] TvShows { get; set; }
}

public class MediaId
{
    public required string Trakt { get; init; }

    public string? Imdb { get; init; }
}


public abstract class MediaItem
{
    public required string Title { get; init; }

    public int Year { get; init; }

    public required MediaId Id { get; init; }
}

public class TvShow : MediaItem
{

}


public abstract class List
{
    public required MediaId Id { get; init; }

    public required TraktUser Owner { get; init; }

    public required string Name { get; init; }

    public string? Description { get; init; }

    public DateTimeOffset CreatedAt { get; init; }
}

public class WatchList: List
{

}