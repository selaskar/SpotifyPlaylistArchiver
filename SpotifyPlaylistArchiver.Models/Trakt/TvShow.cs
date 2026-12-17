namespace SpotifyPlaylistArchiver.Models.Trakt;

public class TvShow : MediaItem
{
    public required Season[] Seasons { get; init; }
}
