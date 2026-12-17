namespace SpotifyPlaylistArchiver.Models.Trakt;

public class Season : MediaItem
{
    public int Number { get; init; }

    public required Episode[] Episodes { get; init; }
}
