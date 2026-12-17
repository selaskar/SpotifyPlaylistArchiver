namespace SpotifyPlaylistArchiver.Models.Trakt;

public class MediaMetadata
{
    public required Movie[] Movies { get; init; }

    public required TvShow[] TvShows { get; init; }
}
