namespace SpotifyPlaylistArchiver.Models.Trakt;

public abstract class MediaItem
{
    public required MediaId Ids { get; init; }

    public required string Title { get; init; }

    public int Year { get; init; }

    /// <summary>
    /// Trakt allows notes only on items in lists. Watched items don't have that field.
    /// </summary>
    public string? Notes { get; init; }
}
